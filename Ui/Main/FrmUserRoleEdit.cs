using AntdUI;
using day07_3_WMS系统_Antd_UI.Constants;
using day07_3_WMS系统_Antd_UI.Model;
using day07_3_WMS系统_Antd_UI.Model.ExcelModel;
using day07_3_WMS系统_Antd_UI.Service;
using day07_3_WMS系统_Antd_UI.ServiceImpl;
using day07_3_WMS系统_Antd_UI.Utils.ExcelHelper;

namespace day07_3_WMS系统_Antd_UI.Ui.Main
{
    /// <summary>
    /// 用户分配角色弹窗。
    ///
    /// 这个窗体不负责新增用户，也不负责新增角色；
    /// 它只负责维护 UserRole 表：
    /// 某个用户拥有哪些角色。
    /// </summary>
    public partial class FrmUserRoleEdit : Form
    {
        /// <summary>
        /// 当前要分配角色的用户 ID。
        /// 这个 ID 来自 User sheet 里的 UserId。
        /// </summary>
        private readonly string userId;

        /// <summary>
        /// Excel 数据文件路径。
        /// 这里用来读取当前用户信息，只做显示用。
        /// </summary>
        private readonly string excelPath = ExcelConstant.EXCEL_DB_PATH;

        /// <summary>
        /// 角色服务：用来读取所有可分配的角色。
        /// </summary>
        private readonly IRoleService roleService;

        /// <summary>
        /// 用户角色关系服务：用来读取和保存 UserRole 表。
        /// </summary>
        private readonly IUserRoleService userRoleService;

        /// <summary>
        /// 构造函数。
        /// </summary>
        /// <param name="userId">当前要分配角色的用户 ID</param>
        public FrmUserRoleEdit(string userId)
        {
            InitializeComponent();

            this.userId = userId;
            roleService = new RoleServiceImpl();
            userRoleService = new UserRoleServiceImpl();
        }

        /// <summary>
        /// 窗体加载时执行：
        /// 1. 初始化窗口样式
        /// 2. 显示当前用户信息
        /// 3. 加载所有角色
        /// 4. 把当前用户已有的角色默认勾选
        /// </summary>
        private void FrmUserRoleEdit_Load(object sender, EventArgs e)
        {
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;

            LoadUserInfo();
            LoadRoleList();
        }

        /// <summary>
        /// 加载当前用户信息。
        ///
        /// 这里只是为了在页面上显示“当前用户：xxx”，
        /// 真正保存关系时仍然使用 userId。
        /// </summary>
        private void LoadUserInfo()
        {
            if (string.IsNullOrWhiteSpace(userId))
            {
                lblUserName.Text = "未选择用户";
                return;
            }

            List<MiniExcelDto> users = MiniExcelHelper.QuerySheet<MiniExcelDto>(
                excelPath,
                ExcelSheetNames.USER);

            MiniExcelDto? user = users.FirstOrDefault(u =>
                u.UserId == userId &&
                u.IsDetected == false);

            if (user == null)
            {
                lblUserName.Text = "未找到用户";
                return;
            }

            lblUserName.Text = $"{user.NickName}（{user.UserName}）";
        }

        /// <summary>
        /// 加载角色勾选列表。
        ///
        /// 逻辑：
        /// 1. 读取所有启用的角色
        /// 2. 读取当前用户已经拥有的角色 ID
        /// 3. 把角色放进 CheckedListBox
        /// 4. 已拥有的角色默认勾选
        /// </summary>
        private void LoadRoleList()
        {
            chkRoleList.Items.Clear();

            // 当前用户已经拥有的角色 ID。
            List<string> selectedRoleIds = userRoleService.GetRoleIdsByUserId(userId);

            // 只展示启用状态的角色，禁用角色不再分配。
            List<Role> roles = roleService.GetAllRoles()
                .Where(r => r.IsEnable == true)
                .ToList();

            if (roles.Count == 0)
            {
                lblEmptyTip.Visible = true;
                lblEmptyTip.Text = "暂无可分配角色，请先在角色管理中新增角色";
                return;
            }

            lblEmptyTip.Visible = false;

            foreach (Role role in roles)
            {
                RoleListItem item = new RoleListItem(role);

                // 如果当前用户已经拥有这个角色，就默认勾选。
                bool isChecked = selectedRoleIds.Contains(role.RoleId);

                chkRoleList.Items.Add(item, isChecked);
            }
        }

        /// <summary>
        /// 保存按钮：
        /// 收集所有勾选的角色 ID，然后交给 UserRoleService 保存。
        /// </summary>
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(userId))
            {
                Notification.warn(this, "提示", "未选择用户，无法保存角色");
                return;
            }

            List<string> selectedRoleIds = new List<string>();

            foreach (object checkedItem in chkRoleList.CheckedItems)
            {
                if (checkedItem is RoleListItem item)
                {
                    selectedRoleIds.Add(item.RoleId);
                }
            }

            try
            {
                userRoleService.SaveUserRoles(userId, selectedRoleIds);

                Notification.success(this, "成功", "用户角色保存成功");
                Close();
            }
            catch (IOException)
            {
                Notification.error(this, "保存失败", "SystemData.xlsx 正在被 Excel 打开，请关闭 Excel 后再保存");
            }
            catch (Exception ex)
            {
                Notification.error(this, "保存失败", ex.Message);
            }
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
        /// 因为保存时我们需要拿到 RoleId，
        /// 但界面上更适合显示 RoleName + RoleCode。
        /// </summary>
        private class RoleListItem
        {
            /// <summary>
            /// 角色 ID，保存 UserRole 时真正用它。
            /// </summary>
            public string RoleId { get; }

            /// <summary>
            /// 显示在列表里的文字。
            /// </summary>
            private string DisplayText { get; }

            public RoleListItem(Role role)
            {
                RoleId = role.RoleId;
                DisplayText = $"{role.RoleName}    {role.RoleCode}";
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
