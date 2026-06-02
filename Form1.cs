using System;
using System.Diagnostics;
using System.Text;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using WinFormsApp1;

namespace InternetKIOSK
{
    public partial class Form1 : Form
    {
        // --- Win32 API: キー状態の取得用 ---
        [DllImport("user32.dll")]
        private static extern short GetKeyState(int nVirtKey);
        private const int VK_CONTROL = 0x11;
        private const int VK_MENU = 0x12; // Altキー

        // --- Win32 API: タスクバー・スタートボタンの制御用 ---
        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        private static extern IntPtr FindWindow(string lpClassName, string lpWindowName);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern IntPtr FindWindowEx(IntPtr parentHandle, IntPtr childAfter, string className, string windowTitle);

        [DllImport("user32.dll")]
        private static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);

        private const int SW_HIDE = 0;
        private const int SW_SHOW = 5;

        // 利用時間管理用の変数（10分 = 600秒）
        private int remainingSeconds = 0;

        // --- 管理者グループ所属のチェックメソッド ---
        private bool IsUserInAdministrators()
        {
            ProcessStartInfo psi = new ProcessStartInfo
            {
                FileName = "cmd.exe",
                Arguments = "/c net user %USERNAME%",
                RedirectStandardOutput = true,
                UseShellExecute = false,
                CreateNoWindow = true,
                StandardOutputEncoding = Encoding.GetEncoding(932) // CP932
            };

            using (Process p = Process.Start(psi))
            {
                string output = p.StandardOutput.ReadToEnd();
                p.WaitForExit();

                // 日本語 Windows 想定
                return output.Contains("*Administrators");
            }
        }

        // --- イニシャライズ ---
        public Form1()
        {
            InitializeComponent();

            // 時計用タイマーの初期化
            RealTime.Interval = 1000;
            RealTime.Enabled = true;
            RealTime.Start();

            // 10分間カウント用タイマーの初期化設定
            Countdown.Interval = 1000;
            Countdown.Tick += Countdown_Tick;

            // ウィンドウの設定（フルスクリーン・最前面固定）
            this.FormBorderStyle = FormBorderStyle.None;
            this.WindowState = FormWindowState.Maximized;
            this.TopMost = true;
        }

