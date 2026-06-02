namespace InternetKIOSK
{
    partial class admin_menu
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(admin_menu));
            label4 = new Label();
            label5 = new Label();
            RealTime = new System.Windows.Forms.Timer(components);
            Countdown = new System.Windows.Forms.Timer(components);
            backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            button7 = new Button();
            button11 = new Button();
            button12 = new Button();
            button8 = new Button();
            button3 = new Button();
            button6 = new Button();
            button4 = new Button();
            button5 = new Button();
            button10 = new Button();
            button9 = new Button();
            button2 = new Button();
            button1 = new Button();
            label1 = new Label();
            label2 = new Label();
            SuspendLayout();
            // 
            // label4
            // 
            label4.Anchor = AnchorStyles.Top;
            label4.AutoSize = true;
            label4.Font = new Font("Yu Gothic UI", 20.25F, FontStyle.Regular, GraphicsUnit.Point, 128);
            label4.Location = new Point(568, 36);
            label4.Name = "label4";
            label4.Size = new Size(83, 37);
            label4.TabIndex = 42;
            label4.Text = "00:00";
            label4.TextAlign = ContentAlignment.TopCenter;
            // 
            // label5
            // 
            label5.Anchor = AnchorStyles.Top;
            label5.AutoSize = true;
            label5.Font = new Font("Yu Gothic UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 128);
            label5.Location = new Point(550, 11);
            label5.Name = "label5";
            label5.Size = new Size(127, 25);
            label5.TabIndex = 41;
            label5.Text = "0000/01/01(?)";
            label5.TextAlign = ContentAlignment.TopCenter;
            // 
            // RealTime
            // 
            RealTime.Enabled = true;
            RealTime.Interval = 1000;
            RealTime.Tick += RealTime_Tick;
            // 
            // button7
            // 
            button7.Anchor = AnchorStyles.None;
            button7.Image = (Image)resources.GetObject("button7.Image");
            button7.Location = new Point(633, 366);
            button7.Name = "button7";
            button7.Size = new Size(138, 95);
            button7.TabIndex = 54;
            button7.Text = "メインメニューに切り替え";
            button7.TextAlign = ContentAlignment.BottomCenter;
            button7.UseVisualStyleBackColor = true;
            button7.Click += button7_Click;
            // 
            // button11
            // 
            button11.Anchor = AnchorStyles.None;
            button11.Image = (Image)resources.GetObject("button11.Image");
            button11.Location = new Point(633, 488);
            button11.Name = "button11";
            button11.Size = new Size(138, 94);
            button11.TabIndex = 53;
            button11.Text = "エクスプローラー";
            button11.TextAlign = ContentAlignment.BottomCenter;
            button11.UseVisualStyleBackColor = true;
            button11.Click += button11_Click;
            // 
            // button12
            // 
            button12.Anchor = AnchorStyles.None;
            button12.Image = (Image)resources.GetObject("button12.Image");
            button12.Location = new Point(814, 488);
            button12.Name = "button12";
            button12.Size = new Size(141, 94);
            button12.TabIndex = 52;
            button12.Text = "コントロールパネル";
            button12.TextAlign = ContentAlignment.BottomCenter;
            button12.UseVisualStyleBackColor = true;
            button12.Click += button12_Click;
            // 
            // button8
            // 
            button8.Anchor = AnchorStyles.None;
            button8.Image = (Image)resources.GetObject("button8.Image");
            button8.Location = new Point(814, 367);
            button8.Name = "button8";
            button8.Size = new Size(141, 94);
            button8.TabIndex = 51;
            button8.Text = "CMD only Mode";
            button8.TextAlign = ContentAlignment.BottomCenter;
            button8.UseVisualStyleBackColor = true;
            button8.Click += button8_Click;
            // 
            // button3
            // 
            button3.Anchor = AnchorStyles.None;
            button3.Image = (Image)resources.GetObject("button3.Image");
            button3.Location = new Point(280, 366);
            button3.Name = "button3";
            button3.Size = new Size(137, 95);
            button3.TabIndex = 50;
            button3.Text = "Recovery Mode";
            button3.TextAlign = ContentAlignment.BottomCenter;
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // button6
            // 
            button6.Anchor = AnchorStyles.None;
            button6.Image = (Image)resources.GetObject("button6.Image");
            button6.Location = new Point(814, 238);
            button6.Name = "button6";
            button6.Size = new Size(141, 95);
            button6.TabIndex = 49;
            button6.Text = "メモ帳";
            button6.TextAlign = ContentAlignment.BottomCenter;
            button6.UseVisualStyleBackColor = true;
            button6.Click += button6_Click;
            // 
            // button4
            // 
            button4.Anchor = AnchorStyles.None;
            button4.Image = (Image)resources.GetObject("button4.Image");
            button4.Location = new Point(452, 367);
            button4.Name = "button4";
            button4.Size = new Size(138, 95);
            button4.TabIndex = 48;
            button4.Text = "アプリを終了";
            button4.TextAlign = ContentAlignment.BottomCenter;
            button4.UseVisualStyleBackColor = true;
            button4.Click += button4_Click;
            // 
            // button5
            // 
            button5.Anchor = AnchorStyles.None;
            button5.Image = (Image)resources.GetObject("button5.Image");
            button5.Location = new Point(633, 239);
            button5.Name = "button5";
            button5.Size = new Size(138, 95);
            button5.TabIndex = 47;
            button5.Text = "ブラウザ";
            button5.TextAlign = ContentAlignment.BottomCenter;
            button5.UseVisualStyleBackColor = true;
            button5.Click += button5_Click;
            // 
            // button10
            // 
            button10.Anchor = AnchorStyles.None;
            button10.Image = (Image)resources.GetObject("button10.Image");
            button10.Location = new Point(452, 488);
            button10.Name = "button10";
            button10.Size = new Size(141, 94);
            button10.TabIndex = 46;
            button10.Text = "コマンドプロンプト";
            button10.TextAlign = ContentAlignment.BottomCenter;
            button10.UseVisualStyleBackColor = true;
            button10.Click += button10_Click;
            // 
            // button9
            // 
            button9.Anchor = AnchorStyles.None;
            button9.Image = (Image)resources.GetObject("button9.Image");
            button9.Location = new Point(280, 488);
            button9.Name = "button9";
            button9.Size = new Size(138, 94);
            button9.TabIndex = 45;
            button9.Text = "タスクマネージャーを起動";
            button9.TextAlign = ContentAlignment.BottomCenter;
            button9.UseVisualStyleBackColor = true;
            button9.Click += button9_Click;
            // 
            // button2
            // 
            button2.Anchor = AnchorStyles.None;
            button2.Font = new Font("Yu Gothic UI", 11F);
            button2.Image = (Image)resources.GetObject("button2.Image");
            button2.Location = new Point(452, 239);
            button2.Name = "button2";
            button2.Size = new Size(138, 95);
            button2.TabIndex = 44;
            button2.Text = "再起動";
            button2.TextAlign = ContentAlignment.BottomCenter;
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // button1
            // 
            button1.Anchor = AnchorStyles.None;
            button1.Font = new Font("Yu Gothic UI", 11F);
            button1.Image = (Image)resources.GetObject("button1.Image");
            button1.Location = new Point(280, 239);
            button1.Name = "button1";
            button1.RightToLeft = RightToLeft.No;
            button1.Size = new Size(137, 95);
            button1.TabIndex = 43;
            button1.Text = "シャットダウン";
            button1.TextAlign = ContentAlignment.BottomCenter;
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.None;
            label1.AutoSize = true;
            label1.Font = new Font("Yu Gothic UI", 36F, FontStyle.Regular, GraphicsUnit.Point, 128);
            label1.Location = new Point(510, 126);
            label1.Name = "label1";
            label1.Size = new Size(220, 65);
            label1.TabIndex = 55;
            label1.Text = "管理画面";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 11);
            label2.Name = "label2";
            label2.Size = new Size(28, 15);
            label2.TabIndex = 56;
            label2.Text = "Rev.";
            label2.Click += label2_Click;
            // 
            // admin_menu
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1252, 669);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(button7);
            Controls.Add(button11);
            Controls.Add(button12);
            Controls.Add(button8);
            Controls.Add(button3);
            Controls.Add(button6);
            Controls.Add(button4);
            Controls.Add(button5);
            Controls.Add(button10);
            Controls.Add(button9);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(label4);
            Controls.Add(label5);
            Name = "admin_menu";
            Text = "admin_menu";
            Load += admin_menu_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label4;
        private Label label5;
        private System.Windows.Forms.Timer RealTime;
        private System.Windows.Forms.Timer Countdown;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private Button button7;
        private Button button11;
        private Button button12;
        private Button button8;
        private Button button3;
        private Button button6;
        private Button button4;
        private Button button5;
        private Button button10;
        private Button button9;
        private Button button2;
        private Button button1;
        private Label label1;
        private Label label2;
    }
}