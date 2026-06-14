namespace day07_3_WMS系统_Antd_UI.Ui.Main
{
    /*
     * FrmMain.Designer.cs 只负责主窗体的可视化布局。
     *
     * 这里把 WMS 主页面拆成三块：
     * 1. pnlMenu：左侧菜单，展示首页、用户、权限、角色、入库、出库等模块入口。
     * 2. pnlTop：右侧顶部标题和面包屑，告诉用户当前在哪个模块。
     * 3. pnlBody：右侧内容区，目前用户管理模块可以做增删改查，其它模块先显示占位说明。
     *
     * 业务代码不要写在 Designer 里，按钮点击、数据读取、保存等逻辑都在 FrmMain.cs。
     */
    partial class FrmMain
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();

            // 左侧 WMS 菜单区：后续新增模块时，优先在这里加菜单按钮。
            pnlMenu = new System.Windows.Forms.Panel();
            btnMenuDify = new System.Windows.Forms.Button();
            btnMenuPrint = new System.Windows.Forms.Button();
            btnMenuInventory = new System.Windows.Forms.Button();
            btnMenuOutbound = new System.Windows.Forms.Button();
            btnMenuReceive = new System.Windows.Forms.Button();
            btnMenuInbound = new System.Windows.Forms.Button();
            lblWarehouseGroup = new System.Windows.Forms.Label();
            btnMenuChart = new System.Windows.Forms.Button();
            btnMenuRole = new System.Windows.Forms.Button();
            btnMenuPermission = new System.Windows.Forms.Button();
            btnMenuUser = new System.Windows.Forms.Button();
            btnMenuHome = new System.Windows.Forms.Button();
            lblSystemGroup = new System.Windows.Forms.Label();
            pnlAdmin = new System.Windows.Forms.Panel();
            lblAdmin = new System.Windows.Forms.Label();

            // 右侧主内容区：顶部标题 + 内容容器。
            pnlContent = new System.Windows.Forms.Panel();
            pnlBody = new System.Windows.Forms.Panel();

            // 用户管理模块：当前已实现个人信息增删改查。
            pnlUserModule = new System.Windows.Forms.Panel();
            userGrid = new System.Windows.Forms.DataGridView();
            colId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colNickName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colUserName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colPassWord = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colEmail = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colPhone = new System.Windows.Forms.DataGridViewTextBoxColumn();
            lblStatus = new System.Windows.Forms.Label();
            pnlEdit = new System.Windows.Forms.Panel();
            btnClear = new AntdUI.Button();
            btnDelete = new AntdUI.Button();
            btnSave = new AntdUI.Button();
            txtPhone = new AntdUI.Input();
            lblPhone = new System.Windows.Forms.Label();
            txtEmail = new AntdUI.Input();
            lblEmail = new System.Windows.Forms.Label();
            txtPassWord = new AntdUI.Input();
            lblPassWord = new System.Windows.Forms.Label();
            txtUserName = new AntdUI.Input();
            lblUserName = new System.Windows.Forms.Label();
            txtNickName = new AntdUI.Input();
            lblNickName = new System.Windows.Forms.Label();
            pnlSearch = new System.Windows.Forms.Panel();
            btnReload = new AntdUI.Button();
            btnSearch = new AntdUI.Button();
            txtKeyword = new AntdUI.Input();

            // 未实现模块的占位区：菜单先能点，具体页面以后再接入。
            pnlPlaceholder = new System.Windows.Forms.Panel();
            lblPlaceholderDesc = new System.Windows.Forms.Label();
            lblPlaceholderTitle = new System.Windows.Forms.Label();
            pnlTop = new System.Windows.Forms.Panel();
            lblHeader = new System.Windows.Forms.Label();
            lblBreadcrumb = new System.Windows.Forms.Label();
            pnlMenu.SuspendLayout();
            pnlAdmin.SuspendLayout();
            pnlContent.SuspendLayout();
            pnlBody.SuspendLayout();
            pnlUserModule.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)userGrid).BeginInit();
            pnlEdit.SuspendLayout();
            pnlSearch.SuspendLayout();
            pnlPlaceholder.SuspendLayout();
            pnlTop.SuspendLayout();
            SuspendLayout();
            // 
            // pnlMenu
            // 
            pnlMenu.BackColor = System.Drawing.Color.White;
            pnlMenu.Controls.Add(btnMenuDify);
            pnlMenu.Controls.Add(btnMenuPrint);
            pnlMenu.Controls.Add(btnMenuInventory);
            pnlMenu.Controls.Add(btnMenuOutbound);
            pnlMenu.Controls.Add(btnMenuReceive);
            pnlMenu.Controls.Add(btnMenuInbound);
            pnlMenu.Controls.Add(lblWarehouseGroup);
            pnlMenu.Controls.Add(btnMenuChart);
            pnlMenu.Controls.Add(btnMenuRole);
            pnlMenu.Controls.Add(btnMenuPermission);
            pnlMenu.Controls.Add(btnMenuUser);
            pnlMenu.Controls.Add(btnMenuHome);
            pnlMenu.Controls.Add(lblSystemGroup);
            pnlMenu.Controls.Add(pnlAdmin);
            pnlMenu.Dock = System.Windows.Forms.DockStyle.Left;
            pnlMenu.Location = new System.Drawing.Point(0, 0);
            pnlMenu.Name = "pnlMenu";
            pnlMenu.Size = new System.Drawing.Size(196, 680);
            pnlMenu.TabIndex = 0;
            // 
            // btnMenuDify
            // 
            btnMenuDify.Dock = System.Windows.Forms.DockStyle.Top;
            btnMenuDify.FlatAppearance.BorderSize = 0;
            btnMenuDify.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnMenuDify.Font = new System.Drawing.Font("Microsoft YaHei UI", 10F);
            btnMenuDify.ForeColor = System.Drawing.Color.FromArgb(90, 96, 108);
            btnMenuDify.Location = new System.Drawing.Point(0, 426);
            btnMenuDify.Name = "btnMenuDify";
            btnMenuDify.Padding = new System.Windows.Forms.Padding(32, 0, 0, 0);
            btnMenuDify.Size = new System.Drawing.Size(196, 34);
            btnMenuDify.TabIndex = 13;
            btnMenuDify.Text = "Dify问答";
            btnMenuDify.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            btnMenuDify.UseVisualStyleBackColor = true;
            btnMenuDify.Click += btnMenuDify_Click;
            // 
            // btnMenuPrint
            // 
            btnMenuPrint.Dock = System.Windows.Forms.DockStyle.Top;
            btnMenuPrint.FlatAppearance.BorderSize = 0;
            btnMenuPrint.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnMenuPrint.Font = new System.Drawing.Font("Microsoft YaHei UI", 10F);
            btnMenuPrint.ForeColor = System.Drawing.Color.FromArgb(90, 96, 108);
            btnMenuPrint.Location = new System.Drawing.Point(0, 392);
            btnMenuPrint.Name = "btnMenuPrint";
            btnMenuPrint.Padding = new System.Windows.Forms.Padding(32, 0, 0, 0);
            btnMenuPrint.Size = new System.Drawing.Size(196, 34);
            btnMenuPrint.TabIndex = 12;
            btnMenuPrint.Text = "打印功能";
            btnMenuPrint.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            btnMenuPrint.UseVisualStyleBackColor = true;
            btnMenuPrint.Click += btnMenuPrint_Click;
            // 
            // btnMenuInventory
            // 
            btnMenuInventory.Dock = System.Windows.Forms.DockStyle.Top;
            btnMenuInventory.FlatAppearance.BorderSize = 0;
            btnMenuInventory.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnMenuInventory.Font = new System.Drawing.Font("Microsoft YaHei UI", 10F);
            btnMenuInventory.ForeColor = System.Drawing.Color.FromArgb(90, 96, 108);
            btnMenuInventory.Location = new System.Drawing.Point(0, 358);
            btnMenuInventory.Name = "btnMenuInventory";
            btnMenuInventory.Padding = new System.Windows.Forms.Padding(32, 0, 0, 0);
            btnMenuInventory.Size = new System.Drawing.Size(196, 34);
            btnMenuInventory.TabIndex = 11;
            btnMenuInventory.Text = "月底盘点";
            btnMenuInventory.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            btnMenuInventory.UseVisualStyleBackColor = true;
            btnMenuInventory.Click += btnMenuInventory_Click;
            // 
            // btnMenuOutbound
            // 
            btnMenuOutbound.Dock = System.Windows.Forms.DockStyle.Top;
            btnMenuOutbound.FlatAppearance.BorderSize = 0;
            btnMenuOutbound.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnMenuOutbound.Font = new System.Drawing.Font("Microsoft YaHei UI", 10F);
            btnMenuOutbound.ForeColor = System.Drawing.Color.FromArgb(90, 96, 108);
            btnMenuOutbound.Location = new System.Drawing.Point(0, 324);
            btnMenuOutbound.Name = "btnMenuOutbound";
            btnMenuOutbound.Padding = new System.Windows.Forms.Padding(32, 0, 0, 0);
            btnMenuOutbound.Size = new System.Drawing.Size(196, 34);
            btnMenuOutbound.TabIndex = 10;
            btnMenuOutbound.Text = "出库管理";
            btnMenuOutbound.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            btnMenuOutbound.UseVisualStyleBackColor = true;
            btnMenuOutbound.Click += btnMenuOutbound_Click;
            // 
            // btnMenuReceive
            // 
            btnMenuReceive.Dock = System.Windows.Forms.DockStyle.Top;
            btnMenuReceive.FlatAppearance.BorderSize = 0;
            btnMenuReceive.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnMenuReceive.Font = new System.Drawing.Font("Microsoft YaHei UI", 10F);
            btnMenuReceive.ForeColor = System.Drawing.Color.FromArgb(90, 96, 108);
            btnMenuReceive.Location = new System.Drawing.Point(0, 290);
            btnMenuReceive.Name = "btnMenuReceive";
            btnMenuReceive.Padding = new System.Windows.Forms.Padding(32, 0, 0, 0);
            btnMenuReceive.Size = new System.Drawing.Size(196, 34);
            btnMenuReceive.TabIndex = 9;
            btnMenuReceive.Text = "收货管理";
            btnMenuReceive.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            btnMenuReceive.UseVisualStyleBackColor = true;
            btnMenuReceive.Click += btnMenuReceive_Click;
            // 
            // btnMenuInbound
            // 
            btnMenuInbound.Dock = System.Windows.Forms.DockStyle.Top;
            btnMenuInbound.FlatAppearance.BorderSize = 0;
            btnMenuInbound.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnMenuInbound.Font = new System.Drawing.Font("Microsoft YaHei UI", 10F);
            btnMenuInbound.ForeColor = System.Drawing.Color.FromArgb(90, 96, 108);
            btnMenuInbound.Location = new System.Drawing.Point(0, 256);
            btnMenuInbound.Name = "btnMenuInbound";
            btnMenuInbound.Padding = new System.Windows.Forms.Padding(32, 0, 0, 0);
            btnMenuInbound.Size = new System.Drawing.Size(196, 34);
            btnMenuInbound.TabIndex = 8;
            btnMenuInbound.Text = "入库管理";
            btnMenuInbound.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            btnMenuInbound.UseVisualStyleBackColor = true;
            btnMenuInbound.Click += btnMenuInbound_Click;
            // 
            // lblWarehouseGroup
            // 
            lblWarehouseGroup.Dock = System.Windows.Forms.DockStyle.Top;
            lblWarehouseGroup.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F);
            lblWarehouseGroup.ForeColor = System.Drawing.Color.FromArgb(150, 156, 166);
            lblWarehouseGroup.Location = new System.Drawing.Point(0, 230);
            lblWarehouseGroup.Name = "lblWarehouseGroup";
            lblWarehouseGroup.Padding = new System.Windows.Forms.Padding(18, 0, 0, 0);
            lblWarehouseGroup.Size = new System.Drawing.Size(196, 26);
            lblWarehouseGroup.TabIndex = 7;
            lblWarehouseGroup.Text = "仓库业务";
            lblWarehouseGroup.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnMenuChart
            // 
            btnMenuChart.Dock = System.Windows.Forms.DockStyle.Top;
            btnMenuChart.FlatAppearance.BorderSize = 0;
            btnMenuChart.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnMenuChart.Font = new System.Drawing.Font("Microsoft YaHei UI", 10F);
            btnMenuChart.ForeColor = System.Drawing.Color.FromArgb(90, 96, 108);
            btnMenuChart.Location = new System.Drawing.Point(0, 196);
            btnMenuChart.Name = "btnMenuChart";
            btnMenuChart.Padding = new System.Windows.Forms.Padding(32, 0, 0, 0);
            btnMenuChart.Size = new System.Drawing.Size(196, 34);
            btnMenuChart.TabIndex = 6;
            btnMenuChart.Text = "数据可视化";
            btnMenuChart.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            btnMenuChart.UseVisualStyleBackColor = true;
            btnMenuChart.Click += btnMenuChart_Click;
            // 
            // btnMenuRole
            // 
            btnMenuRole.Dock = System.Windows.Forms.DockStyle.Top;
            btnMenuRole.FlatAppearance.BorderSize = 0;
            btnMenuRole.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnMenuRole.Font = new System.Drawing.Font("Microsoft YaHei UI", 10F);
            btnMenuRole.ForeColor = System.Drawing.Color.FromArgb(90, 96, 108);
            btnMenuRole.Location = new System.Drawing.Point(0, 162);
            btnMenuRole.Name = "btnMenuRole";
            btnMenuRole.Padding = new System.Windows.Forms.Padding(32, 0, 0, 0);
            btnMenuRole.Size = new System.Drawing.Size(196, 34);
            btnMenuRole.TabIndex = 5;
            btnMenuRole.Text = "角色管理";
            btnMenuRole.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            btnMenuRole.UseVisualStyleBackColor = true;
            btnMenuRole.Click += btnMenuRole_Click;
            // 
            // btnMenuPermission
            // 
            btnMenuPermission.Dock = System.Windows.Forms.DockStyle.Top;
            btnMenuPermission.FlatAppearance.BorderSize = 0;
            btnMenuPermission.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnMenuPermission.Font = new System.Drawing.Font("Microsoft YaHei UI", 10F);
            btnMenuPermission.ForeColor = System.Drawing.Color.FromArgb(90, 96, 108);
            btnMenuPermission.Location = new System.Drawing.Point(0, 128);
            btnMenuPermission.Name = "btnMenuPermission";
            btnMenuPermission.Padding = new System.Windows.Forms.Padding(32, 0, 0, 0);
            btnMenuPermission.Size = new System.Drawing.Size(196, 34);
            btnMenuPermission.TabIndex = 4;
            btnMenuPermission.Text = "权限管理";
            btnMenuPermission.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            btnMenuPermission.UseVisualStyleBackColor = true;
            btnMenuPermission.Click += btnMenuPermission_Click;
            // 
            // btnMenuUser
            // 
            btnMenuUser.BackColor = System.Drawing.Color.FromArgb(230, 245, 255);
            btnMenuUser.Dock = System.Windows.Forms.DockStyle.Top;
            btnMenuUser.FlatAppearance.BorderSize = 0;
            btnMenuUser.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnMenuUser.Font = new System.Drawing.Font("Microsoft YaHei UI", 10F, System.Drawing.FontStyle.Bold);
            btnMenuUser.ForeColor = System.Drawing.Color.FromArgb(24, 144, 255);
            btnMenuUser.Location = new System.Drawing.Point(0, 94);
            btnMenuUser.Name = "btnMenuUser";
            btnMenuUser.Padding = new System.Windows.Forms.Padding(32, 0, 0, 0);
            btnMenuUser.Size = new System.Drawing.Size(196, 34);
            btnMenuUser.TabIndex = 3;
            btnMenuUser.Text = "用户管理";
            btnMenuUser.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            btnMenuUser.UseVisualStyleBackColor = false;
            btnMenuUser.Click += btnMenuUser_Click;
            // 
            // btnMenuHome
            // 
            btnMenuHome.Dock = System.Windows.Forms.DockStyle.Top;
            btnMenuHome.FlatAppearance.BorderSize = 0;
            btnMenuHome.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnMenuHome.Font = new System.Drawing.Font("Microsoft YaHei UI", 10F);
            btnMenuHome.ForeColor = System.Drawing.Color.FromArgb(90, 96, 108);
            btnMenuHome.Location = new System.Drawing.Point(0, 60);
            btnMenuHome.Name = "btnMenuHome";
            btnMenuHome.Padding = new System.Windows.Forms.Padding(32, 0, 0, 0);
            btnMenuHome.Size = new System.Drawing.Size(196, 34);
            btnMenuHome.TabIndex = 2;
            btnMenuHome.Text = "首页";
            btnMenuHome.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            btnMenuHome.UseVisualStyleBackColor = true;
            btnMenuHome.Click += btnMenuHome_Click;
            // 
            // lblSystemGroup
            // 
            lblSystemGroup.Dock = System.Windows.Forms.DockStyle.Top;
            lblSystemGroup.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F);
            lblSystemGroup.ForeColor = System.Drawing.Color.FromArgb(150, 156, 166);
            lblSystemGroup.Location = new System.Drawing.Point(0, 34);
            lblSystemGroup.Name = "lblSystemGroup";
            lblSystemGroup.Padding = new System.Windows.Forms.Padding(18, 0, 0, 0);
            lblSystemGroup.Size = new System.Drawing.Size(196, 26);
            lblSystemGroup.TabIndex = 1;
            lblSystemGroup.Text = "系统管理";
            lblSystemGroup.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlAdmin
            // 
            pnlAdmin.BackColor = System.Drawing.Color.FromArgb(24, 144, 255);
            pnlAdmin.Controls.Add(lblAdmin);
            pnlAdmin.Dock = System.Windows.Forms.DockStyle.Top;
            pnlAdmin.Location = new System.Drawing.Point(0, 0);
            pnlAdmin.Name = "pnlAdmin";
            pnlAdmin.Size = new System.Drawing.Size(196, 34);
            pnlAdmin.TabIndex = 0;
            // 
            // lblAdmin
            // 
            lblAdmin.Dock = System.Windows.Forms.DockStyle.Fill;
            lblAdmin.Font = new System.Drawing.Font("Microsoft YaHei UI", 12F, System.Drawing.FontStyle.Bold);
            lblAdmin.ForeColor = System.Drawing.Color.White;
            lblAdmin.Location = new System.Drawing.Point(0, 0);
            lblAdmin.Name = "lblAdmin";
            lblAdmin.Size = new System.Drawing.Size(196, 34);
            lblAdmin.TabIndex = 0;
            lblAdmin.Text = "Admin";
            lblAdmin.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlContent
            // 
            pnlContent.BackColor = System.Drawing.Color.White;
            pnlContent.Controls.Add(pnlBody);
            pnlContent.Controls.Add(pnlTop);
            pnlContent.Dock = System.Windows.Forms.DockStyle.Fill;
            pnlContent.Location = new System.Drawing.Point(196, 0);
            pnlContent.Name = "pnlContent";
            pnlContent.Size = new System.Drawing.Size(928, 680);
            pnlContent.TabIndex = 1;
            // 
            // pnlBody
            // 
            pnlBody.BackColor = System.Drawing.Color.White;
            pnlBody.Controls.Add(pnlUserModule);
            pnlBody.Controls.Add(pnlPlaceholder);
            pnlBody.Dock = System.Windows.Forms.DockStyle.Fill;
            pnlBody.Location = new System.Drawing.Point(0, 72);
            pnlBody.Name = "pnlBody";
            pnlBody.Padding = new System.Windows.Forms.Padding(20, 10, 20, 20);
            pnlBody.Size = new System.Drawing.Size(928, 608);
            pnlBody.TabIndex = 1;
            // 
            // pnlUserModule
            // 
            pnlUserModule.Controls.Add(userGrid);
            pnlUserModule.Controls.Add(lblStatus);
            pnlUserModule.Controls.Add(pnlEdit);
            pnlUserModule.Controls.Add(pnlSearch);
            pnlUserModule.Dock = System.Windows.Forms.DockStyle.Fill;
            pnlUserModule.Location = new System.Drawing.Point(20, 10);
            pnlUserModule.Name = "pnlUserModule";
            pnlUserModule.Size = new System.Drawing.Size(888, 578);
            pnlUserModule.TabIndex = 0;
            // 
            // userGrid
            // 
            userGrid.AllowUserToAddRows = false;
            userGrid.AllowUserToDeleteRows = false;
            userGrid.AllowUserToResizeRows = false;
            userGrid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            userGrid.BackgroundColor = System.Drawing.Color.White;
            userGrid.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            userGrid.ColumnHeadersHeight = 40;
            userGrid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { colId, colNickName, colUserName, colPassWord, colEmail, colPhone });
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft YaHei UI", 9.5F);
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(75, 85, 99);
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(230, 247, 255);
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.FromArgb(24, 144, 255);
            userGrid.DefaultCellStyle = dataGridViewCellStyle1;
            userGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            userGrid.EnableHeadersVisualStyles = false;
            userGrid.Location = new System.Drawing.Point(0, 206);
            userGrid.MultiSelect = false;
            userGrid.Name = "userGrid";
            userGrid.ReadOnly = true;
            userGrid.RowHeadersVisible = false;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(250, 250, 252);
            userGrid.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle2;
            userGrid.RowTemplate.Height = 36;
            userGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            userGrid.Size = new System.Drawing.Size(888, 344);
            userGrid.TabIndex = 2;
            userGrid.SelectionChanged += userGrid_SelectionChanged;
            // 
            // colId
            // 
            colId.DataPropertyName = "Id";
            colId.FillWeight = 170F;
            colId.HeaderText = "ID";
            colId.Name = "colId";
            colId.ReadOnly = true;
            // 
            // colNickName
            // 
            colNickName.DataPropertyName = "NickName";
            colNickName.HeaderText = "昵称";
            colNickName.Name = "colNickName";
            colNickName.ReadOnly = true;
            // 
            // colUserName
            // 
            colUserName.DataPropertyName = "UserName";
            colUserName.HeaderText = "账号";
            colUserName.Name = "colUserName";
            colUserName.ReadOnly = true;
            // 
            // colPassWord
            // 
            colPassWord.DataPropertyName = "PassWord";
            colPassWord.HeaderText = "密码";
            colPassWord.Name = "colPassWord";
            colPassWord.ReadOnly = true;
            // 
            // colEmail
            // 
            colEmail.DataPropertyName = "Email";
            colEmail.FillWeight = 150F;
            colEmail.HeaderText = "邮箱";
            colEmail.Name = "colEmail";
            colEmail.ReadOnly = true;
            // 
            // colPhone
            // 
            colPhone.DataPropertyName = "Phone";
            colPhone.FillWeight = 120F;
            colPhone.HeaderText = "手机号";
            colPhone.Name = "colPhone";
            colPhone.ReadOnly = true;
            // 
            // lblStatus
            // 
            lblStatus.Dock = System.Windows.Forms.DockStyle.Bottom;
            lblStatus.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F);
            lblStatus.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            lblStatus.Location = new System.Drawing.Point(0, 550);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new System.Drawing.Size(888, 28);
            lblStatus.TabIndex = 3;
            lblStatus.Text = "共 0 条，当前显示 0 条";
            lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlEdit
            // 
            pnlEdit.BackColor = System.Drawing.Color.FromArgb(249, 250, 251);
            pnlEdit.Controls.Add(btnClear);
            pnlEdit.Controls.Add(btnDelete);
            pnlEdit.Controls.Add(btnSave);
            pnlEdit.Controls.Add(txtPhone);
            pnlEdit.Controls.Add(lblPhone);
            pnlEdit.Controls.Add(txtEmail);
            pnlEdit.Controls.Add(lblEmail);
            pnlEdit.Controls.Add(txtPassWord);
            pnlEdit.Controls.Add(lblPassWord);
            pnlEdit.Controls.Add(txtUserName);
            pnlEdit.Controls.Add(lblUserName);
            pnlEdit.Controls.Add(txtNickName);
            pnlEdit.Controls.Add(lblNickName);
            pnlEdit.Dock = System.Windows.Forms.DockStyle.Top;
            pnlEdit.Location = new System.Drawing.Point(0, 56);
            pnlEdit.Name = "pnlEdit";
            pnlEdit.Size = new System.Drawing.Size(888, 150);
            pnlEdit.TabIndex = 1;
            // 
            // btnClear
            // 
            btnClear.Font = new System.Drawing.Font("Microsoft YaHei UI", 10F, System.Drawing.FontStyle.Bold);
            btnClear.Location = new System.Drawing.Point(510, 98);
            btnClear.Name = "btnClear";
            btnClear.Radius = 6;
            btnClear.Size = new System.Drawing.Size(96, 36);
            btnClear.TabIndex = 12;
            btnClear.Text = "清空";
            btnClear.Click += btnClear_Click;
            // 
            // btnDelete
            // 
            btnDelete.Font = new System.Drawing.Font("Microsoft YaHei UI", 10F, System.Drawing.FontStyle.Bold);
            btnDelete.Location = new System.Drawing.Point(400, 98);
            btnDelete.Name = "btnDelete";
            btnDelete.Radius = 6;
            btnDelete.Size = new System.Drawing.Size(96, 36);
            btnDelete.TabIndex = 11;
            btnDelete.Text = "删除";
            btnDelete.Type = AntdUI.TTypeMini.Error;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnSave
            // 
            btnSave.Font = new System.Drawing.Font("Microsoft YaHei UI", 10F, System.Drawing.FontStyle.Bold);
            btnSave.Location = new System.Drawing.Point(290, 98);
            btnSave.Name = "btnSave";
            btnSave.Radius = 6;
            btnSave.Size = new System.Drawing.Size(96, 36);
            btnSave.TabIndex = 10;
            btnSave.Text = "新增";
            btnSave.Type = AntdUI.TTypeMini.Primary;
            btnSave.Click += btnSave_Click;
            // 
            // txtPhone
            // 
            txtPhone.Location = new System.Drawing.Point(58, 98);
            txtPhone.Name = "txtPhone";
            txtPhone.PlaceholderText = "手机号";
            txtPhone.Radius = 6;
            txtPhone.Size = new System.Drawing.Size(210, 36);
            txtPhone.TabIndex = 9;
            // 
            // lblPhone
            // 
            lblPhone.Location = new System.Drawing.Point(0, 102);
            lblPhone.Name = "lblPhone";
            lblPhone.Size = new System.Drawing.Size(54, 28);
            lblPhone.TabIndex = 8;
            lblPhone.Text = "手机号";
            lblPhone.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtEmail
            // 
            txtEmail.Location = new System.Drawing.Point(348, 54);
            txtEmail.Name = "txtEmail";
            txtEmail.PlaceholderText = "邮箱";
            txtEmail.Radius = 6;
            txtEmail.Size = new System.Drawing.Size(260, 36);
            txtEmail.TabIndex = 7;
            // 
            // lblEmail
            // 
            lblEmail.Location = new System.Drawing.Point(290, 58);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new System.Drawing.Size(54, 28);
            lblEmail.TabIndex = 6;
            lblEmail.Text = "邮箱";
            lblEmail.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtPassWord
            // 
            txtPassWord.Location = new System.Drawing.Point(58, 54);
            txtPassWord.Name = "txtPassWord";
            txtPassWord.PlaceholderText = "密码";
            txtPassWord.Radius = 6;
            txtPassWord.Size = new System.Drawing.Size(210, 36);
            txtPassWord.TabIndex = 5;
            // 
            // lblPassWord
            // 
            lblPassWord.Location = new System.Drawing.Point(0, 58);
            lblPassWord.Name = "lblPassWord";
            lblPassWord.Size = new System.Drawing.Size(54, 28);
            lblPassWord.TabIndex = 4;
            lblPassWord.Text = "密码";
            lblPassWord.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtUserName
            // 
            txtUserName.Location = new System.Drawing.Point(348, 10);
            txtUserName.Name = "txtUserName";
            txtUserName.PlaceholderText = "账号";
            txtUserName.Radius = 6;
            txtUserName.Size = new System.Drawing.Size(210, 36);
            txtUserName.TabIndex = 3;
            // 
            // lblUserName
            // 
            lblUserName.Location = new System.Drawing.Point(290, 14);
            lblUserName.Name = "lblUserName";
            lblUserName.Size = new System.Drawing.Size(54, 28);
            lblUserName.TabIndex = 2;
            lblUserName.Text = "账号";
            lblUserName.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtNickName
            // 
            txtNickName.Location = new System.Drawing.Point(58, 10);
            txtNickName.Name = "txtNickName";
            txtNickName.PlaceholderText = "昵称";
            txtNickName.Radius = 6;
            txtNickName.Size = new System.Drawing.Size(210, 36);
            txtNickName.TabIndex = 1;
            // 
            // lblNickName
            // 
            lblNickName.Location = new System.Drawing.Point(0, 14);
            lblNickName.Name = "lblNickName";
            lblNickName.Size = new System.Drawing.Size(54, 28);
            lblNickName.TabIndex = 0;
            lblNickName.Text = "昵称";
            lblNickName.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlSearch
            // 
            pnlSearch.Controls.Add(btnReload);
            pnlSearch.Controls.Add(btnSearch);
            pnlSearch.Controls.Add(txtKeyword);
            pnlSearch.Dock = System.Windows.Forms.DockStyle.Top;
            pnlSearch.Location = new System.Drawing.Point(0, 0);
            pnlSearch.Name = "pnlSearch";
            pnlSearch.Size = new System.Drawing.Size(888, 56);
            pnlSearch.TabIndex = 0;
            // 
            // btnReload
            // 
            btnReload.Location = new System.Drawing.Point(396, 8);
            btnReload.Name = "btnReload";
            btnReload.Radius = 6;
            btnReload.Size = new System.Drawing.Size(96, 36);
            btnReload.TabIndex = 2;
            btnReload.Text = "刷新";
            btnReload.Click += btnReload_Click;
            // 
            // btnSearch
            // 
            btnSearch.Location = new System.Drawing.Point(286, 8);
            btnSearch.Name = "btnSearch";
            btnSearch.Radius = 6;
            btnSearch.Size = new System.Drawing.Size(96, 36);
            btnSearch.TabIndex = 1;
            btnSearch.Text = "查询";
            btnSearch.Type = AntdUI.TTypeMini.Primary;
            btnSearch.Click += btnSearch_Click;
            // 
            // txtKeyword
            // 
            txtKeyword.Location = new System.Drawing.Point(0, 8);
            txtKeyword.Name = "txtKeyword";
            txtKeyword.PlaceholderText = "输入昵称/账号/邮箱/手机号查询";
            txtKeyword.Radius = 6;
            txtKeyword.Size = new System.Drawing.Size(270, 36);
            txtKeyword.TabIndex = 0;
            txtKeyword.TextChanged += txtKeyword_TextChanged;
            // 
            // pnlPlaceholder
            // 
            pnlPlaceholder.Controls.Add(lblPlaceholderDesc);
            pnlPlaceholder.Controls.Add(lblPlaceholderTitle);
            pnlPlaceholder.Dock = System.Windows.Forms.DockStyle.Fill;
            pnlPlaceholder.Location = new System.Drawing.Point(20, 10);
            pnlPlaceholder.Name = "pnlPlaceholder";
            pnlPlaceholder.Size = new System.Drawing.Size(888, 578);
            pnlPlaceholder.TabIndex = 1;
            pnlPlaceholder.Visible = false;
            // 
            // lblPlaceholderDesc
            // 
            lblPlaceholderDesc.Font = new System.Drawing.Font("Microsoft YaHei UI", 10F);
            lblPlaceholderDesc.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            lblPlaceholderDesc.Location = new System.Drawing.Point(22, 70);
            lblPlaceholderDesc.Name = "lblPlaceholderDesc";
            lblPlaceholderDesc.Size = new System.Drawing.Size(640, 34);
            lblPlaceholderDesc.TabIndex = 1;
            lblPlaceholderDesc.Text = "模块内容后续接入。";
            // 
            // lblPlaceholderTitle
            // 
            lblPlaceholderTitle.Font = new System.Drawing.Font("Microsoft YaHei UI", 20F, System.Drawing.FontStyle.Bold);
            lblPlaceholderTitle.ForeColor = System.Drawing.Color.FromArgb(31, 41, 55);
            lblPlaceholderTitle.Location = new System.Drawing.Point(18, 24);
            lblPlaceholderTitle.Name = "lblPlaceholderTitle";
            lblPlaceholderTitle.Size = new System.Drawing.Size(320, 40);
            lblPlaceholderTitle.TabIndex = 0;
            lblPlaceholderTitle.Text = "模块";
            // 
            // pnlTop
            // 
            pnlTop.Controls.Add(lblHeader);
            pnlTop.Controls.Add(lblBreadcrumb);
            pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            pnlTop.Location = new System.Drawing.Point(0, 0);
            pnlTop.Name = "pnlTop";
            pnlTop.Size = new System.Drawing.Size(928, 72);
            pnlTop.TabIndex = 0;
            // 
            // lblHeader
            // 
            lblHeader.Font = new System.Drawing.Font("Microsoft YaHei UI", 15F, System.Drawing.FontStyle.Bold);
            lblHeader.ForeColor = System.Drawing.Color.FromArgb(31, 41, 55);
            lblHeader.Location = new System.Drawing.Point(20, 30);
            lblHeader.Name = "lblHeader";
            lblHeader.Size = new System.Drawing.Size(280, 30);
            lblHeader.TabIndex = 1;
            lblHeader.Text = "用户管理";
            // 
            // lblBreadcrumb
            // 
            lblBreadcrumb.Font = new System.Drawing.Font("Microsoft YaHei UI", 9.5F);
            lblBreadcrumb.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            lblBreadcrumb.Location = new System.Drawing.Point(22, 10);
            lblBreadcrumb.Name = "lblBreadcrumb";
            lblBreadcrumb.Size = new System.Drawing.Size(420, 22);
            lblBreadcrumb.TabIndex = 0;
            lblBreadcrumb.Text = "首页 / 系统管理 / 用户管理";
            // 
            // FrmMain
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            BackColor = System.Drawing.Color.White;
            ClientSize = new System.Drawing.Size(1124, 680);
            Controls.Add(pnlContent);
            Controls.Add(pnlMenu);
            MinimumSize = new System.Drawing.Size(1000, 620);
            Name = "FrmMain";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "WMS仓库管理系统";
            pnlMenu.ResumeLayout(false);
            pnlAdmin.ResumeLayout(false);
            pnlContent.ResumeLayout(false);
            pnlBody.ResumeLayout(false);
            pnlUserModule.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)userGrid).EndInit();
            pnlEdit.ResumeLayout(false);
            pnlSearch.ResumeLayout(false);
            pnlPlaceholder.ResumeLayout(false);
            pnlTop.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlMenu;
        private System.Windows.Forms.Panel pnlAdmin;
        private System.Windows.Forms.Label lblAdmin;
        private System.Windows.Forms.Label lblSystemGroup;
        private System.Windows.Forms.Button btnMenuHome;
        private System.Windows.Forms.Button btnMenuUser;
        private System.Windows.Forms.Button btnMenuPermission;
        private System.Windows.Forms.Button btnMenuRole;
        private System.Windows.Forms.Button btnMenuChart;
        private System.Windows.Forms.Label lblWarehouseGroup;
        private System.Windows.Forms.Button btnMenuInbound;
        private System.Windows.Forms.Button btnMenuReceive;
        private System.Windows.Forms.Button btnMenuOutbound;
        private System.Windows.Forms.Button btnMenuInventory;
        private System.Windows.Forms.Button btnMenuPrint;
        private System.Windows.Forms.Button btnMenuDify;
        private System.Windows.Forms.Panel pnlContent;
        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Label lblBreadcrumb;
        private System.Windows.Forms.Label lblHeader;
        private System.Windows.Forms.Panel pnlBody;
        private System.Windows.Forms.Panel pnlUserModule;
        private System.Windows.Forms.Panel pnlSearch;
        private AntdUI.Input txtKeyword;
        private AntdUI.Button btnSearch;
        private AntdUI.Button btnReload;
        private System.Windows.Forms.Panel pnlEdit;
        private System.Windows.Forms.Label lblNickName;
        private AntdUI.Input txtNickName;
        private System.Windows.Forms.Label lblUserName;
        private AntdUI.Input txtUserName;
        private System.Windows.Forms.Label lblPassWord;
        private AntdUI.Input txtPassWord;
        private System.Windows.Forms.Label lblEmail;
        private AntdUI.Input txtEmail;
        private System.Windows.Forms.Label lblPhone;
        private AntdUI.Input txtPhone;
        private AntdUI.Button btnSave;
        private AntdUI.Button btnDelete;
        private AntdUI.Button btnClear;
        private System.Windows.Forms.DataGridView userGrid;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Panel pnlPlaceholder;
        private System.Windows.Forms.Label lblPlaceholderTitle;
        private System.Windows.Forms.Label lblPlaceholderDesc;
        private System.Windows.Forms.DataGridViewTextBoxColumn colId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNickName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colUserName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPassWord;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEmail;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPhone;
    }
}
