namespace day07_3_WMS系统_Antd_UI.Ui.Main
{
    partial class FrmRegister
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
            lbl_nickname = new AntdUI.Label();
            lbl_phone = new AntdUI.Label();
            lbl_pwd = new AntdUI.Label();
            lbl_cfmpwd = new AntdUI.Label();
            lbl_email = new AntdUI.Label();
            lbl_code = new AntdUI.Label();
            txt_NickName = new AntdUI.Input();
            txt_Phone = new AntdUI.Input();
            txt_PassWord = new AntdUI.Input();
            txt_PwdConfirm = new AntdUI.Input();
            txt_Email = new AntdUI.Input();
            txt_VerifyCode = new AntdUI.Input();
            btn_code = new AntdUI.Button();
            label1 = new AntdUI.Label();
            btn_register = new AntdUI.Button();
            btn_tologin = new AntdUI.Button();
            btn_exit = new AntdUI.Button();
            timer1 = new System.Windows.Forms.Timer(components);
            SuspendLayout();
            // 
            // lbl_nickname
            // 
            lbl_nickname.Location = new Point(250, 87);
            lbl_nickname.Name = "lbl_nickname";
            lbl_nickname.Size = new Size(94, 29);
            lbl_nickname.TabIndex = 0;
            lbl_nickname.Text = "匿名";
            lbl_nickname.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lbl_phone
            // 
            lbl_phone.Location = new Point(250, 122);
            lbl_phone.Name = "lbl_phone";
            lbl_phone.Size = new Size(94, 29);
            lbl_phone.TabIndex = 1;
            lbl_phone.Text = "手机号";
            lbl_phone.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lbl_pwd
            // 
            lbl_pwd.Location = new Point(250, 157);
            lbl_pwd.Name = "lbl_pwd";
            lbl_pwd.Size = new Size(94, 29);
            lbl_pwd.TabIndex = 2;
            lbl_pwd.Text = "密码";
            lbl_pwd.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lbl_cfmpwd
            // 
            lbl_cfmpwd.Location = new Point(250, 192);
            lbl_cfmpwd.Name = "lbl_cfmpwd";
            lbl_cfmpwd.Size = new Size(94, 29);
            lbl_cfmpwd.TabIndex = 3;
            lbl_cfmpwd.Text = "确认密码";
            lbl_cfmpwd.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lbl_email
            // 
            lbl_email.Location = new Point(250, 227);
            lbl_email.Name = "lbl_email";
            lbl_email.Size = new Size(94, 29);
            lbl_email.TabIndex = 4;
            lbl_email.Text = "邮箱";
            lbl_email.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lbl_code
            // 
            lbl_code.Location = new Point(250, 262);
            lbl_code.Name = "lbl_code";
            lbl_code.Size = new Size(94, 29);
            lbl_code.TabIndex = 5;
            lbl_code.Text = "验证码";
            lbl_code.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // txt_NickName
            // 
            txt_NickName.Location = new Point(350, 87);
            txt_NickName.Name = "txt_NickName";
            txt_NickName.PlaceholderText = "请输入匿名:";
            txt_NickName.Size = new Size(200, 40);
            txt_NickName.TabIndex = 6;
            txt_NickName.Text = "aa";
            txt_NickName.TextChanged += txt_NickName_TextChanged;
            // 
            // txt_Phone
            // 
            txt_Phone.Location = new Point(350, 122);
            txt_Phone.Name = "txt_Phone";
            txt_Phone.PlaceholderText = "请输入手机号:";
            txt_Phone.Size = new Size(200, 40);
            txt_Phone.TabIndex = 7;
            txt_Phone.Text = "13528061510";
            txt_Phone.TextChanged += txt_Phone_TextChanged;
            // 
            // txt_PassWord
            // 
            txt_PassWord.Location = new Point(350, 157);
            txt_PassWord.Name = "txt_PassWord";
            txt_PassWord.PasswordChar = '*';
            txt_PassWord.PlaceholderText = "请输入密码:";
            txt_PassWord.Size = new Size(200, 40);
            txt_PassWord.TabIndex = 8;
            txt_PassWord.Text = "123456";
            txt_PassWord.TextChanged += txt_PassWord_TextChanged;
            // 
            // txt_PwdConfirm
            // 
            txt_PwdConfirm.Location = new Point(350, 192);
            txt_PwdConfirm.Name = "txt_PwdConfirm";
            txt_PwdConfirm.PasswordChar = '*';
            txt_PwdConfirm.PlaceholderText = "请输入密码:";
            txt_PwdConfirm.Size = new Size(200, 40);
            txt_PwdConfirm.TabIndex = 12;
            txt_PwdConfirm.Text = "123456";
            txt_PwdConfirm.TextChanged += txt_PwdConfirm_TextChanged;
            // 
            // txt_Email
            // 
            txt_Email.Location = new Point(350, 227);
            txt_Email.Name = "txt_Email";
            txt_Email.PlaceholderText = "请输入邮箱:";
            txt_Email.Size = new Size(200, 40);
            txt_Email.TabIndex = 13;
            txt_Email.Text = "1084057133@qq.com";
            txt_Email.TextChanged += txt_Email_TextChanged;
            // 
            // txt_VerifyCode
            // 
            txt_VerifyCode.Location = new Point(350, 262);
            txt_VerifyCode.Name = "txt_VerifyCode";
            txt_VerifyCode.PlaceholderText = "请输入验证码:";
            txt_VerifyCode.Size = new Size(140, 40);
            txt_VerifyCode.TabIndex = 14;
            txt_VerifyCode.TextChanged += txt_VerifyCode_TextChanged;
            // 
            // btn_code
            // 
            btn_code.BackColor = Color.DodgerBlue;
            btn_code.Location = new Point(496, 262);
            btn_code.Name = "btn_code";
            btn_code.Size = new Size(80, 40);
            btn_code.TabIndex = 15;
            btn_code.Text = "发送验证码";
            btn_code.Type = AntdUI.TTypeMini.Primary;
            btn_code.Click += btn_code_Click;
            // 
            // label1
            // 
            label1.Location = new Point(250, 12);
            label1.Name = "label1";
            label1.Size = new Size(300, 50);
            label1.TabIndex = 16;
            label1.Text = "创建您的WMS账号";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btn_register
            // 
            btn_register.BackColor = Color.DodgerBlue;
            btn_register.Location = new Point(330, 297);
            btn_register.Name = "btn_register";
            btn_register.Size = new Size(200, 40);
            btn_register.TabIndex = 17;
            btn_register.Text = "注册";
            btn_register.Type = AntdUI.TTypeMini.Primary;
            btn_register.Click += btn_register_Click;
            // 
            // btn_tologin
            // 
            btn_tologin.BackColor = Color.DodgerBlue;
            btn_tologin.Location = new Point(330, 343);
            btn_tologin.Name = "btn_tologin";
            btn_tologin.Size = new Size(200, 40);
            btn_tologin.TabIndex = 18;
            btn_tologin.Text = "返回登录";
            btn_tologin.Type = AntdUI.TTypeMini.Primary;
            btn_tologin.Click += btn_tologin_Click;
            // 
            // btn_exit
            // 
            btn_exit.BackColor = Color.DodgerBlue;
            btn_exit.Location = new Point(330, 389);
            btn_exit.Name = "btn_exit";
            btn_exit.Size = new Size(200, 40);
            btn_exit.TabIndex = 19;
            btn_exit.Text = "退出";
            btn_exit.Type = AntdUI.TTypeMini.Primary;
            btn_exit.Click += btn_exit_Click;
            // 
            // FrmRegister
            // 
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.桌面背景;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(800, 450);
            Controls.Add(btn_exit);
            Controls.Add(btn_tologin);
            Controls.Add(btn_register);
            Controls.Add(label1);
            Controls.Add(btn_code);
            Controls.Add(txt_VerifyCode);
            Controls.Add(txt_Email);
            Controls.Add(txt_PwdConfirm);
            Controls.Add(txt_PassWord);
            Controls.Add(txt_Phone);
            Controls.Add(txt_NickName);
            Controls.Add(lbl_code);
            Controls.Add(lbl_email);
            Controls.Add(lbl_cfmpwd);
            Controls.Add(lbl_pwd);
            Controls.Add(lbl_phone);
            Controls.Add(lbl_nickname);
            Name = "FrmRegister";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "WMS仓库管理系统-用户注册";
            Load += FrmRegister_Load;
            ResumeLayout(false);
        }

        #endregion

        private AntdUI.Label lbl_nickname;
        private AntdUI.Label lbl_phone;
        private AntdUI.Label lbl_pwd;
        private AntdUI.Label lbl_cfmpwd;
        private AntdUI.Label lbl_email;
        private AntdUI.Label lbl_code;
        private AntdUI.Input txt_NickName;
        private AntdUI.Input txt_Phone;
        private AntdUI.Input txt_PassWord;
        private AntdUI.Input txt_PwdConfirm;
        private AntdUI.Input txt_Email;
        private AntdUI.Input txt_VerifyCode;
        private AntdUI.Button btn_code;
        private AntdUI.Label label1;
        private AntdUI.Button btn_register;
        private AntdUI.Button btn_tologin;
        private AntdUI.Button btn_exit;
        private System.Windows.Forms.Timer timer1;
    }
}
