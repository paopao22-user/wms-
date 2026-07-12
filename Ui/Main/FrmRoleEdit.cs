using AntdUI;
using day07_3_WMS系统_Antd_UI.Model;
using day07_3_WMS系统_Antd_UI.Service;
using day07_3_WMS系统_Antd_UI.ServiceImpl;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace day07_3_WMS系统_Antd_UI.Ui.Main
{
    /// <summary>
    /// 角色编辑弹窗
    /// 传 null → 新增模式（表单为空，点保存调用 AddRole）
    /// 传 roleId → 编辑模式（回显数据，点保存调用 UpdateRole）
    /// </summary>
    public partial class FrmRoleEdit : Form
    {
        // 角色服务，用来增删改查
        private IRoleService roleService { get; set; }

        // 当前编辑的角色 ID，null 表示新增模式
        private string? roleId = null;

        // 编辑模式下，保存原始角色数据（用于回显和更新）
        private Role editRole;

        /// <summary>
        /// 无参构造（新增模式）
        /// </summary>
        public FrmRoleEdit()
        {
            InitializeComponent();
            roleService = new RoleServiceImpl();
        }

        /// <summary>
        /// 有参构造（编辑模式）
        /// </summary>
        /// <param name="id">要编辑的角色 ID</param>
        public FrmRoleEdit(string id)
        {
            InitializeComponent();
            roleService = new RoleServiceImpl();
            this.roleId = id;
        }

        /// <summary>
        /// 窗体加载时执行
        /// 根据是新增还是编辑，做不同的初始化
        /// </summary>
        private void FrmRoleEdit_Load(object sender, EventArgs e)
        {
            // 判断是编辑模式还是新增模式
            if (!string.IsNullOrEmpty(roleId))
            {
                // ========== 编辑模式 ==========

                // 1. 设置窗体标题
                Text = "编辑角色";

                // 2. 根据 ID 查出这个角色
                editRole = roleService.GetRoleById(roleId);

                // 3. 把数据回显到表单
                if (editRole != null)
                {
                    txtRoleName.Text = editRole.RoleName;
                    txtRoleCode.Text = editRole.RoleCode;
                    txtRoleDesc.Text = editRole.RoleDesc;
                    chkIsEnable.Checked = editRole.IsEnable;
                }
            }
            else
            {
                // ========== 新增模式 ==========

                // 1. 设置窗体标题
                Text = "新增角色";

                // 2. 默认启用
                chkIsEnable.Checked = true;
            }

            // 设置保存按钮的文字
            btnSave.Text = !string.IsNullOrEmpty(roleId) ? "修改角色" : "保存角色";

            // 窗体居中显示
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
        }

        /// <summary>
        /// 取消按钮：关闭弹窗
        /// </summary>
        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        /// <summary>
        /// 保存按钮：新增或修改角色
        /// </summary>
        private void btnSave_Click(object sender, EventArgs e)
        {
            // ========== 第 1 步：基础校验 ==========

            // 角色名称不能为空
            if (string.IsNullOrWhiteSpace(txtRoleName.Text))
            {
                Notification.warn(this, "提示", "角色名称不能为空");
                return;
            }

            // 角色编码不能为空
            if (string.IsNullOrWhiteSpace(txtRoleCode.Text))
            {
                Notification.warn(this, "提示", "角色编码不能为空");
                return;
            }

            // ========== 第 2 步：唯一性校验 ==========

            if (string.IsNullOrEmpty(roleId))
            {
                // 新增模式：检查名称和编码是否已被使用
                if (roleService.CheckRoleNameExist(txtRoleName.Text))
                {
                    Notification.warn(this, "提示", "该角色名称已存在，请更换");
                    return;
                }
                if (roleService.CheckRoleCodeExist(txtRoleCode.Text))
                {
                    Notification.warn(this, "提示", "该角色编码已存在，请更换");
                    return;
                }
            }
            else
            {
                // 编辑模式：排除自己后，检查名称和编码是否已被使用
                if (roleService.CheckRoleNameExist(txtRoleName.Text, roleId))
                {
                    Notification.warn(this, "提示", "该角色名称已存在，请更换");
                    return;
                }
                if (roleService.CheckRoleCodeExist(txtRoleCode.Text, roleId))
                {
                    Notification.warn(this, "提示", "该角色编码已存在，请更换");
                    return;
                }
            }

            // ========== 第 3 步：构建角色对象并保存 ==========

            if (string.IsNullOrEmpty(roleId))
            {
                // ===== 新增模式 =====

                // 构建新的角色对象
                Role newRole = new Role
                {
                    RoleName = txtRoleName.Text.Trim(),
                    RoleCode = txtRoleCode.Text.Trim(),
                    RoleDesc = txtRoleDesc.Text.Trim(),
                    IsEnable = chkIsEnable.Checked
                };

                // 调用服务新增（内部会自动生成 RoleId、CreateTime 等）
                roleService.AddRole(newRole);

                // 提示成功
                Notification.success(this, "成功", "角色新增成功");
            }
            else
            {
                // ===== 编辑模式 =====

                // 把表单里的新值赋给原始角色对象
                editRole.RoleName = txtRoleName.Text.Trim();
                editRole.RoleCode = txtRoleCode.Text.Trim();
                editRole.RoleDesc = txtRoleDesc.Text.Trim();
                editRole.IsEnable = chkIsEnable.Checked;

                // 调用服务更新（内部会自动设置 UpdateTime）
                roleService.UpdateRole(editRole);

                // 提示成功
                Notification.success(this, "成功", "角色修改成功");
            }

            // 关闭弹窗
            this.Close();
        }
    }
}
