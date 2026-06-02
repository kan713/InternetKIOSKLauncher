using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace InternetKIOSK
{
    public partial class TimerShow : Form
    {
        private Form1 _mainForm;
        private int _remainingSeconds;

        // ★【重要1】デザイナエラー防止用に引数なしのコンストラクタを残す
        public TimerShow()
        {
            InitializeComponent();
            ApplyKioskWindowSettings();
        }

        // ★【重要2】Form1から呼び出す時に「秒数」を受け取れる窓口を作る
        public TimerShow(int seconds)
        {
            InitializeComponent();
            _remainingSeconds = seconds; // 渡された秒数を代入（これでエラーが消えます）

            ApplyKioskWindowSettings();
            UpdateRemainingTimeLabel(); // 初期表示
        }

        // 共通の窓枠・デザイン設定
        private void ApplyKioskWindowSettings()
        {
            this.MinimizeBox = false;
            this.MaximizeBox = false;
            this.ControlBox = false;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.TopMost = true;
        }

        public void UpdateTime(int currentSeconds)
        {
            _remainingSeconds = currentSeconds;
            UpdateRemainingTimeLabel();

            // 10分経って時間切れになったら、小窓は自動で役割を終えて閉じる
            if (_remainingSeconds <= 0)
            {
                this.Close();
            }
        }

        private void UpdateRemainingTimeLabel()
        {
            // ラベル（labelTime）に「9分59秒」のような形式で表示
            if (labelTime != null)
            {
                labelTime.Text = $"{_remainingSeconds / 60}分{_remainingSeconds % 60}秒";
            }
        }
    }
}