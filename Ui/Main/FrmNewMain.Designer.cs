namespace day07_3_WMS系统_Antd_UI.NewFrm
{
    partial class FrmNewMain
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


        private void InitializeComponent()
        {
            pnlSidebar = new AntdUI.Panel();
            menuFlow = new FlowLayoutPanel();
            pnlAvatar = new Panel();
            labAvatar = new AntdUI.Label();
            labUser = new AntdUI.Label();
            labRole = new AntdUI.Label();
            sepWms = new Panel();
            pnlWmsGroup = new Panel();
            labWmsIcon = new AntdUI.Label();
            labWmsTitle = new AntdUI.Label();
            labWmsArrow = new AntdUI.Label();
            button1 = new AntdUI.Button();
            pnlTopBar = new AntdUI.Panel();
            labBreadcrumb = new AntdUI.Label();
            labPageTitle = new AntdUI.Label();
            btnRefresh = new AntdUI.Button();
            pnlContent = new Panel();
            pnlSidebar.SuspendLayout();
            pnlAvatar.SuspendLayout();
            pnlWmsGroup.SuspendLayout();
            pnlTopBar.SuspendLayout();
            SuspendLayout();
            // 
            // pnlSidebar
            // 
            pnlSidebar.Back = Color.White;
            pnlSidebar.Controls.Add(pnlAvatar);
            pnlSidebar.Controls.Add(menuFlow);
            pnlSidebar.Dock = DockStyle.Left;
            pnlSidebar.Location = new Point(0, 0);
            pnlSidebar.Margin = new Padding(4);
            pnlSidebar.Name = "pnlSidebar";
            pnlSidebar.Radius = 0;
            pnlSidebar.Shadow = 4;
            pnlSidebar.Size = new Size(300, 978);
            pnlSidebar.TabIndex = 2;
            // 
            // menuFlow
            // 
            menuFlow.Location = new Point(0, 180);
            menuFlow.Name = "menuFlow";
            menuFlow.Size = new Size(300, 795);
            menuFlow.TabIndex = 0;
            // 
            // pnlAvatar
            // 
            pnlAvatar.BackColor = Color.FromArgb(24, 144, 255);
            pnlAvatar.Controls.Add(labAvatar);
            pnlAvatar.Controls.Add(labUser);
            pnlAvatar.Controls.Add(labRole);
            pnlAvatar.Dock = DockStyle.Top;
            pnlAvatar.Location = new Point(10, 10);
            pnlAvatar.Margin = new Padding(4);
            pnlAvatar.Name = "pnlAvatar";
            pnlAvatar.Size = new Size(280, 163);
            pnlAvatar.TabIndex = 1;
            // 
            // labAvatar
            // 
            labAvatar.Font = new Font("微软雅黑", 20F);
            labAvatar.ForeColor = Color.White;
            labAvatar.Location = new Point(-10, 0);
            labAvatar.Margin = new Padding(4);
            labAvatar.Name = "labAvatar";
            labAvatar.Size = new Size(93, 146);
            labAvatar.TabIndex = 0;
            labAvatar.Text = "👤";
            labAvatar.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // labUser
            // 
            labUser.AutoSizeMode = AntdUI.TAutoSize.Auto;
            labUser.Font = new Font("微软雅黑", 11F, FontStyle.Bold);
            labUser.ForeColor = Color.White;
            labUser.Location = new Point(106, 5);
            labUser.Margin = new Padding(4);
            labUser.Name = "labUser";
            labUser.Size = new Size(123, 49);
            labUser.TabIndex = 1;
            labUser.Text = "Admin";
            // 
            // labRole
            // 
            labRole.AutoSizeMode = AntdUI.TAutoSize.Auto;
            labRole.Font = new Font("微软雅黑", 8.5F);
            labRole.ForeColor = Color.FromArgb(200, 220, 255);
            labRole.Location = new Point(106, 73);
            labRole.Margin = new Padding(4);
            labRole.Name = "labRole";
            labRole.Size = new Size(142, 38);
            labRole.TabIndex = 2;
            labRole.Text = "超级管理员";
            // 
            // sepWms
            // 
            sepWms.BackColor = Color.FromArgb(240, 240, 240);
            sepWms.Location = new Point(25, 228);
            sepWms.Margin = new Padding(25, 8, 25, 5);
            sepWms.Name = "sepWms";
            sepWms.Size = new Size(250, 1);
            sepWms.TabIndex = 4;
            // 
            // pnlWmsGroup
            // 
            pnlWmsGroup.Controls.Add(labWmsIcon);
            pnlWmsGroup.Controls.Add(labWmsTitle);
            pnlWmsGroup.Controls.Add(labWmsArrow);
            pnlWmsGroup.Cursor = Cursors.Hand;
            pnlWmsGroup.Location = new Point(0, 234);
            pnlWmsGroup.Margin = new Padding(0);
            pnlWmsGroup.Name = "pnlWmsGroup";
            pnlWmsGroup.Size = new Size(300, 72);
            pnlWmsGroup.TabIndex = 5;
            pnlWmsGroup.Paint += pnlWmsGroup_Paint;
            // 
            // labWmsIcon
            // 
            labWmsIcon.Font = new Font("微软雅黑", 11F);
            labWmsIcon.Location = new Point(25, 15);
            labWmsIcon.Margin = new Padding(4);
            labWmsIcon.Name = "labWmsIcon";
            labWmsIcon.Size = new Size(30, 30);
            labWmsIcon.TabIndex = 0;
            labWmsIcon.Text = "📦";
            labWmsIcon.TextAlign = ContentAlignment.MiddleCenter;
            labWmsIcon.Click += labWmsIcon_Click;
            // 
            // labWmsTitle
            // 
            labWmsTitle.Font = new Font("微软雅黑", 10F, FontStyle.Bold);
            labWmsTitle.ForeColor = Color.FromArgb(38, 38, 38);
            labWmsTitle.Location = new Point(72, 11);
            labWmsTitle.Margin = new Padding(4);
            labWmsTitle.Name = "labWmsTitle";
            labWmsTitle.Size = new Size(210, 57);
            labWmsTitle.TabIndex = 1;
            labWmsTitle.Text = "WMS仓库管理";
            labWmsTitle.Click += labWmsTitle_Click;
            // 
            // labWmsArrow
            // 
            labWmsArrow.Font = new Font("微软雅黑", 7F);
            labWmsArrow.ForeColor = Color.FromArgb(140, 140, 140);
            labWmsArrow.Location = new Point(262, 18);
            labWmsArrow.Margin = new Padding(4);
            labWmsArrow.Name = "labWmsArrow";
            labWmsArrow.Size = new Size(20, 20);
            labWmsArrow.TabIndex = 2;
            labWmsArrow.Text = "▼";
            // 
            // button1
            // 
            button1.Cursor = Cursors.Hand;
            button1.Font = new Font("微软雅黑", 9F);
            button1.ForeColor = Color.FromArgb(89, 89, 89);
            button1.Ghost = true;
            button1.Location = new Point(30, 594);
            button1.Margin = new Padding(30, 0, 0, 0);
            button1.Name = "button1";
            button1.Radius = 0;
            button1.Size = new Size(270, 48);
            button1.TabIndex = 12;
            button1.Tag = "Dify问答";
            button1.Text = "退出";
            button1.TextAlign = ContentAlignment.MiddleLeft;
            button1.Click += button1_Click;
            // 
            // pnlTopBar
            // 
            pnlTopBar.Back = Color.White;
            pnlTopBar.Controls.Add(labBreadcrumb);
            pnlTopBar.Controls.Add(labPageTitle);
            pnlTopBar.Controls.Add(btnRefresh);
            pnlTopBar.Location = new Point(300, 0);
            pnlTopBar.Margin = new Padding(4);
            pnlTopBar.Name = "pnlTopBar";
            pnlTopBar.Radius = 0;
            pnlTopBar.Shadow = 2;
            pnlTopBar.Size = new Size(1200, 70);
            pnlTopBar.TabIndex = 1;
            // 
            // labBreadcrumb
            // 
            labBreadcrumb.Font = new Font("微软雅黑", 8.5F);
            labBreadcrumb.ForeColor = Color.FromArgb(153, 153, 153);
            labBreadcrumb.Location = new Point(30, 8);
            labBreadcrumb.Margin = new Padding(4);
            labBreadcrumb.Name = "labBreadcrumb";
            labBreadcrumb.Size = new Size(500, 20);
            labBreadcrumb.TabIndex = 0;
            labBreadcrumb.Text = "首页";
            // 
            // labPageTitle
            // 
            labPageTitle.Font = new Font("微软雅黑", 14F, FontStyle.Bold);
            labPageTitle.ForeColor = Color.FromArgb(38, 38, 38);
            labPageTitle.Location = new Point(30, 18);
            labPageTitle.Margin = new Padding(4);
            labPageTitle.Name = "labPageTitle";
            labPageTitle.Size = new Size(375, 45);
            labPageTitle.TabIndex = 1;
            labPageTitle.Text = "首页";
            // 
            // btnRefresh
            // 
            btnRefresh.Font = new Font("微软雅黑", 9F);
            btnRefresh.Ghost = true;
            btnRefresh.Location = new Point(1058, 15);
            btnRefresh.Margin = new Padding(4);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(112, 40);
            btnRefresh.TabIndex = 2;
            btnRefresh.Text = "刷新页面";
            // 
            // pnlContent
            // 
            pnlContent.Dock = DockStyle.Fill;
            pnlContent.Location = new Point(300, 0);
            pnlContent.Margin = new Padding(4);
            pnlContent.Name = "pnlContent";
            pnlContent.Size = new Size(1192, 978);
            pnlContent.TabIndex = 0;
            // 
            // FrmNewMain
            // 
            AutoScaleDimensions = new SizeF(240F, 240F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(240, 242, 245);
            ClientSize = new Size(1492, 978);
            Controls.Add(pnlContent);
            Controls.Add(pnlTopBar);
            Controls.Add(pnlSidebar);
            Margin = new Padding(4);
            MinimumSize = new Size(1367, 790);
            Name = "FrmNewMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "WMS仓库管理系统";
            WindowState = FormWindowState.Maximized;
            Load += FrmMain_Load;
            pnlSidebar.ResumeLayout(false);
            pnlAvatar.ResumeLayout(false);
            pnlAvatar.PerformLayout();
            pnlWmsGroup.ResumeLayout(false);
            pnlTopBar.ResumeLayout(false);
            ResumeLayout(false);
        }

        // 容器
        private AntdUI.Panel pnlSidebar;
        private System.Windows.Forms.Panel pnlAvatar;
        private FlowLayoutPanel menuFlow;
        private System.Windows.Forms.Panel pnlWmsGroup;
        private System.Windows.Forms.Panel sepWms;
        private AntdUI.Panel pnlTopBar;
        private System.Windows.Forms.Panel pnlContent;

        // 头像区
        private AntdUI.Label labAvatar;
        private AntdUI.Label labUser;
        private AntdUI.Label labRole;

        // 菜单按钮
        //private AntdUI.Button btnHome;
        //private AntdUI.Button btnUserMgr;
        //private AntdUI.Button btnPermMgr;
        //private AntdUI.Button btnRoleMgr;
        //private AntdUI.Button btnInbound;
        //private AntdUI.Button btnReceive;
        //private AntdUI.Button btnOutbound;
        //private AntdUI.Button btnInventory;
        //private AntdUI.Button btnPrint;
        //private AntdUI.Button btnDify;

        // WMS 分组
        private AntdUI.Label labWmsIcon;
        private AntdUI.Label labWmsTitle;
        private AntdUI.Label labWmsArrow;

        // 顶部栏
        private AntdUI.Label labPageTitle;
        private AntdUI.Label labBreadcrumb;
        private AntdUI.Button btnRefresh;
        private AntdUI.Button button1;
    }
}