        // --- 10分間のカウントダウンを処理するタイマーイベント ---
        private void Countdown_Tick(object sender, EventArgs e)
        {
            remainingSeconds--;

            // 1秒ごとの同期処理
            foreach (Form openForm in Application.OpenForms)
            {
                if (openForm is TimerShow timerShow)
                {
                    timerShow.UpdateTime(remainingSeconds);
                    break;
                }
            }

            // ★【ここ！】10分経って0秒以下になった瞬間
            if (remainingSeconds <= 0)
            {
                Countdown.Stop(); // まずカウントダウンを止める

                // 🕒【追加】デスクトップに残っている TimerShow を探して確実に閉じる
                // 逆順（Count - 1 から 0 へ）で回すことで、コレクション変更のエラーを防ぎ安全に閉じられます
                for (int i = Application.OpenForms.Count - 1; i >= 0; i--)
                {
                    if (Application.OpenForms[i] is TimerShow timerShow)
                    {
                        timerShow.Close(); // 0秒になったので小窓を消し去る！
                    }
                }

                // キオスク画面をフルスクリーンで強制復帰させて再ロック！
                Process.Start("cmd.exe", "/c taskkill /f /im explorer.exe"); // デスクトップを完全に消す
                this.WindowState = FormWindowState.Maximized;
                this.Show();
                this.Activate();

                MessageBox.Show(
                    "利用時間が終了しました。継続するには100円を投入してください。",
                    "時間切れ",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
        }

        // --- タスクバーとスタートボタンの表示/非表示制御 ---
        private void Form1_Load(object sender, EventArgs e)
        {
            // アプリ起動時にタスクバーとスタートボタンを丸ごと非表示（Hide）にする
            SetTaskbarVisibility(false);
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            // ★【Alt + F4 封印】ユーザー操作による終了要求（Alt+F4など）なら強制キャンセル
            if (e.CloseReason == CloseReason.UserClosing)
            {
                e.Cancel = true;
                return;
            }

            // 管理者メニューなどから正常終了させられた時だけ、タスクバーとスタートボタンを元通り表示（Show）にする
            SetTaskbarVisibility(true);
        }

        // タスクバーとスタートボタンを制御するメソッド
        private void SetTaskbarVisibility(bool visible)
        {
            int cmd = visible ? SW_SHOW : SW_HIDE;

            // 1. タスクバーを非表示/表示
            IntPtr taskbarHandle = FindWindow("Shell_TrayWnd", null);
            if (taskbarHandle != IntPtr.Zero)
            {
                ShowWindow(taskbarHandle, cmd);
            }

            // 2. スタートボタンを非表示/表示
            IntPtr startButtonHandle = FindWindow("Button", "スタート");
            if (startButtonHandle == IntPtr.Zero)
            {
                startButtonHandle = FindWindowEx(IntPtr.Zero, IntPtr.Zero, "Button", null);
            }

            if (startButtonHandle != IntPtr.Zero)
            {
                ShowWindow(startButtonHandle, cmd);
            }
        }

        // 時計表示とフルスクリーン維持のためのタイマーイベント
        private void RealTime_Tick(object sender, EventArgs e)
        {
            DateTime d = DateTime.Now;
            label4.Text = d.ToString("HH:mm");

            string[] jp = { "日", "月", "火", "水", "木", "金", "土" };
            label5.Text = d.ToString("yyyy/MM/dd") + "(" + jp[(int)d.DayOfWeek] + ")";

            var screen = Screen.FromControl(this);
            if (this.Bounds != screen.Bounds)
                this.Bounds = screen.Bounds;
        }

        private void RealTimeShow_Click(object sender, EventArgs e)
        {
        }

        // --- キー入力処理のオーバーライド ---
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            // 管理者メニュー用のショートカット (Ctrl + Shift + Alt + F4)
            const Keys AdminKey = Keys.Control | Keys.Shift | Keys.Alt | Keys.F4;

            // 1. 管理者メニューの判定
            if (keyData == AdminKey)
            {
                using (EnterAdminID f2 = new EnterAdminID())
                {
                    f2.ShowDialog(this);

                    if (f2.Tag == null || (int)f2.Tag != 1)
                    {
                        MessageBox.Show("操作をキャンセルしました。", "キャンセル", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        this.Show();
                        return true;
                    }
                }

                if (IsUserInAdministrators())
                {
                    using (admin_menu f = new admin_menu())
                    {
                        f.ShowDialog(this);
                    }
                }
                else
                {
                    MessageBox.Show("このユーザーはこのアプリの設定を開く権限がありません。", "権限不足", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

                this.Show();
                return true;
            }

            // 2. 100円投入時（Ctrl + Alt + F8 + End）の同時押し判定
            if ((keyData & Keys.KeyCode) == Keys.F8 || (keyData & Keys.KeyCode) == Keys.End || keyData == Keys.End)
            {
                bool isCtrlPressed = (GetKeyState(VK_CONTROL) & 0x8000) != 0;
                bool isAltPressed = (GetKeyState(VK_MENU) & 0x8000) != 0;
                bool isF8Pressed = (GetKeyState((int)Keys.F8) & 0x8000) != 0;
                bool isEndPressed = (GetKeyState((int)Keys.End) & 0x8000) != 0;
                Process.Start("explorer.exe");

                if (isCtrlPressed && isAltPressed && isF8Pressed && isEndPressed)
                {
                    // 10分間（600秒）をセットしてタイマー開始
                    remainingSeconds = 600;
                    Countdown.Start();

                    // ★【自動切り替え】100円投入の瞬間に TimerShow を起動して残秒数を送る
                    TimerShow timerShowForm = new TimerShow(remainingSeconds);
                    timerShowForm.Show();

                    // ★【自動切り替え】自分自身（Form1）は即座に最小化してデスクトップを開放
                    this.WindowState = FormWindowState.Minimized;
                    this.Opacity = 0;                  // 画面上で完全に透明にする
                    this.ShowInTaskbar = false;        // タスクバーのアイコンを消し去る
                    this.Visible = false;              // フォームの可視状態をオフにする
                    return true;
                }
            }

            // カウントダウン中（利用時間中）であれば、通常のキー入力を許可する
            if (Countdown.Enabled)
            {
                return base.ProcessCmdKey(ref msg, keyData);
            }

            // 待機画面中（未投入時）は、他のキー入力をすべて無効化（食いつぶす）
            return true;
        }
    }
}