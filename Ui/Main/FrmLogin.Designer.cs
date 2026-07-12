namespace day07_3_WMS系统_Antd_UI
{
    partial class FrmLogin
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmLogin));
            lbl_UserName = new AntdUI.Label();
            lbl_Password = new AntdUI.Label();
            txt_UserName = new AntdUI.Input();
            txt_PassWord = new AntdUI.Input();
            btn_Login = new AntdUI.Button();
            chk_RememberMe = new AntdUI.Checkbox();
            btn_Register = new AntdUI.Button();
            btn_Exit = new AntdUI.Button();
            lbl_Title = new AntdUI.Label();
            SuspendLayout();
            // 
            // lbl_UserName
            // 
            lbl_UserName.Location = new Point(228, 135);
            lbl_UserName.Name = "lbl_UserName";
            lbl_UserName.Size = new Size(94, 29);
            lbl_UserName.TabIndex = 0;
            lbl_UserName.Text = "账号:";
            lbl_UserName.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lbl_Password
            // 
            lbl_Password.Location = new Point(228, 193);
            lbl_Password.Name = "lbl_Password";
            lbl_Password.Size = new Size(94, 29);
            lbl_Password.TabIndex = 1;
            lbl_Password.Text = "密码:";
            lbl_Password.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // txt_UserName
            // 
            txt_UserName.Location = new Point(383, 135);
            txt_UserName.Name = "txt_UserName";
            txt_UserName.PlaceholderText = "请输入账号";
            txt_UserName.PrefixText = "";
            txt_UserName.Radius = 8;
            txt_UserName.Size = new Size(180, 34);
            txt_UserName.TabIndex = 2;
            txt_UserName.Text = "40607";
            txt_UserName.TextChanged += txt_UserName_TextChanged;
            // 
            // txt_PassWord
            // 
            txt_PassWord.Location = new Point(383, 188);
            txt_PassWord.Name = "txt_PassWord";
            txt_PassWord.PasswordChar = '*';
            txt_PassWord.PlaceholderText = "请输入密码";
            txt_PassWord.Radius = 8;
            txt_PassWord.Size = new Size(180, 34);
            txt_PassWord.TabIndex = 3;
            txt_PassWord.Text = "123456";
            txt_PassWord.TextChanged += txt_PassWord_TextChanged;
            // 
            // btn_Login
            // 
            btn_Login.Location = new Point(251, 284);
            btn_Login.Name = "btn_Login";
            btn_Login.Size = new Size(312, 50);
            btn_Login.TabIndex = 4;
            btn_Login.Text = "登录";
            btn_Login.Click += btn_Login_Click;
            // 
            // chk_RememberMe
            // 
            chk_RememberMe.Location = new Point(228, 237);
            chk_RememberMe.Name = "chk_RememberMe";
            chk_RememberMe.Size = new Size(82, 28);
            chk_RememberMe.TabIndex = 5;
            chk_RememberMe.Text = "记住我";
            // 
            // btn_Register
            // 
            btn_Register.BackColor = Color.White;
            btn_Register.ForeColor = Color.Black;
            btn_Register.Location = new Point(228, 357);
            btn_Register.Name = "btn_Register";
            btn_Register.Size = new Size(100, 34);
            btn_Register.TabIndex = 6;
            btn_Register.Text = "注册";
            btn_Register.Click += btn_Register_Click;
            // 
            // btn_Exit
            // 
            btn_Exit.BackColor = Color.White;
            btn_Exit.ForeColor = Color.Black;
            btn_Exit.Location = new Point(463, 357);
            btn_Exit.Name = "btn_Exit";
            btn_Exit.Radius = 8;
            btn_Exit.Size = new Size(100, 34);
            btn_Exit.TabIndex = 7;
            btn_Exit.Text = "退出";
            btn_Exit.Click += btn_Exit_Click;
            // 
            // lbl_Title
            // 
            lbl_Title.Font = new Font("Microsoft YaHei UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 134);
            lbl_Title.ForeColor = Color.Black;
            lbl_Title.Location = new Point(228, 52);
            lbl_Title.Name = "lbl_Title";
            lbl_Title.Size = new Size(335, 40);
            lbl_Title.TabIndex = 8;
            lbl_Title.Text = "WMS 仓储管理系统";
            lbl_Title.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // FrmLogin
            // 
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.qq_login_background;
            ClientSize = new Size(800, 450);
            Controls.Add(lbl_Title);
            Controls.Add(btn_Exit);
            Controls.Add(btn_Register);
            Controls.Add(chk_RememberMe);
            Controls.Add(btn_Login);
            Controls.Add(txt_PassWord);
            Controls.Add(txt_UserName);
            Controls.Add(lbl_Password);
            Controls.Add(lbl_UserName);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "FrmLogin";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "WMS系统";
            Load += FrmLogin_Load;
            ResumeLayout(false);
        }

        #endregion

        private AntdUI.Label lbl_UserName;
        private AntdUI.Label lbl_Password;
        private AntdUI.Input txt_UserName;
        private AntdUI.Input txt_PassWord;
        private AntdUI.Button btn_Login;
        private AntdUI.Checkbox chk_RememberMe;
        private AntdUI.Button btn_Register;
        private AntdUI.Button btn_Exit;
        private AntdUI.Label lbl_Title;
    }
}
