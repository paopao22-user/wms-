using AntdUI;

namespace day07_3_WMS系统_Antd_UI.Ui.Main
{
    partial class FrmUserRoleEdit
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
            lblUserTitle = new AntdUI.Label();
            lblUserName = new AntdUI.Label();
            lblRoleTitle = new AntdUI.Label();
            chkRoleList = new CheckedListBox();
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
            lblSubTitle.Size = new Size(164, 17);
            lblSubTitle.TabIndex = 1;
            lblSubTitle.Text = "为当前用户勾选可用角色";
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
            lblTitle.Text = "分配角色";
            // 
            // lblUserTitle
            // 
            lblUserTitle.Font = new Font("微软雅黑", 10F);
            lblUserTitle.Location = new Point(28, 98);
            lblUserTitle.Name = "lblUserTitle";
            lblUserTitle.Size = new Size(88, 30);
            lblUserTitle.TabIndex = 1;
            lblUserTitle.Text = "当前用户：";
            lblUserTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblUserName
            // 
            lblUserName.Font = new Font("微软雅黑", 10F, FontStyle.Bold);
            lblUserName.ForeColor = Color.FromArgb(24, 144, 255);
            lblUserName.Location = new Point(112, 98);
            lblUserName.Name = "lblUserName";
            lblUserName.Size = new Size(390, 30);
            lblUserName.TabIndex = 2;
            lblUserName.Text = "未选择用户";
            lblUserName.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblRoleTitle
            // 
            lblRoleTitle.Font = new Font("微软雅黑", 10F);
            lblRoleTitle.Location = new Point(28, 142);
            lblRoleTitle.Name = "lblRoleTitle";
            lblRoleTitle.Size = new Size(88, 30);
            lblRoleTitle.TabIndex = 3;
            lblRoleTitle.Text = "角色列表：";
            lblRoleTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // chkRoleList
            // 
            chkRoleList.BorderStyle = BorderStyle.FixedSingle;
            chkRoleList.CheckOnClick = true;
            chkRoleList.Font = new Font("微软雅黑", 10F);
            chkRoleList.FormattingEnabled = true;
            chkRoleList.HorizontalScrollbar = true;
            chkRoleList.Location = new Point(32, 176);
            chkRoleList.Name = "chkRoleList";
            chkRoleList.Size = new Size(496, 218);
            chkRoleList.TabIndex = 4;
            // 
            // lblEmptyTip
            // 
            lblEmptyTip.Font = new Font("微软雅黑", 10F);
            lblEmptyTip.ForeColor = Color.FromArgb(140, 140, 140);
            lblEmptyTip.Location = new Point(46, 260);
            lblEmptyTip.Name = "lblEmptyTip";
            lblEmptyTip.Size = new Size(460, 30);
            lblEmptyTip.TabIndex = 5;
            lblEmptyTip.Text = "暂无可分配角色";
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
            btnSave.Text = "保存角色";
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
            // FrmUserRoleEdit
            // 
            AutoScaleDimensions = new SizeF(120F, 120F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.White;
            ClientSize = new Size(560, 496);
            Controls.Add(btnCancel);
            Controls.Add(btnSave);
            Controls.Add(lblEmptyTip);
            Controls.Add(chkRoleList);
            Controls.Add(lblRoleTitle);
            Controls.Add(lblUserName);
            Controls.Add(lblUserTitle);
            Controls.Add(pnlHeader);
            Name = "FrmUserRoleEdit";
            Text = "分配角色";
            Load += FrmUserRoleEdit_Load;
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        // 顶部标题区域
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubTitle;

        // 当前用户显示区域
        private AntdUI.Label lblUserTitle;
        private AntdUI.Label lblUserName;

        // 角色勾选区域
        private AntdUI.Label lblRoleTitle;
        private CheckedListBox chkRoleList;
        private AntdUI.Label lblEmptyTip;

        // 操作按钮
        private AntdUI.Button btnSave;
        private AntdUI.Button btnCancel;
    }
}
