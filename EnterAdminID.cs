using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace WinFormsApp1
{
    public partial class EnterAdminID : Form
    {
        public string[] UserInfo { get; private set; }

        public EnterAdminID()
        {
            InitializeComponent();

            this.MinimizeBox = false;
            this.MaximizeBox = false;
            this.ControlBox = false;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.TopMost = true;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string username = textBox1.Text.Trim();

            // 空チェック
            if (string.IsNullOrWhiteSpace(username))
            {
                MessageBox.Show(
                    "ユーザー名を入力してください。", // 微修正：「と入力」を修正
                    "警告",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            // Administrator / Guest の禁止
            if (username.Equals("Administrator", StringComparison.OrdinalIgnoreCase) ||
                username.Equals("Guest", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show(
                    "このユーザーは選択できません。\nその他のユーザーを選択してください。",
                    "ユーザー選択ポリシー",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            // 存在確認
            try
            {
                var user = new System.Security.Principal.NTAccount(username);
                var sid = (System.Security.Principal.SecurityIdentifier)user.Translate(
                    typeof(System.Security.Principal.SecurityIdentifier));
                // Translate() が成功すれば存在している
            }
            catch
            {
                MessageBox.Show(
                    "指定されたユーザーは存在しません。",
                    "エラー",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            // ==========================================
            // OKの場合：Form1に「OK（admin_menuに進め）」を伝える
            // ==========================================
            this.UserInfo = new string[] { username }; // ユーザー情報セット
            this.Tag = 1; // 数値 1 をセット
            this.DialogResult = DialogResult.OK; // これにより、Form1側にOKが伝わる
            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            // ==========================================
            // キャンセルの場合：Form1に「Cancel（戻れ）」を伝える
            // ==========================================
            this.Tag = 2; // 数値 2 をセット
            this.DialogResult = DialogResult.Cancel; // これにより、Form1側にCancelが伝わる
            this.Close();
        }
    }
}