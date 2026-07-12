using AntdUI;

namespace day07_3_WMS系统_Antd_UI.Ui.Main
{
    partial class FrmRoleEdit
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
            lblRoleName = new AntdUI.Label();
            txtRoleName = new Input();
            lblRoleCode = new AntdUI.Label();
            txtRoleCode = new Input();
            lblRoleDesc = new AntdUI.Label();
            txtRoleDesc = new Input();
            chkIsEnable = new Checkbox();
            btnSave = new AntdUI.Button();
            btnCancel = new AntdUI.Button();
            SuspendLayout();
            // 
            // lblRoleName
            // 
            lblRoleName.Font = new Font("微软雅黑", 10F);
            lblRoleName.Location = new Point(24, 24);
            lblRoleName.Name = "lblRoleName";
            lblRoleName.Size = new Size(88, 28);
            lblRoleName.TabIndex = 0;
            lblRoleName.Text = "角色名称：";
            lblRoleName.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txtRoleName
            // 
            txtRoleName.Font = new Font("微软雅黑", 10F);
            txtRoleName.Location = new Point(132, 16);
            txtRoleName.Name = "txtRoleName";
            txtRoleName.PlaceholderText = "请输入角色名称";
            txtRoleName.Size = new Size(320, 36);
            txtRoleName.TabIndex = 1;
            // 
            // lblRoleCode
            // 
            lblRoleCode.Font = new Font("微软雅黑", 10F);
            lblRoleCode.Location = new Point(24, 74);
            lblRoleCode.Name = "lblRoleCode";
            lblRoleCode.Size = new Size(88, 28);
            lblRoleCode.TabIndex = 2;
            lblRoleCode.Text = "角色编码：";
            lblRoleCode.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txtRoleCode
            // 
            txtRoleCode.Font = new Font("微软雅黑", 10F);
            txtRoleCode.Location = new Point(132, 66);
            txtRoleCode.Name = "txtRoleCode";
            txtRoleCode.PlaceholderText = "请输入角色编码（如 admin）";
            txtRoleCode.Size = new Size(320, 36);
            txtRoleCode.TabIndex = 3;
            // 
            // lblRoleDesc
            // 
            lblRoleDesc.Font = new Font("微软雅黑", 10F);
            lblRoleDesc.Location = new Point(24, 139);
            lblRoleDesc.Name = "lblRoleDesc";
            lblRoleDesc.Size = new Size(88, 28);
            lblRoleDesc.TabIndex = 4;
            lblRoleDesc.Text = "角色描述：";
            lblRoleDesc.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txtRoleDesc
            // 
            txtRoleDesc.Font = new Font("微软雅黑", 10F);
            txtRoleDesc.Location = new Point(132, 120);
            txtRoleDesc.Name = "txtRoleDesc";
            txtRoleDesc.PlaceholderText = "请输入角色描述";
            txtRoleDesc.Size = new Size(320, 80);
            txtRoleDesc.TabIndex = 5;
            // 
            // chkIsEnable
            // 
            chkIsEnable.Checked = true;
            chkIsEnable.CheckState = CheckState.Checked;
            chkIsEnable.Font = new Font("微软雅黑", 10F);
            chkIsEnable.Location = new Point(110, 220);
            chkIsEnable.Name = "chkIsEnable";
            chkIsEnable.Size = new Size(120, 30);
            chkIsEnable.TabIndex = 6;
            chkIsEnable.Text = "是否启用";
            // 
            // btnSave
            // 
            btnSave.Font = new Font("微软雅黑", 10F, FontStyle.Bold);
            btnSave.Location = new Point(110, 280);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(110, 40);
            btnSave.TabIndex = 7;
            btnSave.Text = "保存角色";
            btnSave.Type = TTypeMini.Primary;
            btnSave.Click += btnSave_Click;
            // 
            // btnCancel
            // 
            btnCancel.Font = new Font("微软雅黑", 10F, FontStyle.Bold);
            btnCancel.Ghost = true;
            btnCancel.Location = new Point(240, 280);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(110, 40);
            btnCancel.TabIndex = 8;
            btnCancel.Text = "取消";
            btnCancel.Click += btnCancel_Click;
            // 
            // FrmRoleEdit
            // 
            AutoScaleDimensions = new SizeF(120F, 120F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.White;
            ClientSize = new Size(488, 350);
            Controls.Add(lblRoleName);
            Controls.Add(txtRoleName);
            Controls.Add(lblRoleCode);
            Controls.Add(txtRoleCode);
            Controls.Add(lblRoleDesc);
            Controls.Add(txtRoleDesc);
            Controls.Add(chkIsEnable);
            Controls.Add(btnSave);
            Controls.Add(btnCancel);
            Name = "FrmRoleEdit";
            Text = "角色编辑";
            Load += FrmRoleEdit_Load;
            ResumeLayout(false);
        }

        #endregion

        // 角色名称标签和输入框
        private AntdUI.Label lblRoleName;
        private Input txtRoleName;

        // 角色编码标签和输入框
        private AntdUI.Label lblRoleCode;
        private Input txtRoleCode;

        // 角色描述标签和输入框
        private AntdUI.Label lblRoleDesc;
        private Input txtRoleDesc;

        // 是否启用复选框
        private AntdUI.Checkbox chkIsEnable;

        // 保存按钮
        private AntdUI.Button btnSave;

        // 取消按钮
        private AntdUI.Button btnCancel;
    }
}
