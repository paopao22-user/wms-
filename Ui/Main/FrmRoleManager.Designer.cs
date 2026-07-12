using AntdUI;

namespace day07_3_WMS系统_Antd_UI.NewFrm
{
    partial class FrmRoleManager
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

        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            pnlMain = new AntdUI.Panel();
            grdUsers = new DataGridView();
            pnlPager = new System.Windows.Forms.Panel();
            lblPageInfo = new AntdUI.Label();
            btnPrev = new AntdUI.Button();
            btnNext = new AntdUI.Button();
            pnlToolbar = new FlowLayoutPanel();
            btnAdd = new AntdUI.Button();
            btnEdit = new AntdUI.Button();
            btnDelete = new AntdUI.Button();
            btnExport = new AntdUI.Button();
            btnImport = new AntdUI.Button();
            btnRefresh = new AntdUI.Button();
            pnlSearch = new FlowLayoutPanel();
            labSearchName = new AntdUI.Label();
            txtSearchName = new Input();
            labSearchPhone = new AntdUI.Label();
            txtSearchCode = new Input();
            labStatus = new AntdUI.Label();
            cmbStatus = new ComboBox();
            btnSearch = new AntdUI.Button();
            btnReset = new AntdUI.Button();
            btnAssignPermission = new System.Windows.Forms.Button();
            pnlMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)grdUsers).BeginInit();
            pnlPager.SuspendLayout();
            pnlToolbar.SuspendLayout();
            pnlSearch.SuspendLayout();
            SuspendLayout();
            // 
            // pnlMain
            // 
            pnlMain.Back = Color.White;
            pnlMain.Controls.Add(grdUsers);
            pnlMain.Controls.Add(pnlPager);
            pnlMain.Controls.Add(pnlToolbar);
            pnlMain.Controls.Add(pnlSearch);
            pnlMain.Dock = DockStyle.Fill;
            pnlMain.Location = new Point(0, 0);
            pnlMain.Margin = new Padding(2);
            pnlMain.Name = "pnlMain";
            pnlMain.Padding = new Padding(12, 10, 12, 10);
            pnlMain.Size = new Size(755, 513);
            pnlMain.TabIndex = 0;
            // 
            // grdUsers
            // 
            grdUsers.AllowUserToAddRows = false;
            grdUsers.AllowUserToDeleteRows = false;
            grdUsers.AllowUserToResizeRows = false;
            grdUsers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grdUsers.BackgroundColor = Color.White;
            grdUsers.BorderStyle = BorderStyle.None;
            grdUsers.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            grdUsers.ColumnHeadersHeight = 44;
            grdUsers.Dock = DockStyle.Fill;
            grdUsers.EnableHeadersVisualStyles = false;
            grdUsers.Location = new Point(12, 137);
            grdUsers.Margin = new Padding(2);
            grdUsers.Name = "grdUsers";
            grdUsers.RowHeadersVisible = false;
            grdUsers.RowHeadersWidth = 102;
            grdUsers.RowTemplate.Height = 40;
            grdUsers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grdUsers.Size = new Size(731, 335);
            grdUsers.TabIndex = 0;
            // 
            // pnlPager
            // 
            pnlPager.BackColor = Color.White;
            pnlPager.Controls.Add(lblPageInfo);
            pnlPager.Controls.Add(btnPrev);
            pnlPager.Controls.Add(btnNext);
            pnlPager.Dock = DockStyle.Bottom;
            pnlPager.Location = new Point(12, 472);
            pnlPager.Margin = new Padding(2);
            pnlPager.Name = "pnlPager";
            pnlPager.Size = new Size(731, 31);
            pnlPager.TabIndex = 1;
            // 
            // lblPageInfo
            // 
            lblPageInfo.AutoSizeMode = TAutoSize.Auto;
            lblPageInfo.Font = new Font("微软雅黑", 10F);
            lblPageInfo.ForeColor = Color.FromArgb(140, 140, 140);
            lblPageInfo.Location = new Point(8, 8);
            lblPageInfo.Margin = new Padding(2);
            lblPageInfo.Name = "lblPageInfo";
            lblPageInfo.Size = new Size(140, 22);
            lblPageInfo.TabIndex = 0;
            lblPageInfo.Text = "共 0 条，第 1/1 页";
            // 
            // btnPrev
            // 
            btnPrev.Font = new Font("微软雅黑", 9F);
            btnPrev.Ghost = true;
            btnPrev.Location = new Point(188, 4);
            btnPrev.Margin = new Padding(2);
            btnPrev.Name = "btnPrev";
            btnPrev.Size = new Size(56, 22);
            btnPrev.TabIndex = 1;
            btnPrev.Text = "上一页";
            // 
            // btnNext
            // 
            btnNext.Font = new Font("微软雅黑", 9F);
            btnNext.Ghost = true;
            btnNext.Location = new Point(250, 4);
            btnNext.Margin = new Padding(2);
            btnNext.Name = "btnNext";
            btnNext.Size = new Size(56, 22);
            btnNext.TabIndex = 2;
            btnNext.Text = "下一页";
            // 
            // pnlToolbar
            // 
            pnlToolbar.AutoSize = true;
            pnlToolbar.BackColor = Color.White;
            pnlToolbar.Controls.Add(btnAdd);
            pnlToolbar.Controls.Add(btnEdit);
            pnlToolbar.Controls.Add(btnAssignPermission);
            pnlToolbar.Controls.Add(btnDelete);
            pnlToolbar.Controls.Add(btnExport);
            pnlToolbar.Controls.Add(btnImport);
            pnlToolbar.Controls.Add(btnRefresh);
            pnlToolbar.Dock = DockStyle.Top;
            pnlToolbar.Location = new Point(12, 94);
            pnlToolbar.Margin = new Padding(2);
            pnlToolbar.Name = "pnlToolbar";
            pnlToolbar.Padding = new Padding(0, 0, 0, 8);
            pnlToolbar.Size = new Size(731, 43);
            pnlToolbar.TabIndex = 2;
            // 
            // btnAdd
            // 
            btnAdd.Font = new Font("微软雅黑", 10F, FontStyle.Bold);
            btnAdd.Location = new Point(0, 0);
            btnAdd.Margin = new Padding(0, 0, 5, 0);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(83, 27);
            btnAdd.TabIndex = 0;
            btnAdd.Text = "新增角色";
            btnAdd.Type = TTypeMini.Primary;
            // 
            // btnEdit
            // 
            btnEdit.Font = new Font("微软雅黑", 10F);
            btnEdit.Location = new Point(88, 0);
            btnEdit.Margin = new Padding(0, 0, 5, 0);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(75, 25);
            btnEdit.TabIndex = 1;
            btnEdit.Text = "编辑角色";
            // 
            // btnDelete
            // 
            btnDelete.Font = new Font("微软雅黑", 10F);
            btnDelete.Ghost = true;
            btnDelete.Location = new Point(268, 0);
            btnDelete.Margin = new Padding(0, 0, 5, 0);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(75, 25);
            btnDelete.TabIndex = 2;
            btnDelete.Text = "删除角色";
            btnDelete.Type = TTypeMini.Error;
            // 
            // btnExport
            // 
            btnExport.Font = new Font("微软雅黑", 10F);
            btnExport.Ghost = true;
            btnExport.Location = new Point(348, 0);
            btnExport.Margin = new Padding(0, 0, 5, 0);
            btnExport.Name = "btnExport";
            btnExport.Size = new Size(75, 25);
            btnExport.TabIndex = 3;
            btnExport.Text = "导出Excel";
            // 
            // btnImport
            // 
            btnImport.Font = new Font("微软雅黑", 10F);
            btnImport.Ghost = true;
            btnImport.Location = new Point(428, 0);
            btnImport.Margin = new Padding(0, 0, 5, 0);
            btnImport.Name = "btnImport";
            btnImport.Size = new Size(75, 25);
            btnImport.TabIndex = 4;
            btnImport.Text = "导入Excel";
            // 
            // btnRefresh
            // 
            btnRefresh.Font = new Font("微软雅黑", 10F);
            btnRefresh.Ghost = true;
            btnRefresh.Location = new Point(510, 2);
            btnRefresh.Margin = new Padding(2);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(68, 25);
            btnRefresh.TabIndex = 5;
            btnRefresh.Text = "刷新";
            // 
            // pnlSearch
            // 
            pnlSearch.AutoSize = true;
            pnlSearch.BackColor = Color.White;
            pnlSearch.Controls.Add(labSearchName);
            pnlSearch.Controls.Add(txtSearchName);
            pnlSearch.Controls.Add(labSearchPhone);
            pnlSearch.Controls.Add(txtSearchCode);
            pnlSearch.Controls.Add(labStatus);
            pnlSearch.Controls.Add(cmbStatus);
            pnlSearch.Controls.Add(btnSearch);
            pnlSearch.Controls.Add(btnReset);
            pnlSearch.Dock = DockStyle.Top;
            pnlSearch.Location = new Point(12, 10);
            pnlSearch.Margin = new Padding(2);
            pnlSearch.Name = "pnlSearch";
            pnlSearch.Padding = new Padding(0, 0, 0, 8);
            pnlSearch.Size = new Size(731, 84);
            pnlSearch.TabIndex = 3;
            // 
            // labSearchName
            // 
            labSearchName.Font = new Font("微软雅黑", 10F);
            labSearchName.Location = new Point(2, 2);
            labSearchName.Margin = new Padding(2);
            labSearchName.Name = "labSearchName";
            labSearchName.Size = new Size(61, 25);
            labSearchName.TabIndex = 0;
            labSearchName.Text = "角色名称:";
            labSearchName.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txtSearchName
            // 
            txtSearchName.Font = new Font("微软雅黑", 10F);
            txtSearchName.Location = new Point(67, 0);
            txtSearchName.Margin = new Padding(2, 0, 10, 0);
            txtSearchName.Name = "txtSearchName";
            txtSearchName.PlaceholderText = "请输入角色名称";
            txtSearchName.Size = new Size(145, 34);
            txtSearchName.TabIndex = 1;
            // 
            // labSearchPhone
            // 
            labSearchPhone.Font = new Font("微软雅黑", 10F);
            labSearchPhone.Location = new Point(224, 2);
            labSearchPhone.Margin = new Padding(2);
            labSearchPhone.Name = "labSearchPhone";
            labSearchPhone.Size = new Size(80, 25);
            labSearchPhone.TabIndex = 2;
            labSearchPhone.Text = "角色编码:";
            labSearchPhone.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txtSearchCode
            // 
            txtSearchCode.Font = new Font("微软雅黑", 10F);
            txtSearchCode.Location = new Point(308, 0);
            txtSearchCode.Margin = new Padding(2, 0, 10, 0);
            txtSearchCode.Name = "txtSearchCode";
            txtSearchCode.PlaceholderText = "请输入角色编码";
            txtSearchCode.Size = new Size(148, 34);
            txtSearchCode.TabIndex = 3;
            // 
            // labStatus
            // 
            labStatus.Font = new Font("微软雅黑", 10F);
            labStatus.Location = new Point(468, 2);
            labStatus.Margin = new Padding(2);
            labStatus.Name = "labStatus";
            labStatus.Size = new Size(76, 32);
            labStatus.TabIndex = 4;
            labStatus.Text = "状态：";
            labStatus.TextAlign = ContentAlignment.MiddleRight;
            // 
            // cmbStatus
            // 
            cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatus.Font = new Font("微软雅黑", 10F);
            cmbStatus.Items.AddRange(new object[] { "启用", "禁用" });
            cmbStatus.Location = new Point(548, 0);
            cmbStatus.Margin = new Padding(2, 0, 10, 0);
            cmbStatus.Name = "cmbStatus";
            cmbStatus.Size = new Size(80, 31);
            cmbStatus.TabIndex = 5;
            cmbStatus.SelectedIndexChanged += cmbStatus_SelectedIndexChanged;
            // 
            // btnSearch
            // 
            btnSearch.Font = new Font("微软雅黑", 10F, FontStyle.Bold);
            btnSearch.Location = new Point(2, 36);
            btnSearch.Margin = new Padding(2, 0, 2, 0);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(103, 34);
            btnSearch.TabIndex = 6;
            btnSearch.Text = "查询";
            btnSearch.Type = TTypeMini.Primary;
            // 
            // btnReset
            // 
            btnReset.Font = new Font("微软雅黑", 10F);
            btnReset.Ghost = true;
            btnReset.Location = new Point(109, 38);
            btnReset.Margin = new Padding(2);
            btnReset.Name = "btnReset";
            btnReset.Size = new Size(80, 36);
            btnReset.TabIndex = 7;
            btnReset.Text = "重置";
            // 
            // btnAssignPermission
            // 
            btnAssignPermission.Location = new Point(171, 3);
            btnAssignPermission.Name = "btnAssignPermission";
            btnAssignPermission.Size = new Size(94, 29);
            btnAssignPermission.TabIndex = 6;
            btnAssignPermission.Text = "分配权限";
            btnAssignPermission.UseVisualStyleBackColor = true;
            // 
            // FrmRoleManager
            // 
            AutoScaleDimensions = new SizeF(120F, 120F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.White;
            ClientSize = new Size(755, 513);
            Controls.Add(pnlMain);
            Margin = new Padding(2);
            Name = "FrmRoleManager";
            Text = "角色管理";
            pnlMain.ResumeLayout(false);
            pnlMain.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)grdUsers).EndInit();
            pnlPager.ResumeLayout(false);
            pnlPager.PerformLayout();
            pnlToolbar.ResumeLayout(false);
            pnlSearch.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private AntdUI.Panel pnlMain;
        private FlowLayoutPanel pnlSearch;
        private AntdUI.Label labSearchName;
        private AntdUI.Input txtSearchName;
        private AntdUI.Label labSearchPhone;
        private AntdUI.Input txtSearchCode;
        private AntdUI.Label labStatus;
        private ComboBox cmbStatus;
        private AntdUI.Button btnSearch;
        private AntdUI.Button btnReset;
        private FlowLayoutPanel pnlToolbar;
        private AntdUI.Button btnAdd;
        private AntdUI.Button btnEdit;
        private AntdUI.Button btnDelete;
        private AntdUI.Button btnExport;
        private AntdUI.Button btnImport;
        private AntdUI.Button btnRefresh;
        private DataGridView grdUsers;
        private System.Windows.Forms.Panel pnlPager;
        private AntdUI.Label lblPageInfo;
        private AntdUI.Button btnPrev;
        private AntdUI.Button btnNext;
        private System.Windows.Forms.Button btnAssignPermission;
    }
}