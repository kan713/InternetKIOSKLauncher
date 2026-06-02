using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace InternetKIOSK
{
    
    public partial class admin_menu : Form
    {
        public static class AppVersionConfig
        {
            // ★アプリ全体のバージョン情報をここで一括管理！
            public const string AppVersion = "1.0.4";

        }


        // --- クラス直下にWin32内部APIを定義 ---
        [DllImport("ntdll.dll", SetLastError = true)]
        private static extern int NtSetInformationProcess(IntPtr processHandle, int processInformationClass, ref int processInformation, int processInformationLength);

        // 29 は ProcessBreakOnTermination（終了時にシステムを破壊するかどうか）のフラグ
        private const int ProcessBreakOnTermination = 29;

        /// <summary>
        /// このプロセスの保護状態を切り替える（trueで鉄壁化、falseで解除）
        /// </summary>
        private void SetProcessCritical(bool isCritical)
        {
            try
            {
                int setting = isCritical ? 1 : 0; // 1 = クリティカル指定, 0 = 解除

                // 自分のプロセスをシステム最重要プロセスに設定
                NtSetInformationProcess(
                    Process.GetCurrentProcess().Handle,
                    ProcessBreakOnTermination,
                    ref setting,
                    sizeof(int)
                );
            }
            catch (Exception ex)
            {
                // 権限が足りない場合などに備えるセーフティ
                Debug.WriteLine("システムプロセス化に失敗: " + ex.Message);
            }
        }


        public string AppVersion => AppVersionConfig.AppVersion;
        public admin_menu()
        {
            InitializeComponent();
            RealTime.Interval = 1000; // 1秒ごとにチェック
            RealTime.Enabled = true;  // ここで確実に有効化

            // ★自分を絶対に殺せないシステムアプリ化する
            SetProcessCritical(true);

            RealTime.Start();
            //Process.Start("taskkill", "/f /im explorer.exe");


            this.FormBorderStyle = FormBorderStyle.None; // ウィンドウの枠を非表示
            this.WindowState = FormWindowState.Maximized; // 最大化（フルスクリーン）
        }





        // タイマーイベントハンドラー: 毎秒現在の時刻を更新し、ウィンドウがフルスクリーンでない場合はフルスクリーンにする
        // RealTime_Tick メソッドは、タイマーが1秒ごとに発生するイベントを処理します。
        private void RealTime_Tick(object sender, EventArgs e)
        {
            DateTime d = DateTime.Now;
            label4.Text = d.ToString("HH:mm");

            // 日本語の曜日（1文字）を付けて表示: yyyy/MM/dd(曜)
            string[] jp = { "日", "月", "火", "水", "木", "金", "土" };
            label5.Text = d.ToString("yyyy/MM/dd") + "(" + jp[(int)d.DayOfWeek] + ")";

            var screen = Screen.FromControl(this);
            if (this.Bounds != screen.Bounds)
                this.Bounds = screen.Bounds;
        }


        // シャットダウンコマンドを実行
        // ここでは、shutdown.exe コマンドを使用してシステムを再起動するようにしています。
        // ShellLauncher v1準拠なためほとんどの環境では問題なく動作するはずですが、念のためユーザーに確認のダイアログを表示してから実行するようにしています。
        // .Net 8.0が動けばの話だがな...


        private void button1_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
    "シャットダウンしますか？",  // ダイアログのメッセージ
    "確認",               // ダイアログのタイトル
    MessageBoxButtons.YesNo,  // 「はい」と「いいえ」のボタンを表示
    MessageBoxIcon.Question   // 質問アイコンを表示
);

            // OK（Yes）が押された場合に再起動を実行
            if (result == DialogResult.Yes)
            {
                try
                {
                    Process.Start("shutdown.exe", "/s /t 0");
                }
                catch (Exception ex)
                {
                    // 失敗した場合にエラーメッセージを表示
                    MessageBox.Show("シャットダウンに失敗しました: " + ex.Message, "エラー", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                // キャンセル（いいえ）が押された場合は何もしない
                MessageBox.Show("シャットダウンがキャンセルされました。", "キャンセル", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }


        // 再起動コマンドを実行
        // ここでは、shutdown.exe コマンドを使用してシステムを再起動するようにしています。
        // ShellLauncher v1準拠なためほとんどの環境では問題なく動作するはずですが、念のためユーザーに確認のダイアログを表示してから実行するようにしています。
        // .Net 8.0が動けばの話だがな...

        private void button2_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
               "再起動しますか？",  // ダイアログのメッセージ
               "確認",               // ダイアログのタイトル
               MessageBoxButtons.YesNo,  // 「はい」と「いいえ」のボタンを表示
               MessageBoxIcon.Question   // 質問アイコンを表示
           );

            // OK（Yes）が押された場合に再起動を実行
            if (result == DialogResult.Yes)
            {
                try
                {
                    Process.Start("shutdown.exe", "/r /t 0");
                }
                catch (Exception ex)
                {
                    // 失敗した場合にエラーメッセージを表示
                    MessageBox.Show("再起動に失敗しました: " + ex.Message, "エラー", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                // キャンセル（いいえ）が押された場合は何もしない
                MessageBox.Show("再起動がキャンセルされました。", "キャンセル", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        // リカバリーモード切り替えコマンドを実行
        // ここでは、shutdown.exe コマンドを使用してシステムを再起動し、リカバリーモードに切り替えるようにしています。
        // ただし、環境によってはこの方法が完全に機能しない場合があるため、ユーザーに確認のダイアログを表示してから実行するようにしています。
        // Windows 7 ではリカバリメニューが正しく機能しない場合があるため、注意喚起のメッセージも含めています。
        // Windows 8以降の環境であれば、通常は問題なくリカバリーモードに切り替わるはずです。

        private void button3_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                   "シャットダウンしますか？\n" +  // ダイアログのメッセージ
                   "システムがWindows 7の場合リカバリメニューが正しく機能しない場合があります。\n" +  // ダイアログのメッセージ
                   "よろしいですか？\n",  // ダイアログのメッセージ
                   "確認",               // ダイアログのタイトル
                   MessageBoxButtons.YesNo,  // 「はい」と「いいえ」のボタンを表示
                   MessageBoxIcon.Question   // 質問アイコンを表示
            );

            // OK（Yes）が押された場合に再起動を実行
            if (result == DialogResult.Yes)
            {
                try
                //リカバリーモード切り替えコマンドを実行
                {
                    MessageBox.Show("リカバリメニューを起動します。", "OK", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Process.Start("shutdown.exe", "/r /o /t 0");
                }
                catch (Exception ex)
                {
                    // 失敗した場合にエラーメッセージを表示
                    MessageBox.Show("シャットダウンに失敗しました: " + ex.Message, "エラー", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                // キャンセル（いいえ）が押された場合は何もしない
                MessageBox.Show("シャットダウンがキャンセルされました。", "キャンセル", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }


        // アプリを終了して通常のWindowsに切り替えるコマンドを実行
        // ここでは、ログオフコマンドを使用してユーザーセッションを終了し、通常のWindowsに戻るようにしています。
        // ただし、環境によってはこの方法が完全に機能しない場合があるため、ユーザーに確認のダイアログを表示してから実行するようにしています。
        // ほぼ無理やり感満載のゴリ押しこそ正義！！！！異論は認めんぞ！！！！！！！ 
        private void button4_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                   "アプリを終了しますか？\n" +  // ダイアログのメッセージ
                   "システムは通常のWindowsに切り替えます。\n" +  // ダイアログのメッセージ
                   "よろしいですか？\n",  // ダイアログのメッセージ
                   "確認",               // ダイアログのタイトル
                   MessageBoxButtons.YesNo,  // 「はい」と「いいえ」のボタンを表示
                   MessageBoxIcon.Question   // 質問アイコンを表示
            );

            if (result == DialogResult.Yes)
            {
                try
                // アプリを終了して通常のWindowsに切り替えるコマンドを実行
                // ここでは、ログオフコマンドを使用してユーザーセッションを終了し、通常のWindowsに戻るようにしています。
                {
                    SetProcessCritical(false);
                    MessageBox.Show("終了します。", "OK", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Application.Exit();
                    Process.Start("logoff.exe");
                }
                catch (Exception ex)
                {
                    // 失敗した場合にエラーメッセージを表示
                    MessageBox.Show("失敗しました: " + ex.Message, "エラー", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                // キャンセル（いいえ）が押された場合は何もしない

            }
        }


        // 既定のブラウザでGoogleを開くコマンドを実行
        // ここでは、Process.Start を使用して既定のブラウザでGoogleのホームページを開くようにしています。
        //  ただし、環境によってはこの方法が完全に機能しない場合があるため、ユーザーに確認のダイアログを表示してから実行するようにしています。

        private void button5_Click(object sender, EventArgs e)
        {
            try
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = "https://www.google.com",
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show("既定のブラウザに問題があります。 " + ex.Message);
            }
        }

        // ==========================================
        // 【ここを修正】自動取得をやめて直接書き換える！
        // ソフトウェアバージョンを変更したい場合は、以下のコードを変更してください。
        // ==========================================
        

        private void admin_menu_Load(object sender, EventArgs e)
        {
            label2.Text = String.Format("Rev.{0}", AppVersionConfig.AppVersion);
        }
        private void button6_Click(object sender, EventArgs e)
        {
            Process.Start("notepad.exe");
        }

        private void button7_Click(object sender, EventArgs e)
        {
            Form1 f1 = new Form1();
            f1.Show();

            this.Close(); // Form2を閉じる
        }

        private void button8_Click(object sender, EventArgs e)
        {

        }

        private void button9_Click(object sender, EventArgs e)
        {

        }
        private void button10_Click(object sender, EventArgs e)
        {
            Process.Start("cmd.exe");
        }

        // button11_Click メソッドを追加
        private void button11_Click(object sender, EventArgs e)
        {
            // エクスプローラーを起動
            System.Diagnostics.Process.Start("explorer.exe", ",");
        }

        private void button12_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {
            using (AboutBox1 aboutForm = new AboutBox1())
            {
                // ダイアログとして開く（これで裏の画面と親子関係になる）
                aboutForm.ShowDialog(this);
            }
        }
    }
}
