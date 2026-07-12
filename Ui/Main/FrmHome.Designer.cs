namespace day07_3_WMS系统_Antd_UI.Ui.Main
{
    /*
     * FrmHome.Designer.cs 只负责首页窗体布局。
     *
     * 这版布局参考用户截图，追求更简洁：
     * 1. 顶部是管理员资料区：头像、Admin、角色、编辑资料、资料输入框和保存按钮。
     * 2. 底部是 2x2 图表区：月度入出库、分类占比、7 日趋势、库存预警。
     * 3. 具体图表绘制代码在 FrmHome.cs 的 Paint 事件里。
     */
    partial class FrmHome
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
            pnlRoot = new Panel();
            pnlCharts = new TableLayoutPanel();
            pnlMonthlyChart = new Panel();
            myUserControl11 = new day07_3_WMS系统_Antd_UI.UserControls.MyUserControl1();
            pnlCategoryChart = new Panel();
            myUserControl21 = new day07_3_WMS系统_Antd_UI.UserControls.MyUserControl2();
            pnlTrendChart = new Panel();
            myUserControl31 = new day07_3_WMS系统_Antd_UI.UserControls.MyUserControl3();
            pnlAlertChart = new Panel();
            myUserControl41 = new day07_3_WMS系统_Antd_UI.UserControls.MyUserControl4();
            pnlProfile = new Panel();
            lblLastLoginTime = new AntdUI.Label();
            lblLastLoginTitle = new AntdUI.Label();
            txt_PassWord = new AntdUI.Input();
            lbl_PassWord = new Label();
            txt_UserName = new AntdUI.Input();
            lbl_UserName = new Label();
            lblEditTip = new Label();
            btnSaveProfile = new AntdUI.Button();
            txt_Phone = new AntdUI.Input();
            lbl_Phone = new Label();
            txt_Email = new AntdUI.Input();
            lbl_Email = new Label();
            txt_NickName = new AntdUI.Input();
            lbl_NickName = new Label();
            lblRole = new Label();
            lblAdmin = new Label();
            pnlAvatar = new Panel();
            lblAvatar = new Label();
            pnlRoot.SuspendLayout();
            pnlCharts.SuspendLayout();
            pnlMonthlyChart.SuspendLayout();
            pnlCategoryChart.SuspendLayout();
            pnlTrendChart.SuspendLayout();
            pnlAlertChart.SuspendLayout();
            pnlProfile.SuspendLayout();
            pnlAvatar.SuspendLayout();
            SuspendLayout();
            // 
            // pnlRoot
            // 
            pnlRoot.BackColor = Color.White;
            pnlRoot.Controls.Add(pnlCharts);
            pnlRoot.Controls.Add(pnlProfile);
            pnlRoot.Dock = DockStyle.Fill;
            pnlRoot.Location = new Point(0, 0);
            pnlRoot.Margin = new Padding(4);
            pnlRoot.Name = "pnlRoot";
            pnlRoot.Padding = new Padding(28, 20, 28, 20);
            pnlRoot.Size = new Size(1200, 620);
            pnlRoot.TabIndex = 0;
            // 
            // pnlCharts
            // 
            pnlCharts.ColumnCount = 2;
            pnlCharts.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            pnlCharts.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            pnlCharts.Controls.Add(pnlMonthlyChart, 0, 0);
            pnlCharts.Controls.Add(pnlCategoryChart, 1, 0);
            pnlCharts.Controls.Add(pnlTrendChart, 0, 1);
            pnlCharts.Controls.Add(pnlAlertChart, 1, 1);
            pnlCharts.Dock = DockStyle.Top;
            pnlCharts.Location = new Point(28, 194);
            pnlCharts.Margin = new Padding(4);
            pnlCharts.Name = "pnlCharts";
            pnlCharts.RowCount = 2;
            pnlCharts.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            pnlCharts.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            pnlCharts.Size = new Size(1144, 360);
            pnlCharts.TabIndex = 1;
            // 
            // pnlMonthlyChart
            // 
            pnlMonthlyChart.BackColor = Color.White;
            pnlMonthlyChart.BorderStyle = BorderStyle.FixedSingle;
            pnlMonthlyChart.Controls.Add(myUserControl11);
            pnlMonthlyChart.Dock = DockStyle.Fill;
            pnlMonthlyChart.Location = new Point(0, 0);
            pnlMonthlyChart.Margin = new Padding(0, 0, 8, 8);
            pnlMonthlyChart.Name = "pnlMonthlyChart";
            pnlMonthlyChart.Size = new Size(564, 172);
            pnlMonthlyChart.TabIndex = 0;
            // 
            // myUserControl11
            // 
            myUserControl11.Location = new Point(-1, 6);
            myUserControl11.Name = "myUserControl11";
            myUserControl11.Size = new Size(560, 154);
            myUserControl11.TabIndex = 0;
            // 
            // pnlCategoryChart
            // 
            pnlCategoryChart.BackColor = Color.White;
            pnlCategoryChart.BorderStyle = BorderStyle.FixedSingle;
            pnlCategoryChart.Controls.Add(myUserControl21);
            pnlCategoryChart.Dock = DockStyle.Fill;
            pnlCategoryChart.Location = new Point(580, 0);
            pnlCategoryChart.Margin = new Padding(8, 0, 0, 8);
            pnlCategoryChart.Name = "pnlCategoryChart";
            pnlCategoryChart.Size = new Size(564, 172);
            pnlCategoryChart.TabIndex = 1;
            // 
            // myUserControl21
            // 
            myUserControl21.Location = new Point(3, 4);
            myUserControl21.Name = "myUserControl21";
            myUserControl21.Size = new Size(556, 156);
            myUserControl21.TabIndex = 0;
            // 
            // pnlTrendChart
            // 
            pnlTrendChart.BackColor = Color.White;
            pnlTrendChart.BorderStyle = BorderStyle.FixedSingle;
            pnlTrendChart.Controls.Add(myUserControl31);
            pnlTrendChart.Dock = DockStyle.Fill;
            pnlTrendChart.Location = new Point(0, 188);
            pnlTrendChart.Margin = new Padding(0, 8, 8, 0);
            pnlTrendChart.Name = "pnlTrendChart";
            pnlTrendChart.Size = new Size(564, 172);
            pnlTrendChart.TabIndex = 2;
            // 
            // myUserControl31
            // 
            myUserControl31.Location = new Point(3, -6);
            myUserControl31.Name = "myUserControl31";
            myUserControl31.Size = new Size(556, 173);
            myUserControl31.TabIndex = 0;
            // 
            // pnlAlertChart
            // 
            pnlAlertChart.BackColor = Color.White;
            pnlAlertChart.BorderStyle = BorderStyle.FixedSingle;
            pnlAlertChart.Controls.Add(myUserControl41);
            pnlAlertChart.Dock = DockStyle.Fill;
            pnlAlertChart.Location = new Point(580, 188);
            pnlAlertChart.Margin = new Padding(8, 8, 0, 0);
            pnlAlertChart.Name = "pnlAlertChart";
            pnlAlertChart.Size = new Size(564, 172);
            pnlAlertChart.TabIndex = 3;
            // 
            // myUserControl41
            // 
            myUserControl41.Location = new Point(-1, 3);
            myUserControl41.Name = "myUserControl41";
            myUserControl41.Size = new Size(560, 164);
            myUserControl41.TabIndex = 0;
            // 
            // pnlProfile
            // 
            pnlProfile.Controls.Add(lblLastLoginTime);
            pnlProfile.Controls.Add(lblLastLoginTitle);
            pnlProfile.Controls.Add(txt_PassWord);
            pnlProfile.Controls.Add(lbl_PassWord);
            pnlProfile.Controls.Add(txt_UserName);
            pnlProfile.Controls.Add(lbl_UserName);
            pnlProfile.Controls.Add(lblEditTip);
            pnlProfile.Controls.Add(btnSaveProfile);
            pnlProfile.Controls.Add(txt_Phone);
            pnlProfile.Controls.Add(lbl_Phone);
            pnlProfile.Controls.Add(txt_Email);
            pnlProfile.Controls.Add(lbl_Email);
            pnlProfile.Controls.Add(txt_NickName);
            pnlProfile.Controls.Add(lbl_NickName);
            pnlProfile.Controls.Add(lblRole);
            pnlProfile.Controls.Add(lblAdmin);
            pnlProfile.Controls.Add(pnlAvatar);
            pnlProfile.Dock = DockStyle.Top;
            pnlProfile.Location = new Point(28, 20);
            pnlProfile.Margin = new Padding(4);
            pnlProfile.Name = "pnlProfile";
            pnlProfile.Size = new Size(1144, 174);
            pnlProfile.TabIndex = 0;
            // 
            // lblLastLoginTime
            // 
            lblLastLoginTime.Location = new Point(750, 16);
            lblLastLoginTime.Name = "lblLastLoginTime";
            lblLastLoginTime.Size = new Size(171, 29);
            lblLastLoginTime.TabIndex = 16;
            lblLastLoginTime.Text = "2024-01-15 09:30:00";
            // 
            // lblLastLoginTitle
            // 
            lblLastLoginTitle.Location = new Point(635, 16);
            lblLastLoginTitle.Name = "lblLastLoginTitle";
            lblLastLoginTitle.Size = new Size(94, 29);
            lblLastLoginTitle.TabIndex = 15;
            lblLastLoginTitle.Text = "上次登录:";
            // 
            // txt_PassWord
            // 
            txt_PassWord.Location = new Point(468, 94);
            txt_PassWord.Margin = new Padding(4);
            txt_PassWord.Name = "txt_PassWord";
            txt_PassWord.PlaceholderText = "请输入密码";
            txt_PassWord.Size = new Size(240, 36);
            txt_PassWord.TabIndex = 14;
            txt_PassWord.TextChanged += txt_PassWord_TextChanged;
            // 
            // lbl_PassWord
            // 
            lbl_PassWord.AutoSize = true;
            lbl_PassWord.Font = new Font("Microsoft YaHei UI", 12F, FontStyle.Bold);
            lbl_PassWord.Location = new Point(410, 100);
            lbl_PassWord.Margin = new Padding(4, 0, 4, 0);
            lbl_PassWord.Name = "lbl_PassWord";
            lbl_PassWord.Size = new Size(72, 27);
            lbl_PassWord.TabIndex = 13;
            lbl_PassWord.Text = "密码：";
            // 
            // txt_UserName
            // 
            txt_UserName.Enabled = false;
            txt_UserName.Location = new Point(120, 136);
            txt_UserName.Margin = new Padding(4);
            txt_UserName.Name = "txt_UserName";
            txt_UserName.PlaceholderText = "请输入账号";
            txt_UserName.Size = new Size(240, 36);
            txt_UserName.TabIndex = 12;
            // 
            // lbl_UserName
            // 
            lbl_UserName.AutoSize = true;
            lbl_UserName.Font = new Font("Microsoft YaHei UI", 12F, FontStyle.Bold);
            lbl_UserName.Location = new Point(48, 142);
            lbl_UserName.Margin = new Padding(4, 0, 4, 0);
            lbl_UserName.Name = "lbl_UserName";
            lbl_UserName.Size = new Size(72, 27);
            lbl_UserName.TabIndex = 11;
            lbl_UserName.Text = "账号：";
            // 
            // lblEditTip
            // 
            lblEditTip.AutoSize = true;
            lblEditTip.Cursor = Cursors.Hand;
            lblEditTip.Font = new Font("Microsoft YaHei UI", 10F);
            lblEditTip.ForeColor = Color.FromArgb(24, 144, 255);
            lblEditTip.Location = new Point(1020, 24);
            lblEditTip.Margin = new Padding(4, 0, 4, 0);
            lblEditTip.Name = "lblEditTip";
            lblEditTip.Size = new Size(78, 23);
            lblEditTip.TabIndex = 10;
            lblEditTip.Text = "编辑资料";
            lblEditTip.Click += lblEditTip_Click;
            // 
            // btnSaveProfile
            // 
            btnSaveProfile.Font = new Font("Microsoft YaHei UI", 11F, FontStyle.Bold);
            btnSaveProfile.Location = new Point(1030, 116);
            btnSaveProfile.Margin = new Padding(4);
            btnSaveProfile.Name = "btnSaveProfile";
            btnSaveProfile.Radius = 8;
            btnSaveProfile.Size = new Size(110, 40);
            btnSaveProfile.TabIndex = 9;
            btnSaveProfile.Text = "保存修改";
            btnSaveProfile.Type = AntdUI.TTypeMini.Primary;
            btnSaveProfile.Click += btnSaveProfile_Click;
            // 
            // txt_Phone
            // 
            txt_Phone.Location = new Point(824, 94);
            txt_Phone.Margin = new Padding(4);
            txt_Phone.Name = "txt_Phone";
            txt_Phone.PlaceholderText = "请输入手机号";
            txt_Phone.Size = new Size(190, 36);
            txt_Phone.TabIndex = 8;
            txt_Phone.TextChanged += txt_Phone_TextChanged;
            // 
            // lbl_Phone
            // 
            lbl_Phone.AutoSize = true;
            lbl_Phone.Font = new Font("Microsoft YaHei UI", 11F, FontStyle.Bold);
            lbl_Phone.Location = new Point(750, 100);
            lbl_Phone.Margin = new Padding(4, 0, 4, 0);
            lbl_Phone.Name = "lbl_Phone";
            lbl_Phone.Size = new Size(74, 26);
            lbl_Phone.TabIndex = 7;
            lbl_Phone.Text = "手机号:";
            // 
            // txt_Email
            // 
            txt_Email.Location = new Point(468, 136);
            txt_Email.Margin = new Padding(4);
            txt_Email.Name = "txt_Email";
            txt_Email.PlaceholderText = "请输入邮箱";
            txt_Email.Size = new Size(240, 36);
            txt_Email.TabIndex = 6;
            txt_Email.TextChanged += txt_Email_TextChanged;
            // 
            // lbl_Email
            // 
            lbl_Email.AutoSize = true;
            lbl_Email.Font = new Font("Microsoft YaHei UI", 11F, FontStyle.Bold);
            lbl_Email.Location = new Point(410, 142);
            lbl_Email.Margin = new Padding(4, 0, 4, 0);
            lbl_Email.Name = "lbl_Email";
            lbl_Email.Size = new Size(55, 26);
            lbl_Email.TabIndex = 5;
            lbl_Email.Text = "邮箱:";
            // 
            // txt_NickName
            // 
            txt_NickName.Location = new Point(120, 94);
            txt_NickName.Margin = new Padding(4);
            txt_NickName.Name = "txt_NickName";
            txt_NickName.PlaceholderText = "请输入匿名";
            txt_NickName.Size = new Size(240, 36);
            txt_NickName.TabIndex = 4;
            txt_NickName.TextChanged += txt_NickName_TextChanged;
            // 
            // lbl_NickName
            // 
            lbl_NickName.AutoSize = true;
            lbl_NickName.Font = new Font("Microsoft YaHei UI", 12F, FontStyle.Bold);
            lbl_NickName.Location = new Point(48, 100);
            lbl_NickName.Margin = new Padding(4, 0, 4, 0);
            lbl_NickName.Name = "lbl_NickName";
            lbl_NickName.Size = new Size(72, 27);
            lbl_NickName.TabIndex = 3;
            lbl_NickName.Text = "匿名：";
            // 
            // lblRole
            // 
            lblRole.AutoSize = true;
            lblRole.Font = new Font("Microsoft YaHei UI", 10F);
            lblRole.ForeColor = Color.FromArgb(145, 145, 145);
            lblRole.Location = new Point(140, 63);
            lblRole.Margin = new Padding(4, 0, 4, 0);
            lblRole.Name = "lblRole";
            lblRole.Size = new Size(95, 23);
            lblRole.TabIndex = 2;
            lblRole.Text = "超级管理员";
            // 
            // lblAdmin
            // 
            lblAdmin.AutoSize = true;
            lblAdmin.Font = new Font("Microsoft YaHei UI", 22F, FontStyle.Bold);
            lblAdmin.ForeColor = Color.FromArgb(31, 41, 55);
            lblAdmin.Location = new Point(136, 14);
            lblAdmin.Margin = new Padding(4, 0, 4, 0);
            lblAdmin.Name = "lblAdmin";
            lblAdmin.Size = new Size(146, 50);
            lblAdmin.TabIndex = 1;
            lblAdmin.Text = "Admin";
            // 
            // pnlAvatar
            // 
            pnlAvatar.BackColor = Color.FromArgb(24, 144, 255);
            pnlAvatar.Controls.Add(lblAvatar);
            pnlAvatar.Location = new Point(48, 18);
            pnlAvatar.Margin = new Padding(4);
            pnlAvatar.Name = "pnlAvatar";
            pnlAvatar.Size = new Size(76, 70);
            pnlAvatar.TabIndex = 0;
            // 
            // lblAvatar
            // 
            lblAvatar.Dock = DockStyle.Fill;
            lblAvatar.Font = new Font("Microsoft YaHei UI", 28F, FontStyle.Bold);
            lblAvatar.ForeColor = Color.White;
            lblAvatar.Image = Properties.Resources.dog_7719758_1280;
            lblAvatar.Location = new Point(0, 0);
            lblAvatar.Margin = new Padding(4, 0, 4, 0);
            lblAvatar.Name = "lblAvatar";
            lblAvatar.Size = new Size(76, 70);
            lblAvatar.TabIndex = 0;
            lblAvatar.Text = "A";
            lblAvatar.TextAlign = ContentAlignment.MiddleCenter;
            lblAvatar.Click += lblAvatar_Click;
            // 
            // FrmHome
            // 
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1200, 620);
            Controls.Add(pnlRoot);
            Margin = new Padding(4);
            MinimumSize = new Size(1000, 600);
            Name = "FrmHome";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "WMS首页数据看板";
            Load += FrmHome_Load;
            pnlRoot.ResumeLayout(false);
            pnlCharts.ResumeLayout(false);
            pnlMonthlyChart.ResumeLayout(false);
            pnlCategoryChart.ResumeLayout(false);
            pnlTrendChart.ResumeLayout(false);
            pnlAlertChart.ResumeLayout(false);
            pnlProfile.ResumeLayout(false);
            pnlProfile.PerformLayout();
            pnlAvatar.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlRoot;
        private System.Windows.Forms.Panel pnlProfile;
        private System.Windows.Forms.Panel pnlAvatar;
        private System.Windows.Forms.Label lblAvatar;
        private System.Windows.Forms.Label lblAdmin;
        private System.Windows.Forms.Label lblRole;
        private System.Windows.Forms.Label lbl_NickName;
        private AntdUI.Input txt_NickName;
        private System.Windows.Forms.Label lbl_Email;
        private AntdUI.Input txt_Email;
        private System.Windows.Forms.Label lbl_Phone;
        private AntdUI.Input txt_Phone;
        private AntdUI.Button btnSaveProfile;
        private System.Windows.Forms.Label lblEditTip;
        private System.Windows.Forms.TableLayoutPanel pnlCharts;
        private System.Windows.Forms.Panel pnlMonthlyChart;
        private System.Windows.Forms.Panel pnlCategoryChart;
        private System.Windows.Forms.Panel pnlTrendChart;
        private System.Windows.Forms.Panel pnlAlertChart;
        private AntdUI.Input txt_PassWord;
        private Label lbl_PassWord;
        private AntdUI.Input txt_UserName;
        private Label lbl_UserName;
        private UserControls.MyUserControl1 myUserControl11;
        private UserControls.MyUserControl2 myUserControl21;
        private UserControls.MyUserControl3 myUserControl31;
        private UserControls.MyUserControl4 myUserControl41;
        private AntdUI.Label lblLastLoginTitle;
        private AntdUI.Label lblLastLoginTime;
    }
}
