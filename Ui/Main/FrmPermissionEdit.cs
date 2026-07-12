using AntdUI;
using day07_3_WMS系统_Antd_UI.Model;
using day07_3_WMS系统_Antd_UI.Service;
using day07_3_WMS系统_Antd_UI.ServiceImpl;

namespace day07_3_WMS系统_Antd_UI.Ui.Main
{
    /// <summary>
    /// 权限编辑弹窗。
    /// 传 null 或不传参数 = 新增模式。
    /// 传 permissionId = 编辑模式。
    /// </summary>
    public partial class FrmPermissionEdit : Form
    {
        /// <summary>
        /// 权限服务：负责新增、修改、查询权限。
        /// 页面不直接操作 Excel，统一交给 service。
        /// </summary>
        private IPermissionService permissionService { get; set; }

        /// <summary>
        /// 当前编辑的权限 ID。
        /// null 或空字符串表示新增模式。
        /// </summary>
        private string? permissionId;

        /// <summary>
        /// 编辑模式下查出来的原始权限对象。
        /// 保存时在这个对象上改字段，再交给服务更新。
        /// </summary>
        private Permission? editPermission;

        /// <summary>
        /// 无参构造：新增权限时使用。
        /// </summary>
        public FrmPermissionEdit()
        {
            InitializeComponent();
            permissionService = new PermissionServiceImpl();
        }

        /// <summary>
        /// 有参构造：编辑权限时使用。
        /// </summary>
        /// <param name="id">要编辑的权限 ID；传 null 表示新增。</param>
        public FrmPermissionEdit(string? id)
        {
            InitializeComponent();
            permissionService = new PermissionServiceImpl();
            permissionId = id;
        }

        /// <summary>
        /// 窗体加载时，根据新增/编辑模式初始化页面。
        /// </summary>
        private void FrmPermissionEdit_Load(object sender, EventArgs e)
        {
            // 这些窗体属性放在 Load 里，和 FrmRoleEdit 的写法保持一致。
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;

            // 权限类型默认给两个常用值：
            // Menu = 菜单权限，Button = 按钮权限。
            if (cmbPermissionType.Items.Count == 0)
            {
                cmbPermissionType.Items.Add("Menu");
                cmbPermissionType.Items.Add("Button");
            }

            if (!string.IsNullOrWhiteSpace(permissionId))
            {
                // ========== 编辑模式 ==========
                Text = "编辑权限";
                lblTitle.Text = "编辑权限";
                btnSave.Text = "修改权限";

                // 根据 ID 查询权限，查不到就提示并关闭，避免后面空对象报错。
                editPermission = permissionService.GetPermissionById(permissionId);
                if (editPermission == null)
                {
                    Notification.warn(this, "提示", "未找到要编辑的权限");
                    Close();
                    return;
                }

                // 把权限数据回显到页面控件。
                txtPermissionName.Text = editPermission.PermissionName;
                txtPermissionCode.Text = editPermission.PermissionCode;
                cmbPermissionType.Text = editPermission.PermissionType;
                txtPermissionDesc.Text = editPermission.PermissionDesc;
                chkIsEnable.Checked = editPermission.IsEnable;
            }
            else
            {
                // ========== 新增模式 ==========
                Text = "新增权限";
                lblTitle.Text = "新增权限";
                btnSave.Text = "保存权限";

                // 新增时默认启用，权限类型默认 Menu。
                chkIsEnable.Checked = true;
                cmbPermissionType.SelectedIndex = 0;
            }
        }

        /// <summary>
        /// 取消按钮：关闭弹窗，不保存任何数据。
        /// </summary>
        private void btnCancel_Click(object sender, EventArgs e)
        {
            Close();
        }

        /// <summary>
        /// 保存按钮：根据当前模式执行新增或修改。
        /// </summary>
        private void btnSave_Click(object sender, EventArgs e)
        {
            // ========== 第 1 步：基础输入校验 ==========

            string permissionName = txtPermissionName.Text.Trim();
            string permissionCode = txtPermissionCode.Text.Trim();
            string permissionType = cmbPermissionType.Text.Trim();
            string permissionDesc = txtPermissionDesc.Text.Trim();

            if (string.IsNullOrWhiteSpace(permissionName))
            {
                Notification.warn(this, "提示", "权限名称不能为空");
                return;
            }

            if (string.IsNullOrWhiteSpace(permissionCode))
            {
                Notification.warn(this, "提示", "权限编码不能为空");
                return;
            }

            if (string.IsNullOrWhiteSpace(permissionType))
            {
                Notification.warn(this, "提示", "权限类型不能为空");
                return;
            }

            // ========== 第 2 步：唯一性校验 ==========

            if (string.IsNullOrWhiteSpace(permissionId))
            {
                // 新增模式：所有未删除权限里不能有同名或同编码。
                if (permissionService.CheckPermissionNameExist(permissionName))
                {
                    Notification.warn(this, "提示", "该权限名称已存在，请更换");
                    return;
                }

                if (permissionService.CheckPermissionCodeExist(permissionCode))
                {
                    Notification.warn(this, "提示", "该权限编码已存在，请更换");
                    return;
                }
            }
            else
            {
                // 编辑模式：检查重复时要排除自己，否则会把自己当成重复数据。
                if (permissionService.CheckPermissionNameExist(permissionName, permissionId))
                {
                    Notification.warn(this, "提示", "该权限名称已存在，请更换");
                    return;
                }

                if (permissionService.CheckPermissionCodeExist(permissionCode, permissionId))
                {
                    Notification.warn(this, "提示", "该权限编码已存在，请更换");
                    return;
                }
            }

            // ========== 第 3 步：构建对象并保存 ==========

            if (string.IsNullOrWhiteSpace(permissionId))
            {
                // 新增模式：只填页面字段。
                // PermissionId / CreateTime / UpdateTime / IsDetected 由服务层统一设置。
                Permission newPermission = new Permission
                {
                    PermissionName = permissionName,
                    PermissionCode = permissionCode,
                    PermissionType = permissionType,
                    PermissionDesc = permissionDesc,
                    IsEnable = chkIsEnable.Checked
                };

                permissionService.AddPermission(newPermission);
                Notification.success(this, "成功", "权限新增成功");
            }
            else
            {
                if (editPermission == null)
                {
                    Notification.warn(this, "提示", "权限数据为空，无法修改");
                    return;
                }

                // 编辑模式：在原对象上更新页面允许修改的字段。
                // 不要在这里改 PermissionId / CreateTime / IsDetected。
                editPermission.PermissionName = permissionName;
                editPermission.PermissionCode = permissionCode;
                editPermission.PermissionType = permissionType;
                editPermission.PermissionDesc = permissionDesc;
                editPermission.IsEnable = chkIsEnable.Checked;

                permissionService.UpdatePermission(editPermission);
                Notification.success(this, "成功", "权限修改成功");
            }

            Close();
        }
    }
}
