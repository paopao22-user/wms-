using AntdUI;

namespace day07_3_WMS系统_Antd_UI.Ui.Main
{
    partial class FrmRolePermissionEdit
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
            lblRoleTitle = new AntdUI.Label();
            lblRoleName = new AntdUI.Label();
            lblPermissionTitle = new AntdUI.Label();
            chkPermissionList = new CheckedListBox();
            lblEmptyTip = new AntdUI.Label();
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
            pnlHeader.Size = new Size(560, 78);
            pnlHeader.TabIndex = 0;
            // 
            // lblSubTitle
            // 
            lblSubTitle.AutoSize = true;
            lblSubTitle.Font = new Font("微软雅黑", 9F);
            lblSubTitle.ForeColor = Color.FromArgb(230, 245, 255);
            lblSubTitle.Location = new Point(28, 45);
            lblSubTitle.Name = "lblSubTitle";
            lblSubTitle.Size = new Size(140, 17);
            lblSubTitle.TabIndex = 1;
            lblSubTitle.Text = "为当前角色勾选可用权限";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("微软雅黑", 14F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(27, 16);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(88, 26);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "分配权限";
            // 
            // lblRoleTitle
            // 
            lblRoleTitle.Font = new Font("微软雅黑", 10F);
            lblRoleTitle.Location = new Point(28, 98);
            lblRoleTitle.Name = "lblRoleTitle";
            lblRoleTitle.Size = new Size(88, 30);
            lblRoleTitle.TabIndex = 1;
            lblRoleTitle.Text = "当前角色：";
            lblRoleTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblRoleName
            // 
            lblRoleName.Font = new Font("微软雅黑", 10F, FontStyle.Bold);
            lblRoleName.ForeColor = Color.FromArgb(24, 144, 255);
            lblRoleName.Location = new Point(112, 98);
            lblRoleName.Name = "lblRoleName";
            lblRoleName.Size = new Size(390, 30);
            lblRoleName.TabIndex = 2;
            lblRoleName.Text = "未选择角色";
            lblRoleName.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblPermissionTitle
            // 
            lblPermissionTitle.Font = new Font("微软雅黑", 10F);
            lblPermissionTitle.Location = new Point(28, 142);
            lblPermissionTitle.Name = "lblPermissionTitle";
            lblPermissionTitle.Size = new Size(88, 30);
            lblPermissionTitle.TabIndex = 3;
            lblPermissionTitle.Text = "权限列表：";
            lblPermissionTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // chkPermissionList
            // 
            chkPermissionList.BorderStyle = BorderStyle.FixedSingle;
            chkPermissionList.CheckOnClick = true;
            chkPermissionList.Font = new Font("微软雅黑", 10F);
            chkPermissionList.FormattingEnabled = true;
            chkPermissionList.HorizontalScrollbar = true;
            chkPermissionList.Location = new Point(32, 176);
            chkPermissionList.Name = "chkPermissionList";
            chkPermissionList.Size = new Size(496, 218);
            chkPermissionList.TabIndex = 4;
            // 
            // lblEmptyTip
            // 
            lblEmptyTip.Font = new Font("微软雅黑", 10F);
            lblEmptyTip.ForeColor = Color.FromArgb(140, 140, 140);
            lblEmptyTip.Location = new Point(46, 260);
            lblEmptyTip.Name = "lblEmptyTip";
            lblEmptyTip.Size = new Size(460, 30);
            lblEmptyTip.TabIndex = 5;
            lblEmptyTip.Text = "暂无可分配权限";
            lblEmptyTip.TextAlign = ContentAlignment.MiddleCenter;
            lblEmptyTip.Visible = false;
            // 
            // btnSave
            // 
            btnSave.Font = new Font("微软雅黑", 10F, FontStyle.Bold);
            btnSave.Location = new Point(160, 424);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(118, 40);
            btnSave.TabIndex = 6;
            btnSave.Text = "保存权限";
            btnSave.Type = TTypeMini.Primary;
            btnSave.Click += btnSave_Click;
            // 
            // btnCancel
            // 
            btnCancel.Font = new Font("微软雅黑", 10F, FontStyle.Bold);
            btnCancel.Ghost = true;
            btnCancel.Location = new Point(302, 424);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(118, 40);
            btnCancel.TabIndex = 7;
            btnCancel.Text = "取消";
            btnCancel.Click += btnCancel_Click;
            // 
            // FrmRolePermissionEdit
            // 
            AutoScaleDimensions = new SizeF(120F, 120F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.White;
            ClientSize = new Size(560, 496);
            Controls.Add(btnCancel);
            Controls.Add(btnSave);
            Controls.Add(lblEmptyTip);
            Controls.Add(chkPermissionList);
            Controls.Add(lblPermissionTitle);
            Controls.Add(lblRoleName);
            Controls.Add(lblRoleTitle);
            Controls.Add(pnlHeader);
            Name = "FrmRolePermissionEdit";
            Text = "分配权限";
            Load += FrmRolePermissionEdit_Load;
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        // 顶部标题区域
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubTitle;

        // 当前角色显示区域
        private AntdUI.Label lblRoleTitle;
        private AntdUI.Label lblRoleName;

        // 权限勾选区域
        private AntdUI.Label lblPermissionTitle;
        private CheckedListBox chkPermissionList;
        private AntdUI.Label lblEmptyTip;

        // 操作按钮
        private AntdUI.Button btnSave;
        private AntdUI.Button btnCancel;
    }
}
