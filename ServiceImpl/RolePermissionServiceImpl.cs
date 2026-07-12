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
    /// 角色权限关系业务实现类
    /// 
    /// 负责操作 SystemData.xlsx 里的 RolePermission sheet。
    /// 一行 RolePermission 数据表示：
    /// 某一个角色拥有某一个权限。
    /// </summary>
    public class RolePermissionServiceImpl : IRolePermissionService
    {
        /// <summary>
        /// Excel 数据文件路径
        /// </summary>
        private readonly string _excelPath = ExcelConstant.EXCEL_DB_PATH;

        /// <summary>
        /// 读取 RolePermission sheet 的全部原始数据。
        /// 
        /// 注意：
        /// 这里读取全部数据，包括已经软删除的关系。
        /// 因为软删除数据也要保留在 Excel 里。
        /// </summary>
        private List<RolePermission> GetAllRolePermissionRows()
        {
            return MiniExcelHelper.QuerySheetOrEmpty<RolePermission>(_excelPath,ExcelSheetNames.ROLE_PERMISSION);
        }

        /// <summary>
        /// 多 Sheet 安全保存 RolePermission。
        /// 
        /// 现在工作簿至少要保留：
        /// User
        /// Role
        /// Permission
        /// RolePermission
        /// 
        /// 如果这里只保存 List<RolePermission>，
        /// 其它 sheet 会丢失。
        /// </summary>
        private void SaveWorkbookWithRolePermissions(List<RolePermission> rolePermissions)
        {
            // 1. 读取 User sheet，保持用户数据不变
            List<MiniExcelDto> users = MiniExcelHelper.QuerySheet<MiniExcelDto>(
                _excelPath,
                ExcelSheetNames.USER);

            // 2. 读取 Role sheet，保持角色数据不变
            List<Role> roles = MiniExcelHelper.QuerySheet<Role>(
                _excelPath,ExcelSheetNames.ROLE);

            // 3. 读取 Permission sheet，保持权限数据不变
            List<Permission> permissions = MiniExcelHelper.QuerySheetOrEmpty<Permission>(
                _excelPath,ExcelSheetNames.PERMISSION);

            // 4. 读取 UserRole sheet，保持用户角色关系不变
            // UserRole sheet 第一次可能还不存在，所以这里用 QuerySheetOrEmpty
            List<UserRole> userRoles = MiniExcelHelper.QuerySheetOrEmpty<UserRole>(
                _excelPath, ExcelSheetNames.USER_ROLE);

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
        /// 获取所有未删除的角色权限关系
        /// </summary>
        public List<RolePermission> GetAllRolePermissions()
        {
            List<RolePermission> allRows = GetAllRolePermissionRows();

            return allRows
                .Where(rp => rp.IsDetected == false)
                .ToList();
        }

        /// <summary>
        /// 根据角色 ID，获取这个角色拥有的所有权限 ID
        /// </summary>
        public List<string> GetPermissionIdsByRoleId(string roleId)
        {
            if (string.IsNullOrWhiteSpace(roleId))
            {
                return new List<string>();
            }

            return GetAllRolePermissions()
                .Where(rp => rp.RoleId == roleId)
                .Select(rp => rp.PermissionId)
                .Distinct()
                .ToList();
        }

        /// <summary>
        /// 保存某个角色的权限列表。
        /// 
        /// 保存思路：
        /// 1. 读取 RolePermission 全部数据
        /// 2. 把这个角色原来的权限关系全部软删除
        /// 3. 根据当前勾选的 permissionIds 新增关系
        /// 4. 多 Sheet 安全保存
        /// </summary>
        public void SaveRolePermissions(string roleId, List<string> permissionIds)
        {
            if (string.IsNullOrWhiteSpace(roleId))
            {
                return;
            }

            if (permissionIds == null)
            {
                permissionIds = new List<string>();
            }

            // 去掉空值和重复值，避免保存脏数据
            List<string> selectedPermissionIds = permissionIds
                .Where(id => !string.IsNullOrWhiteSpace(id))
                .Distinct()
                .ToList();

            // 1. 读取 RolePermission sheet 的全部原始数据
            List<RolePermission> allRows = GetAllRolePermissionRows();

            // 2. 先把这个角色原来的有效权限关系软删除
            foreach (RolePermission oldRow in allRows.Where(rp =>
                         rp.RoleId == roleId &&
                         rp.IsDetected == false))
            {
                oldRow.IsDetected = true;
            }

            // 3. 再根据当前勾选的权限，新增关系
            foreach (string permissionId in selectedPermissionIds)
            {
                RolePermission newRow = new RolePermission
                {
                    Id = SnowflakeIdGenerator.Instance.NextId().ToString(),
                    RoleId = roleId,
                    PermissionId = permissionId,
                    CreateTime = DateTime.Now,
                    IsDetected = false
                };

                allRows.Add(newRow);
            }

            // 4. 多 Sheet 安全保存
            SaveWorkbookWithRolePermissions(allRows);
        }
    }
}
