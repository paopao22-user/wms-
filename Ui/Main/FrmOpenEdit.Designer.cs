namespace day07_3_WMS系统_Antd_UI.Ui.Main
{
    partial class FrmOpenEdit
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
            txt_PassWord = new AntdUI.Input();
            lbl_PassWord = new Label();
            txt_Phone = new AntdUI.Input();
            lbl_Phone = new Label();
            txt_Email = new AntdUI.Input();
            lbl_Email = new Label();
            txt_NickName = new AntdUI.Input();
            lbl_NickName = new Label();
            btnSaveEdit = new AntdUI.Button();
            btnCancel = new AntdUI.Button();
            SuspendLayout();
            // 
            // txt_PassWord
            // 
            txt_PassWord.Location = new Point(253, 126);
            txt_PassWord.Margin = new Padding(4);
            txt_PassWord.Name = "txt_PassWord";
            txt_PassWord.PlaceholderText = "请输入密码";
            txt_PassWord.Size = new Size(240, 36);
            txt_PassWord.TabIndex = 24;
            // 
            // lbl_PassWord
            // 
            lbl_PassWord.AutoSize = true;
            lbl_PassWord.Font = new Font("Microsoft YaHei UI", 12F, FontStyle.Bold);
            lbl_PassWord.Location = new Point(144, 126);
            lbl_PassWord.Margin = new Padding(4, 0, 4, 0);
            lbl_PassWord.Name = "lbl_PassWord";
            lbl_PassWord.Size = new Size(72, 27);
            lbl_PassWord.TabIndex = 23;
            lbl_PassWord.Text = "密码：";
            // 
            // txt_Phone
            // 
            txt_Phone.Location = new Point(253, 174);
            txt_Phone.Margin = new Padding(4);
            txt_Phone.Name = "txt_Phone";
            txt_Phone.PlaceholderText = "请输入手机号";
            txt_Phone.Size = new Size(190, 36);
            txt_Phone.TabIndex = 20;
            // 
            // lbl_Phone
            // 
            lbl_Phone.AutoSize = true;
            lbl_Phone.Font = new Font("Microsoft YaHei UI", 11F, FontStyle.Bold);
            lbl_Phone.Location = new Point(144, 174);
            lbl_Phone.Margin = new Padding(4, 0, 4, 0);
            lbl_Phone.Name = "lbl_Phone";
            lbl_Phone.Size = new Size(74, 26);
            lbl_Phone.TabIndex = 19;
            lbl_Phone.Text = "手机号:";
            // 
            // txt_Email
            // 
            txt_Email.Location = new Point(253, 218);
            txt_Email.Margin = new Padding(4);
            txt_Email.Name = "txt_Email";
            txt_Email.PlaceholderText = "请输入邮箱";
            txt_Email.Size = new Size(240, 36);
            txt_Email.TabIndex = 18;
            // 
            // lbl_Email
            // 
            lbl_Email.AutoSize = true;
            lbl_Email.Font = new Font("Microsoft YaHei UI", 11F, FontStyle.Bold);
            lbl_Email.Location = new Point(144, 213);
            lbl_Email.Margin = new Padding(4, 0, 4, 0);
            lbl_Email.Name = "lbl_Email";
            lbl_Email.Size = new Size(55, 26);
            lbl_Email.TabIndex = 17;
            lbl_Email.Text = "邮箱:";
            // 
            // txt_NickName
            // 
            txt_NickName.Location = new Point(253, 68);
            txt_NickName.Margin = new Padding(4);
            txt_NickName.Name = "txt_NickName";
            txt_NickName.PlaceholderText = "请输入匿名";
            txt_NickName.Size = new Size(240, 36);
            txt_NickName.TabIndex = 16;
            // 
            // lbl_NickName
            // 
            lbl_NickName.AutoSize = true;
            lbl_NickName.Font = new Font("Microsoft YaHei UI", 12F, FontStyle.Bold);
            lbl_NickName.Location = new Point(144, 68);
            lbl_NickName.Margin = new Padding(4, 0, 4, 0);
            lbl_NickName.Name = "lbl_NickName";
            lbl_NickName.Size = new Size(72, 27);
            lbl_NickName.TabIndex = 15;
            lbl_NickName.Text = "匿名：";
            // 
            // btnSaveEdit
            // 
            btnSaveEdit.Font = new Font("Microsoft YaHei UI", 11F, FontStyle.Bold);
            btnSaveEdit.Location = new Point(144, 301);
            btnSaveEdit.Margin = new Padding(4);
            btnSaveEdit.Name = "btnSaveEdit";
            btnSaveEdit.Radius = 8;
            btnSaveEdit.Size = new Size(110, 40);
            btnSaveEdit.TabIndex = 25;
            btnSaveEdit.Text = "保存修改";
            btnSaveEdit.Type = AntdUI.TTypeMini.Primary;
            btnSaveEdit.Click += btnSaveEdit_Click;
            // 
            // btnCancel
            // 
            btnCancel.Font = new Font("Microsoft YaHei UI", 11F, FontStyle.Bold);
            btnCancel.Location = new Point(349, 301);
            btnCancel.Margin = new Padding(4);
            btnCancel.Name = "btnCancel";
            btnCancel.Radius = 8;
            btnCancel.Size = new Size(110, 40);
            btnCancel.TabIndex = 26;
            btnCancel.Text = "取消";
            btnCancel.Type = AntdUI.TTypeMini.Primary;
            btnCancel.Click += btnCancel_Click;
            // 
            // FrmOpenEdit
            // 
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(626, 450);
            Controls.Add(btnCancel);
            Controls.Add(btnSaveEdit);
            Controls.Add(txt_PassWord);
            Controls.Add(lbl_PassWord);
            Controls.Add(txt_Phone);
            Controls.Add(lbl_Phone);
            Controls.Add(txt_Email);
            Controls.Add(lbl_Email);
            Controls.Add(txt_NickName);
            Controls.Add(lbl_NickName);
            Name = "FrmOpenEdit";
            Text = "编辑/添加对话框";
            Load += FrmOpenEdit_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private AntdUI.Input txt_PassWord;
        private Label lbl_PassWord;
        private AntdUI.Input txt_Phone;
        private Label lbl_Phone;
        private AntdUI.Input txt_Email;
        private Label lbl_Email;
        private AntdUI.Input txt_NickName;
        private Label lbl_NickName;
        private AntdUI.Button btnSaveEdit;
        private AntdUI.Button btnCancel;
    }
}