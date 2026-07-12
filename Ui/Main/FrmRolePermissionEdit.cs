using AntdUI;
using day07_3_WMS系统_Antd_UI.Model;
using day07_3_WMS系统_Antd_UI.Service;
using day07_3_WMS系统_Antd_UI.ServiceImpl;

namespace day07_3_WMS系统_Antd_UI.Ui.Main
{
    /// <summary>
    /// 角色分配权限弹窗。
    /// 
    /// 这个窗体不负责新增权限，也不负责新增角色；
    /// 它只负责维护 RolePermission 表：
    /// 某个角色拥有哪些权限。
    /// </summary>
    public partial class FrmRolePermissionEdit : Form
    {
        /// <summary>
        /// 当前要分配权限的角色 ID。
        /// 这个 ID 来自 Role 表里的 RoleId。
        /// </summary>
        private readonly string roleId;

        /// <summary>
        /// 角色服务：用来根据 RoleId 查询角色名称，显示在页面上。
        /// </summary>
        private readonly IRoleService roleService;

        /// <summary>
        /// 权限服务：用来读取所有可分配的权限。
        /// </summary>
        private readonly IPermissionService permissionService;

        /// <summary>
        /// 角色权限关系服务：用来读取和保存 RolePermission 表。
        /// </summary>
        private readonly IRolePermissionService rolePermissionService;

        /// <summary>
        /// 构造函数。
        /// </summary>
        /// <param name="roleId">当前要分配权限的角色 ID</param>
        public FrmRolePermissionEdit(string roleId)
        {
            InitializeComponent();

            this.roleId = roleId;
            roleService = new RoleServiceImpl();
            permissionService = new PermissionServiceImpl();
            rolePermissionService = new RolePermissionServiceImpl();
        }

        /// <summary>
        /// 窗体加载时执行：
        /// 1. 初始化窗体样式
        /// 2. 显示当前角色名称
        /// 3. 加载所有权限
        /// 4. 把当前角色已有的权限默认勾选
        /// </summary>
        private void FrmRolePermissionEdit_Load(object sender, EventArgs e)
        {
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;

            LoadRoleInfo();
            LoadPermissionList();
        }

        /// <summary>
        /// 加载当前角色信息。
        /// 
        /// 这里只是为了在页面上显示“当前角色：xxx”，
        /// 真正保存关系时仍然使用 roleId。
        /// </summary>
        private void LoadRoleInfo()
        {
            if (string.IsNullOrWhiteSpace(roleId))
            {
                lblRoleName.Text = "未选择角色";
                return;
            }

            Role role = roleService.GetRoleById(roleId);
            if (role == null)
            {
                lblRoleName.Text = "未找到角色";
                return;
            }

            lblRoleName.Text = $"{role.RoleName}（{role.RoleCode}）";
        }

        /// <summary>
        /// 加载权限勾选列表。
        /// 
        /// 逻辑：
        /// 1. 读取所有启用的权限
        /// 2. 读取当前角色已经拥有的权限 ID
        /// 3. 把权限放进 CheckedListBox
        /// 4. 已拥有的权限默认勾选
        /// </summary>
        private void LoadPermissionList()
        {
            chkPermissionList.Items.Clear();

            // 当前角色已经拥有的权限 ID。
            List<string> selectedPermissionIds = rolePermissionService.GetPermissionIdsByRoleId(roleId);

            // 只展示启用状态的权限，禁用权限不再分配。
            List<Permission> permissions = permissionService.GetAllPermissions()
                .Where(p => p.IsEnable == true)
                .ToList();

            if (permissions.Count == 0)
            {
                lblEmptyTip.Visible = true;
                lblEmptyTip.Text = "暂无可分配权限，请先在权限管理中新增权限";
                return;
            }

            lblEmptyTip.Visible = false;

            foreach (Permission permission in permissions)
            {
                PermissionListItem item = new PermissionListItem(permission);

                // 如果当前角色已经拥有这个权限，就默认勾选。
                bool isChecked = selectedPermissionIds.Contains(permission.PermissionId);

                chkPermissionList.Items.Add(item, isChecked);
            }
        }

        /// <summary>
        /// 保存按钮：
        /// 收集所有勾选的权限 ID，然后交给 RolePermissionService 保存。
        /// </summary>
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(roleId))
            {
                Notification.warn(this, "提示", "未选择角色，无法保存权限");
                return;
            }

            List<string> selectedPermissionIds = new List<string>();

            foreach (object checkedItem in chkPermissionList.CheckedItems)
            {
                if (checkedItem is PermissionListItem item)
                {
                    selectedPermissionIds.Add(item.PermissionId);
                }
            }

            rolePermissionService.SaveRolePermissions(roleId, selectedPermissionIds);

            Notification.success(this, "成功", "角色权限保存成功");
            Close();
        }

        /// <summary>
        /// 取消按钮：关闭窗口，不保存修改。
        /// </summary>
        private void btnCancel_Click(object sender, EventArgs e)
        {
            Close();
        }

        /// <summary>
        /// CheckedListBox 显示用的小包装类。
        /// 
        /// 为什么不直接把字符串放进列表？
        /// 因为保存时我们需要拿到 PermissionId，
        /// 但界面上更适合显示 PermissionName + PermissionCode。
        /// </summary>
        private class PermissionListItem
        {
            /// <summary>
            /// 权限 ID，保存 RolePermission 时真正用它。
            /// </summary>
            public string PermissionId { get; }

            /// <summary>
            /// 显示在列表里的文字。
            /// </summary>
            private string DisplayText { get; }

            public PermissionListItem(Permission permission)
            {
                PermissionId = permission.PermissionId;
                DisplayText = $"{permission.PermissionName}    {permission.PermissionCode}";
            }

            /// <summary>
            /// CheckedListBox 会调用 ToString() 显示文本。
            /// </summary>
            public override string ToString()
            {
                return DisplayText;
            }
        }
    }
}
