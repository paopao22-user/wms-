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
            pnlCategoryChart = new Panel();
            pnlTrendChart = new Panel();
            pnlAlertChart = new Panel();
            pnlProfile = new Panel();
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
            txt_UserName = new AntdUI.Input();
            lbl_UserName = new Label();
            txt_PassWord = new AntdUI.Input();
            lbl_PassWord = new Label();
            pnlRoot.SuspendLayout();
            pnlCharts.SuspendLayout();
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
            pnlRoot.Margin = new Padding(4, 4, 4, 4);
            pnlRoot.Name = "pnlRoot";
            pnlRoot.Padding = new Padding(36, 28, 36, 28);
            pnlRoot.Size = new Size(1409, 839);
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
            pnlCharts.Dock = DockStyle.Fill;
            pnlCharts.Location = new Point(36, 252);
            pnlCharts.Margin = new Padding(4, 4, 4, 4);
            pnlCharts.Name = "pnlCharts";
            pnlCharts.RowCount = 2;
            pnlCharts.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            pnlCharts.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            pnlCharts.Size = new Size(1337, 559);
            pnlCharts.TabIndex = 1;
            // 
            // pnlMonthlyChart
            // 
            pnlMonthlyChart.BackColor = Color.White;
            pnlMonthlyChart.BorderStyle = BorderStyle.FixedSingle;
            pnlMonthlyChart.Dock = DockStyle.Fill;
            pnlMonthlyChart.Location = new Point(0, 0);
            pnlMonthlyChart.Margin = new Padding(0, 0, 13, 12);
            pnlMonthlyChart.Name = "pnlMonthlyChart";
            pnlMonthlyChart.Size = new Size(655, 267);
            pnlMonthlyChart.TabIndex = 0;
            pnlMonthlyChart.Paint += pnlMonthlyChart_Paint;
            // 
            // pnlCategoryChart
            // 
            pnlCategoryChart.BackColor = Color.White;
            pnlCategoryChart.BorderStyle = BorderStyle.FixedSingle;
            pnlCategoryChart.Dock = DockStyle.Fill;
            pnlCategoryChart.Location = new Point(681, 0);
            pnlCategoryChart.Margin = new Padding(13, 0, 0, 12);
            pnlCategoryChart.Name = "pnlCategoryChart";
            pnlCategoryChart.Size = new Size(656, 267);
            pnlCategoryChart.TabIndex = 1;
            pnlCategoryChart.Paint += pnlCategoryChart_Paint;
            // 
            // pnlTrendChart
            // 
            pnlTrendChart.BackColor = Color.White;
            pnlTrendChart.BorderStyle = BorderStyle.FixedSingle;
            pnlTrendChart.Dock = DockStyle.Fill;
            pnlTrendChart.Location = new Point(0, 291);
            pnlTrendChart.Margin = new Padding(0, 12, 13, 0);
            pnlTrendChart.Name = "pnlTrendChart";
            pnlTrendChart.Size = new Size(655, 268);
            pnlTrendChart.TabIndex = 2;
            pnlTrendChart.Paint += pnlTrendChart_Paint;
            // 
            // pnlAlertChart
            // 
            pnlAlertChart.BackColor = Color.White;
            pnlAlertChart.BorderStyle = BorderStyle.FixedSingle;
            pnlAlertChart.Dock = DockStyle.Fill;
            pnlAlertChart.Location = new Point(681, 291);
            pnlAlertChart.Margin = new Padding(13, 12, 0, 0);
            pnlAlertChart.Name = "pnlAlertChart";
            pnlAlertChart.Size = new Size(656, 268);
            pnlAlertChart.TabIndex = 3;
            pnlAlertChart.Paint += pnlAlertChart_Paint;
            // 
            // pnlProfile
            // 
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
            pnlProfile.Location = new Point(36, 28);
            pnlProfile.Margin = new Padding(4, 4, 4, 4);
            pnlProfile.Name = "pnlProfile";
            pnlProfile.Size = new Size(1337, 224);
            pnlProfile.TabIndex = 0;
            // 
            // lblEditTip
            // 
            lblEditTip.AutoSize = true;
            lblEditTip.Cursor = Cursors.Hand;
            lblEditTip.Font = new Font("Microsoft YaHei UI", 10F);
            lblEditTip.ForeColor = Color.FromArgb(24, 144, 255);
            lblEditTip.Location = new Point(1183, 28);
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
            btnSaveProfile.Location = new Point(1157, 127);
            btnSaveProfile.Margin = new Padding(4, 4, 4, 4);
            btnSaveProfile.Name = "btnSaveProfile";
            btnSaveProfile.Radius = 8;
            btnSaveProfile.Size = new Size(144, 45);
            btnSaveProfile.TabIndex = 9;
            btnSaveProfile.Text = "保存修改";
            btnSaveProfile.Type = AntdUI.TTypeMini.Primary;
            btnSaveProfile.Click += btnSaveProfile_Click;
            // 
            // txt_Phone
            // 
            txt_Phone.Location = new Point(900, 114);
            txt_Phone.Margin = new Padding(4, 4, 4, 4);
            txt_Phone.Name = "txt_Phone";
            txt_Phone.PlaceholderText = "请输入手机号";
            txt_Phone.Size = new Size(231, 38);
            txt_Phone.TabIndex = 8;
            // 
            // lbl_Phone
            // 
            lbl_Phone.AutoSize = true;
            lbl_Phone.Font = new Font("Microsoft YaHei UI", 11F, FontStyle.Bold);
            lbl_Phone.Location = new Point(818, 125);
            lbl_Phone.Margin = new Padding(4, 0, 4, 0);
            lbl_Phone.Name = "lbl_Phone";
            lbl_Phone.Size = new Size(74, 26);
            lbl_Phone.TabIndex = 7;
            lbl_Phone.Text = "手机号:";
            // 
            // txt_Email
            // 
            txt_Email.Location = new Point(526, 182);
            txt_Email.Margin = new Padding(4, 4, 4, 4);
            txt_Email.Name = "txt_Email";
            txt_Email.PlaceholderText = "请输入邮箱";
            txt_Email.Size = new Size(231, 38);
            txt_Email.TabIndex = 6;
            // 
            // lbl_Email
            // 
            lbl_Email.AutoSize = true;
            lbl_Email.Font = new Font("Microsoft YaHei UI", 11F, FontStyle.Bold);
            lbl_Email.Location = new Point(453, 188);
            lbl_Email.Margin = new Padding(4, 0, 4, 0);
            lbl_Email.Name = "lbl_Email";
            lbl_Email.Size = new Size(55, 26);
            lbl_Email.TabIndex = 5;
            lbl_Email.Text = "邮箱:";
            // 
            // txt_NickName
            // 
            txt_NickName.Location = new Point(133, 125);
            txt_NickName.Margin = new Padding(4, 4, 4, 4);
            txt_NickName.Name = "txt_NickName";
            txt_NickName.PlaceholderText = "请输入匿名";
            txt_NickName.Size = new Size(283, 40);
            txt_NickName.TabIndex = 4;
            // 
            // lbl_NickName
            // 
            lbl_NickName.AutoSize = true;
            lbl_NickName.Font = new Font("Microsoft YaHei UI", 12F, FontStyle.Bold);
            lbl_NickName.Location = new Point(53, 132);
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
            lblRole.Location = new Point(173, 73);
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
            lblAdmin.Location = new Point(164, 21);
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
            pnlAvatar.Location = new Point(72, 21);
            pnlAvatar.Margin = new Padding(4, 4, 4, 4);
            pnlAvatar.Name = "pnlAvatar";
            pnlAvatar.Size = new Size(93, 85);
            pnlAvatar.TabIndex = 0;
            // 
            // lblAvatar
            // 
            lblAvatar.Dock = DockStyle.Fill;
            lblAvatar.Font = new Font("Microsoft YaHei UI", 28F, FontStyle.Bold);
            lblAvatar.ForeColor = Color.White;
            lblAvatar.Location = new Point(0, 0);
            lblAvatar.Margin = new Padding(4, 0, 4, 0);
            lblAvatar.Name = "lblAvatar";
            lblAvatar.Size = new Size(93, 85);
            lblAvatar.TabIndex = 0;
            lblAvatar.Text = "A";
            lblAvatar.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // txt_UserName
            // 
            txt_UserName.Location = new Point(133, 180);
            txt_UserName.Margin = new Padding(4);
            txt_UserName.Name = "txt_UserName";
            txt_UserName.PlaceholderText = "请输入账号";
            txt_UserName.Size = new Size(283, 40);
            txt_UserName.TabIndex = 12;
            // 
            // lbl_UserName
            // 
            lbl_UserName.AutoSize = true;
            lbl_UserName.Font = new Font("Microsoft YaHei UI", 12F, FontStyle.Bold);
            lbl_UserName.Location = new Point(53, 187);
            lbl_UserName.Margin = new Padding(4, 0, 4, 0);
            lbl_UserName.Name = "lbl_UserName";
            lbl_UserName.Size = new Size(72, 27);
            lbl_UserName.TabIndex = 11;
            lbl_UserName.Text = "账号：";
            // 
            // txt_PassWord
            // 
            txt_PassWord.Location = new Point(515, 119);
            txt_PassWord.Margin = new Padding(4);
            txt_PassWord.Name = "txt_PassWord";
            txt_PassWord.PlaceholderText = "请输入密码";
            txt_PassWord.Size = new Size(283, 40);
            txt_PassWord.TabIndex = 14;
            // 
            // lbl_PassWord
            // 
            lbl_PassWord.AutoSize = true;
            lbl_PassWord.Font = new Font("Microsoft YaHei UI", 12F, FontStyle.Bold);
            lbl_PassWord.Location = new Point(453, 125);
            lbl_PassWord.Margin = new Padding(4, 0, 4, 0);
            lbl_PassWord.Name = "lbl_PassWord";
            lbl_PassWord.Size = new Size(72, 27);
            lbl_PassWord.TabIndex = 13;
            lbl_PassWord.Text = "密码：";
            // 
            // FrmHome
            // 
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1409, 839);
            Controls.Add(pnlRoot);
            Margin = new Padding(4, 4, 4, 4);
            MinimumSize = new Size(1281, 792);
            Name = "FrmHome";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "WMS首页数据看板";
            pnlRoot.ResumeLayout(false);
            pnlCharts.ResumeLayout(false);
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
    }
}
