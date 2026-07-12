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
    /// 用户角色关系业务实现类
    ///
    /// 负责操作 SystemData.xlsx 里的 UserRole sheet。
    ///
    /// 一行 UserRole 数据表示：
    /// 某一个用户拥有某一个角色。
    /// </summary>
    public class UserRoleServiceImpl : IUserRoleService
    {
        /// <summary>
        /// Excel 数据文件路径
        /// </summary>
        private readonly string _excelPath = ExcelConstant.EXCEL_DB_PATH;

        /// <summary>
        /// 读取 UserRole sheet 的全部原始数据。
        ///
        /// 注意：
        /// 这里读取全部数据，包括已经软删除的数据。
        /// 因为软删除数据也要保留在 Excel 里。
        /// </summary>
        private List<UserRole> GetAllUserRoleRows()
        {
            return MiniExcelHelper.QuerySheetOrEmpty<UserRole>(
                _excelPath,
                ExcelSheetNames.USER_ROLE);
        }

        /// <summary>
        /// 多 Sheet 安全保存 UserRole。
        ///
        /// SystemData.xlsx 现在至少要保留：
        /// User
        /// Role
        /// Permission
        /// UserRole
        /// RolePermission
        ///
        /// 如果这里只保存 List<UserRole>，
        /// 其它 sheet 会丢失。
        /// </summary>
        private void SaveWorkbookWithUserRoles(List<UserRole> userRoles)
        {
            // 1. 读取 User sheet，保持用户数据不变
            List<MiniExcelDto> users = MiniExcelHelper.QuerySheet<MiniExcelDto>(
                _excelPath,
                ExcelSheetNames.USER);

            // 2. 读取 Role sheet，保持角色数据不变
            List<Role> roles = MiniExcelHelper.QuerySheet<Role>(
                _excelPath,
                ExcelSheetNames.ROLE);

            // 3. 读取 Permission sheet，保持权限数据不变
            // Permission sheet 第一次可能还不存在，所以这里用 QuerySheetOrEmpty
            List<Permission> permissions = MiniExcelHelper.QuerySheetOrEmpty<Permission>(
                _excelPath,
                ExcelSheetNames.PERMISSION);

            // 4. 读取 RolePermission sheet，保持角色权限关系不变
            // RolePermission sheet 第一次可能还不存在，所以这里用 QuerySheetOrEmpty
            List<RolePermission> rolePermissions = MiniExcelHelper.QuerySheetOrEmpty<RolePermission>(
                _excelPath,
                ExcelSheetNames.ROLE_PERMISSION);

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
        /// 获取所有未删除的用户角色关系。
        /// </summary>
        public List<UserRole> GetAllUserRoles()
        {
            List<UserRole> allRows = GetAllUserRoleRows();

            return allRows
                .Where(ur => ur.IsDetected == false)
                .ToList();
        }

        /// <summary>
        /// 根据用户 ID，获取这个用户拥有的所有角色 ID。
        /// </summary>
        public List<string> GetRoleIdsByUserId(string userId)
        {
            if (string.IsNullOrWhiteSpace(userId))
            {
                return new List<string>();
            }

            return GetAllUserRoles()
                .Where(ur => ur.UserId == userId)
                .Select(ur => ur.RoleId)
                .Distinct()
                .ToList();
        }

        /// <summary>
        /// 保存某个用户的角色列表。
        ///
        /// 保存思路：
        /// 1. 读取 UserRole 全部数据
        /// 2. 把这个用户原来的角色关系全部软删除
        /// 3. 根据当前勾选的 roleIds 新增关系
        /// 4. 多 Sheet 安全保存
        /// </summary>
        public void SaveUserRoles(string userId, List<string> roleIds)
        {
            if (string.IsNullOrWhiteSpace(userId))
            {
                return;
            }

            if (roleIds == null)
            {
                roleIds = new List<string>();
            }

            // 去掉空值和重复值，避免保存脏数据
            List<string> selectedRoleIds = roleIds
                .Where(id => !string.IsNullOrWhiteSpace(id))
                .Distinct()
                .ToList();

            // 1. 读取 UserRole sheet 的全部原始数据
            List<UserRole> allRows = GetAllUserRoleRows();

            // 2. 先把这个用户原来的有效角色关系软删除
            foreach (UserRole oldRow in allRows.Where(ur =>
                         ur.UserId == userId &&
                         ur.IsDetected == false))
            {
                oldRow.IsDetected = true;
            }

            // 3. 再根据当前勾选的角色，新增关系
            foreach (string roleId in selectedRoleIds)
            {
                UserRole newRow = new UserRole
                {
                    Id = SnowflakeIdGenerator.Instance.NextId().ToString(),
                    UserId = userId,
                    RoleId = roleId,
                    CreateTime = DateTime.Now,
                    IsDetected = false
                };

                allRows.Add(newRow);
            }

            // 4. 多 Sheet 安全保存
            SaveWorkbookWithUserRoles(allRows);
        }
    }
}
