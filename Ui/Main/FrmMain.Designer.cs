namespace day07_3_WMS系统_Antd_UI.Ui.Main
{
    partial class FrmMain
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
            AntdUI.HyperlinkLabel.LinkAppearance linkAppearance1 = new AntdUI.HyperlinkLabel.LinkAppearance();
            AntdUI.HyperlinkLabel.LinkAppearance linkAppearance2 = new AntdUI.HyperlinkLabel.LinkAppearance();
            dockPanel1 = new AntdUI.DockPanel();
            pnlContent = new AntdUI.Panel();
            pnlMenu = new AntdUI.Panel();
            lblwmsgroup = new AntdUI.Label();
            hyperlinkLabel1 = new AntdUI.HyperlinkLabel();
            menuFlow = new FlowLayoutPanel();
            btnStockIn = new AntdUI.Button();
            btnReceiving = new AntdUI.Button();
            btnOutbound = new AntdUI.Button();
            btnStockCount = new AntdUI.Button();
            btnPrint = new AntdUI.Button();
            btnExit = new AntdUI.Button();
            btnRoleManager = new AntdUI.Button();
            btnPreManager = new AntdUI.Button();
            btnUserManager = new AntdUI.Button();
            btnHome = new AntdUI.Button();
            pnlAvatar = new AntdUI.Panel();
            lblAvatar = new AntdUI.Label();
            lblRole = new AntdUI.Label();
            lblUser = new AntdUI.Label();
            pnlMenu.SuspendLayout();
            menuFlow.SuspendLayout();
            pnlAvatar.SuspendLayout();
            SuspendLayout();
            // 
            // dockPanel1
            // 
            dockPanel1.Location = new Point(0, 0);
            dockPanel1.Name = "dockPanel1";
            dockPanel1.Size = new Size(94, 29);
            dockPanel1.TabIndex = 0;
            dockPanel1.Text = "dockPanel1";
            // 
            // pnlContent
            // 
            pnlContent.Dock = DockStyle.Fill;
            pnlContent.Location = new Point(0, 0);
            pnlContent.Name = "pnlContent";
            pnlContent.Size = new Size(956, 450);
            pnlContent.TabIndex = 1;
            pnlContent.Text = "panel1";
            // 
            // pnlMenu
            // 
            pnlMenu.Controls.Add(lblwmsgroup);
            pnlMenu.Controls.Add(hyperlinkLabel1);
            pnlMenu.Controls.Add(menuFlow);
            pnlMenu.Controls.Add(btnRoleManager);
            pnlMenu.Controls.Add(btnPreManager);
            pnlMenu.Controls.Add(btnUserManager);
            pnlMenu.Controls.Add(btnHome);
            pnlMenu.Controls.Add(pnlAvatar);
            pnlMenu.Dock = DockStyle.Left;
            pnlMenu.Location = new Point(0, 0);
            pnlMenu.Name = "pnlMenu";
            pnlMenu.Size = new Size(198, 450);
            pnlMenu.TabIndex = 2;
            pnlMenu.Text = "panel1";
            // 
            // lblwmsgroup
            // 
            lblwmsgroup.Location = new Point(27, 231);
            lblwmsgroup.Name = "lblwmsgroup";
            lblwmsgroup.Size = new Size(112, 29);
            lblwmsgroup.TabIndex = 6;
            lblwmsgroup.Text = "WMS仓库管理";
            lblwmsgroup.Click += lblwms_Click;
            // 
            // hyperlinkLabel1
            // 
            hyperlinkLabel1.HoverStyle = linkAppearance1;
            hyperlinkLabel1.Location = new Point(0, 0);
            hyperlinkLabel1.Name = "hyperlinkLabel1";
            hyperlinkLabel1.NormalStyle = linkAppearance2;
            hyperlinkLabel1.Size = new Size(94, 29);
            hyperlinkLabel1.TabIndex = 5;
            hyperlinkLabel1.Text = "hyperlinkLabel1";
            // 
            // menuFlow
            // 
            menuFlow.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            menuFlow.AutoScroll = true;
            menuFlow.Controls.Add(btnStockIn);
            menuFlow.Controls.Add(btnReceiving);
            menuFlow.Controls.Add(btnOutbound);
            menuFlow.Controls.Add(btnStockCount);
            menuFlow.Controls.Add(btnPrint);
            menuFlow.Controls.Add(btnExit);
            menuFlow.FlowDirection = FlowDirection.TopDown;
            menuFlow.Location = new Point(22, 261);
            menuFlow.Margin = new Padding(5);
            menuFlow.Name = "menuFlow";
            menuFlow.Padding = new Padding(5, 2, 5, 2);
            menuFlow.Size = new Size(136, 200);
            menuFlow.TabIndex = 4;
            menuFlow.WrapContents = false;
            // 
            // btnStockIn
            // 
            btnStockIn.Location = new Point(13, 3);
            btnStockIn.Margin = new Padding(8, 1, 8, 1);
            btnStockIn.Name = "btnStockIn";
            btnStockIn.Size = new Size(112, 28);
            btnStockIn.TabIndex = 1;
            btnStockIn.Text = "入库管理";
            // 
            // btnReceiving
            // 
            btnReceiving.Location = new Point(13, 33);
            btnReceiving.Margin = new Padding(8, 1, 8, 1);
            btnReceiving.Name = "btnReceiving";
            btnReceiving.Size = new Size(112, 28);
            btnReceiving.TabIndex = 2;
            btnReceiving.Text = "收货管理";
            // 
            // btnOutbound
            // 
            btnOutbound.Location = new Point(13, 63);
            btnOutbound.Margin = new Padding(8, 1, 8, 1);
            btnOutbound.Name = "btnOutbound";
            btnOutbound.Size = new Size(112, 28);
            btnOutbound.TabIndex = 3;
            btnOutbound.Text = "出库管理";
            // 
            // btnStockCount
            // 
            btnStockCount.Location = new Point(13, 93);
            btnStockCount.Margin = new Padding(8, 1, 8, 1);
            btnStockCount.Name = "btnStockCount";
            btnStockCount.Size = new Size(112, 28);
            btnStockCount.TabIndex = 4;
            btnStockCount.Text = "月底盘点";
            // 
            // btnPrint
            // 
            btnPrint.Location = new Point(13, 123);
            btnPrint.Margin = new Padding(8, 1, 8, 1);
            btnPrint.Name = "btnPrint";
            btnPrint.Size = new Size(112, 28);
            btnPrint.TabIndex = 5;
            btnPrint.Text = "打印功能";
            // 
            // btnExit
            // 
            btnExit.Location = new Point(13, 153);
            btnExit.Margin = new Padding(8, 1, 8, 1);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(112, 28);
            btnExit.TabIndex = 6;
            btnExit.Text = "退出";
            // 
            // btnRoleManager
            // 
            btnRoleManager.Location = new Point(22, 196);
            btnRoleManager.Name = "btnRoleManager";
            btnRoleManager.Size = new Size(131, 29);
            btnRoleManager.TabIndex = 3;
            btnRoleManager.Text = "角色管理";
            // 
            // btnPreManager
            // 
            btnPreManager.Location = new Point(27, 161);
            btnPreManager.Name = "btnPreManager";
            btnPreManager.Size = new Size(131, 29);
            btnPreManager.TabIndex = 2;
            btnPreManager.Text = "权限管理";
            // 
            // btnUserManager
            // 
            btnUserManager.Location = new Point(27, 130);
            btnUserManager.Name = "btnUserManager";
            btnUserManager.Size = new Size(131, 29);
            btnUserManager.TabIndex = 1;
            btnUserManager.Text = "用户管理";
            // 
            // btnHome
            // 
            btnHome.Location = new Point(27, 100);
            btnHome.Name = "btnHome";
            btnHome.Size = new Size(131, 29);
            btnHome.TabIndex = 0;
            btnHome.Text = "首页";
            // 
            // pnlAvatar
            // 
            pnlAvatar.Back = Color.Brown;
            pnlAvatar.BackColor = SystemColors.Control;
            pnlAvatar.Controls.Add(lblAvatar);
            pnlAvatar.Controls.Add(lblRole);
            pnlAvatar.Controls.Add(lblUser);
            pnlAvatar.Location = new Point(3, 0);
            pnlAvatar.Name = "pnlAvatar";
            pnlAvatar.Size = new Size(195, 102);
            pnlAvatar.TabIndex = 0;
            pnlAvatar.Text = "👤";
            // 
            // lblAvatar
            // 
            lblAvatar.BackgroundImageLayout = ImageLayout.Zoom;
            lblAvatar.Font = new Font("Microsoft YaHei UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 134);
            lblAvatar.Location = new Point(5, 3);
            lblAvatar.Name = "lblAvatar";
            lblAvatar.Size = new Size(75, 89);
            lblAvatar.TabIndex = 2;
            lblAvatar.Text = "👤";
            lblAvatar.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblRole
            // 
            lblRole.Location = new Point(98, 60);
            lblRole.Name = "lblRole";
            lblRole.Size = new Size(94, 29);
            lblRole.TabIndex = 1;
            lblRole.Text = "超级管理员";
            lblRole.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblUser
            // 
            lblUser.Location = new Point(98, 12);
            lblUser.Name = "lblUser";
            lblUser.Size = new Size(94, 29);
            lblUser.TabIndex = 0;
            lblUser.Text = "Admin";
            lblUser.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // FrmMain
            // 
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(956, 450);
            Controls.Add(pnlMenu);
            Controls.Add(pnlContent);
            Controls.Add(dockPanel1);
            Name = "FrmMain";
            Text = "FrmMain";
            WindowState = FormWindowState.Maximized;
            Load += FrmMain_Load;
            pnlMenu.ResumeLayout(false);
            menuFlow.ResumeLayout(false);
            pnlAvatar.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private AntdUI.DockPanel dockPanel1;
        private AntdUI.Panel pnlContent;
        private AntdUI.Panel pnlMenu;
        private AntdUI.Panel pnlAvatar;
        private AntdUI.Label lblAvatar;
        private AntdUI.Label lblRole;
        private AntdUI.Label lblUser;
        private AntdUI.Button btnUserManager;
        private AntdUI.Button btnHome;
        private AntdUI.Button btnPreManager;
        private System.Windows.Forms.FlowLayoutPanel menuFlow;
        private AntdUI.Button btnRoleManager;
        private AntdUI.Button btnStockIn;
        private AntdUI.Button btnReceiving;
        private AntdUI.Button btnOutbound;
        private AntdUI.Button btnStockCount;
        private AntdUI.Button btnPrint;
        private AntdUI.Button btnExit;
        private AntdUI.Label lblwmsgroup;
        private AntdUI.HyperlinkLabel hyperlinkLabel1;
    }
}
