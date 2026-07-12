using AntdUI;

namespace day07_3_WMS系统_Antd_UI.Ui.Main
{
    partial class FrmPermissionEdit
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
            pnlHeader = new System.Windows.Forms.Panel();
            lblSubTitle = new System.Windows.Forms.Label();
            lblTitle = new System.Windows.Forms.Label();
            lblPermissionName = new AntdUI.Label();
            txtPermissionName = new Input();
            lblPermissionCode = new AntdUI.Label();
            txtPermissionCode = new Input();
            lblPermissionType = new AntdUI.Label();
            cmbPermissionType = new ComboBox();
            lblPermissionDesc = new AntdUI.Label();
            txtPermissionDesc = new Input();
            chkIsEnable = new Checkbox();
            btnSave = new AntdUI.Button();
            btnCancel = new AntdUI.Button();
            pnlHeader.SuspendLayout();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(24, 144, 255);
            pnlHeader.Controls.Add(lblSubTitle);
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(540, 76);
            pnlHeader.TabIndex = 0;
            // 
            // lblSubTitle
            // 
            lblSubTitle.AutoSize = true;
            lblSubTitle.Font = new Font("微软雅黑", 9F);
            lblSubTitle.ForeColor = Color.FromArgb(230, 245, 255);
            lblSubTitle.Location = new Point(28, 43);
            lblSubTitle.Name = "lblSubTitle";
            lblSubTitle.Size = new Size(188, 17);
            lblSubTitle.TabIndex = 1;
            lblSubTitle.Text = "配置菜单权限或按钮权限的基础信息";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("微软雅黑", 14F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(27, 15);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(88, 26);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "权限编辑";
            // 
            // lblPermissionName
            // 
            lblPermissionName.Font = new Font("微软雅黑", 10F);
            lblPermissionName.Location = new Point(32, 103);
            lblPermissionName.Name = "lblPermissionName";
            lblPermissionName.Size = new Size(98, 30);
            lblPermissionName.TabIndex = 1;
            lblPermissionName.Text = "权限名称：";
            lblPermissionName.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txtPermissionName
            // 
            txtPermissionName.Font = new Font("微软雅黑", 10F);
            txtPermissionName.Location = new Point(148, 96);
            txtPermissionName.Name = "txtPermissionName";
            txtPermissionName.PlaceholderText = "请输入权限名称";
            txtPermissionName.Size = new Size(340, 38);
            txtPermissionName.TabIndex = 2;
            // 
            // lblPermissionCode
            // 
            lblPermissionCode.Font = new Font("微软雅黑", 10F);
            lblPermissionCode.Location = new Point(32, 151);
            lblPermissionCode.Name = "lblPermissionCode";
            lblPermissionCode.Size = new Size(98, 30);
            lblPermissionCode.TabIndex = 3;
            lblPermissionCode.Text = "权限编码：";
            lblPermissionCode.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txtPermissionCode
            // 
            txtPermissionCode.Font = new Font("微软雅黑", 10F);
            txtPermissionCode.Location = new Point(148, 144);
            txtPermissionCode.Name = "txtPermissionCode";
            txtPermissionCode.PlaceholderText = "例如 user:manager、role:add";
            txtPermissionCode.Size = new Size(340, 38);
            txtPermissionCode.TabIndex = 4;
            // 
            // lblPermissionType
            // 
            lblPermissionType.Font = new Font("微软雅黑", 10F);
            lblPermissionType.Location = new Point(32, 200);
            lblPermissionType.Name = "lblPermissionType";
            lblPermissionType.Size = new Size(98, 30);
            lblPermissionType.TabIndex = 5;
            lblPermissionType.Text = "权限类型：";
            lblPermissionType.TextAlign = ContentAlignment.MiddleRight;
            // 
            // cmbPermissionType
            // 
            cmbPermissionType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPermissionType.Font = new Font("微软雅黑", 10F);
            cmbPermissionType.FormattingEnabled = true;
            cmbPermissionType.Items.AddRange(new object[] { "Menu", "Button" });
            cmbPermissionType.Location = new Point(148, 199);
            cmbPermissionType.Name = "cmbPermissionType";
            cmbPermissionType.Size = new Size(168, 27);
            cmbPermissionType.TabIndex = 6;
            // 
            // lblPermissionDesc
            // 
            lblPermissionDesc.Font = new Font("微软雅黑", 10F);
            lblPermissionDesc.Location = new Point(32, 253);
            lblPermissionDesc.Name = "lblPermissionDesc";
            lblPermissionDesc.Size = new Size(98, 30);
            lblPermissionDesc.TabIndex = 7;
            lblPermissionDesc.Text = "权限描述：";
            lblPermissionDesc.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txtPermissionDesc
            // 
            txtPermissionDesc.Font = new Font("微软雅黑", 10F);
            txtPermissionDesc.Location = new Point(148, 238);
            txtPermissionDesc.Name = "txtPermissionDesc";
            txtPermissionDesc.PlaceholderText = "请输入权限描述";
            txtPermissionDesc.Size = new Size(340, 82);
            txtPermissionDesc.TabIndex = 8;
            // 
            // chkIsEnable
            // 
            chkIsEnable.Checked = true;
            chkIsEnable.CheckState = CheckState.Checked;
            chkIsEnable.Font = new Font("微软雅黑", 10F);
            chkIsEnable.Location = new Point(148, 336);
            chkIsEnable.Name = "chkIsEnable";
            chkIsEnable.Size = new Size(120, 30);
            chkIsEnable.TabIndex = 9;
            chkIsEnable.Text = "是否启用";
            // 
            // btnSave
            // 
            btnSave.Font = new Font("微软雅黑", 10F, FontStyle.Bold);
            btnSave.Location = new Point(148, 390);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(118, 40);
            btnSave.TabIndex = 10;
            btnSave.Text = "保存权限";
            btnSave.Type = TTypeMini.Primary;
            btnSave.Click += btnSave_Click;
            // 
            // btnCancel
            // 
            btnCancel.Font = new Font("微软雅黑", 10F, FontStyle.Bold);
            btnCancel.Ghost = true;
            btnCancel.Location = new Point(286, 390);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(118, 40);
            btnCancel.TabIndex = 11;
            btnCancel.Text = "取消";
            btnCancel.Click += btnCancel_Click;
            // 
            // FrmPermissionEdit
            // 
            AutoScaleDimensions = new SizeF(120F, 120F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.White;
            ClientSize = new Size(540, 460);
            Controls.Add(btnCancel);
            Controls.Add(btnSave);
            Controls.Add(chkIsEnable);
            Controls.Add(txtPermissionDesc);
            Controls.Add(lblPermissionDesc);
            Controls.Add(cmbPermissionType);
            Controls.Add(lblPermissionType);
            Controls.Add(txtPermissionCode);
            Controls.Add(lblPermissionCode);
            Controls.Add(txtPermissionName);
            Controls.Add(lblPermissionName);
            Controls.Add(pnlHeader);
            Name = "FrmPermissionEdit";
            Text = "权限编辑";
            Load += FrmPermissionEdit_Load;
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        // 顶部标题区域
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubTitle;

        // 权限名称
        private AntdUI.Label lblPermissionName;
        private Input txtPermissionName;

        // 权限编码
        private AntdUI.Label lblPermissionCode;
        private Input txtPermissionCode;

        // 权限类型
        private AntdUI.Label lblPermissionType;
        private ComboBox cmbPermissionType;

        // 权限描述
        private AntdUI.Label lblPermissionDesc;
        private Input txtPermissionDesc;

        // 是否启用
        private Checkbox chkIsEnable;

        // 操作按钮
        private AntdUI.Button btnSave;
        private AntdUI.Button btnCancel;
    }
}
