using day07_3_WMS系统_Antd_UI.Constants;
using day07_3_WMS系统_Antd_UI.Model;
using day07_3_WMS系统_Antd_UI.Model.ExcelModel;
using day07_3_WMS系统_Antd_UI.Service;
using day07_3_WMS系统_Antd_UI.Utils;
using day07_3_WMS系统_Antd_UI.Utils.ExcelHelper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace day07_3_WMS系统_Antd_UI.ServiceImpl
{
    /// <summary>
    /// 权限业务实现类
    /// 
    /// 负责操作 SystemData.xlsx 里的 Permission sheet。
    /// 注意：这是多 Sheet 文件，保存时不能只保存 Permission，
    /// 必须把 User / Role / Permission 一起保存回去。
    /// </summary>
    public class PermissionServiceImpl : IPermissionService
    {
        /// <summary>
        /// Excel 数据文件路径
        /// </summary>
        private readonly string _excelPath = ExcelConstant.EXCEL_DB_PATH;

        /// <summary>
        /// 读取 Permission sheet 的全部原始数据。
        /// 
        /// 注意：
        /// 这里读取的是全部权限，包括已经软删除的数据。
        /// 因为软删除的数据也要保留在 Excel 中，只是页面不显示。
        /// </summary>
        private List<Permission> GetAllPermissionRows()
        {
            return MiniExcelHelper.QuerySheetOrEmpty<Permission>(_excelPath, ExcelSheetNames.PERMISSION);
        }

        /// <summary>
        /// 安全保存 Permission sheet。
        /// 
        /// 当前至少要保留：
        /// 1. User sheet
        /// 2. Role sheet
        /// 3. Permission sheet
        /// 
        /// 如果只保存 List<Permission>，会导致 User / Role sheet 丢失。
        /// </summary>
        private void SaveUserRolePermissionSheets(List<Permission> permissions)
        {
            // 1. 读取 User sheet，保持用户数据不变
            List<MiniExcelDto> users = MiniExcelHelper.QuerySheet<MiniExcelDto>(_excelPath, ExcelSheetNames.USER);

            // 2. 读取 Role sheet，保持角色数据不变
            List<Role> roles = MiniExcelHelper.QuerySheet<Role>(_excelPath, ExcelSheetNames.ROLE);

            // 3. 读取 RolePermission sheet，保持角色权限关系不变
            // RolePermission sheet 第一次可能还不存在，所以这里用 QuerySheetOrEmpty
            List<RolePermission> rolePermissions =
                MiniExcelHelper.QuerySheetOrEmpty<RolePermission>(_excelPath, ExcelSheetNames.ROLE_PERMISSION);

            // 4. 读取 UserRole sheet，保持用户角色关系不变
            // UserRole sheet 第一次可能还不存在，所以这里用 QuerySheetOrEmpty
            List<UserRole> userRoles =
                MiniExcelHelper.QuerySheetOrEmpty<UserRole>(_excelPath, ExcelSheetNames.USER_ROLE);

            // 5. 组装多 Sheet 数据
            Dictionary<string, object> sheets = new Dictionary<string, object>
            {
                [ExcelSheetNames.USER] = users,
                [ExcelSheetNames.ROLE] = roles,
                [ExcelSheetNames.PERMISSION] = permissions,
                [ExcelSheetNames.USER_ROLE] = userRoles,
                [ExcelSheetNames.ROLE_PERMISSION] = rolePermissions
            };

            // 6. 一次性保存整个工作簿
            MiniExcelHelper.SaveSheets(_excelPath, sheets);
        }

        /// <summary>
        /// 获取所有未删除的权限
        /// </summary>
        public List<Permission> GetAllPermissions()
        {
            List<Permission> allPermissions = GetAllPermissionRows();

            return allPermissions
                .Where(p => p.IsDetected == false)
                .ToList();
        }

        /// <summary>
        /// 根据权限 ID 获取单个权限
        /// </summary>
        public Permission? GetPermissionById(string permissionId)
        {
            List<Permission> allPermissions = GetAllPermissionRows();

            return allPermissions.FirstOrDefault(p =>
                p.PermissionId == permissionId &&
                p.IsDetected == false);
        }

        /// <summary>
        /// 新增权限
        /// </summary>
        public void AddPermission(Permission permission)
        {
            if (permission == null)
            {
                return;
            }

            // 1. 设置系统字段
            permission.PermissionId = SnowflakeIdGenerator.Instance.NextId().ToString();
            permission.CreateTime = DateTime.Now;
            permission.UpdateTime = DateTime.Now;
            //permission.IsEnable = true;
            permission.IsDetected = false;

            // 2. 读取 Permission sheet 的全部数据
            List<Permission> allPermissions = GetAllPermissionRows();

            // 3. 把新权限加入列表
            allPermissions.Add(permission);

            // 4. 多 Sheet 安全保存
            SaveUserRolePermissionSheets(allPermissions);
        }

        /// <summary>
        /// 修改权限
        /// </summary>
        public void UpdatePermission(Permission permission)
        {
            if (permission == null)
            {
                return;
            }

            // 1. 读取 Permission sheet 的全部数据
            List<Permission> allPermissions = GetAllPermissionRows();

            // 2. 找到要修改的那一行
            Permission? oldPermission = allPermissions.FirstOrDefault(p =>
                p.PermissionId == permission.PermissionId);

            if (oldPermission == null)
            {
                return;
            }

            // 3. 只修改页面允许编辑的字段
            oldPermission.PermissionName = permission.PermissionName;
            oldPermission.PermissionCode = permission.PermissionCode;
            oldPermission.PermissionType = permission.PermissionType;
            oldPermission.PermissionDesc = permission.PermissionDesc;
            oldPermission.IsEnable = permission.IsEnable;

            // 4. 更新时间由服务层统一维护
            oldPermission.UpdateTime = DateTime.Now;

            // 5. 不要改 PermissionId / CreateTime / IsDetected
            SaveUserRolePermissionSheets(allPermissions);
        }

        /// <summary>
        /// 根据权限 ID 软删除权限
        /// </summary>
        public void DeletePermissionById(string permissionId)
        {
            // 1. 读取 Permission sheet 的全部数据
            List<Permission> allPermissions = GetAllPermissionRows();

            // 2. 找到未删除的目标权限
            Permission? permission = allPermissions.FirstOrDefault(p =>
                p.PermissionId == permissionId &&
                p.IsDetected == false);

            if (permission == null)
            {
                return;
            }

            // 3. 软删除：不是真的删掉 Excel 行，只是打标记
            permission.IsDetected = true;
            permission.UpdateTime = DateTime.Now;

            // 4. 多 Sheet 安全保存
            SaveUserRolePermissionSheets(allPermissions);
        }

        /// <summary>
        /// 检查权限名称是否已存在
        /// </summary>
        public bool CheckPermissionNameExist(string permissionName, string excludeId = null)
        {
            string name = permissionName.Trim();

            return GetAllPermissions().Any(p =>
                p.PermissionName == name &&
                (excludeId == null || p.PermissionId != excludeId));
        }

        /// <summary>
        /// 检查权限编码是否已存在
        /// </summary>
        public bool CheckPermissionCodeExist(string permissionCode, string excludeId = null)
        {
            string code = permissionCode.Trim();

            return GetAllPermissions().Any(p =>
                p.PermissionCode == code &&
                (excludeId == null || p.PermissionId != excludeId));
        }
    }
}
