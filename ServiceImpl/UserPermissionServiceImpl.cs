using day07_3_WMS系统_Antd_UI.Model;
using day07_3_WMS系统_Antd_UI.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace day07_3_WMS系统_Antd_UI.ServiceImpl
{
    /// <summary>
    /// 用户权限判断服务实现类
    ///
    /// 核心链路：
    /// UserId
    /// -> UserRole 表查 RoleId
    /// -> RolePermission 表查 PermissionId
    /// -> Permission 表查 PermissionCode
    /// </summary>
    public class UserPermissionServiceImpl : IUserPermissionService
    {
        /// <summary>
        /// 用户角色服务：
        /// 用来根据 UserId 查出这个用户拥有哪些 RoleId。
        /// </summary>
        private readonly IUserRoleService userRoleService;

        /// <summary>
        /// 角色权限服务：
        /// 用来根据 RoleId 查出这个角色拥有哪些 PermissionId。
        /// </summary>
        private readonly IRolePermissionService rolePermissionService;

        /// <summary>
        /// 权限服务：
        /// 用来根据 PermissionId 找到 PermissionCode。
        /// </summary>
        private readonly IPermissionService permissionService;

        public UserPermissionServiceImpl()
        {
            userRoleService = new UserRoleServiceImpl();
            rolePermissionService = new RolePermissionServiceImpl();
            permissionService = new PermissionServiceImpl();
        }

        /// <summary>
        /// 根据用户 ID 获取权限编码列表。
        ///
        /// 这一步是授权判断的核心：
        /// 1. 用户有哪些角色
        /// 2. 这些角色有哪些权限
        /// 3. 这些权限对应哪些权限编码
        /// </summary>
        public List<string> GetPermissionCodesByUserId(string userId)
        {
            if (string.IsNullOrWhiteSpace(userId))
            {
                return new List<string>();
            }

            // 1. 根据 UserId 查出这个用户拥有的角色 ID
            List<string> roleIds = userRoleService.GetRoleIdsByUserId(userId);

            if (roleIds.Count == 0)
            {
                return new List<string>();
            }

            // 2. 根据角色 ID 查出所有权限 ID
            List<string> permissionIds = new List<string>();

            foreach (string roleId in roleIds)
            {
                List<string> ids = rolePermissionService.GetPermissionIdsByRoleId(roleId);
                permissionIds.AddRange(ids);
            }

            // 去重，避免多个角色拥有同一个权限时重复
            permissionIds = permissionIds
                .Where(id => !string.IsNullOrWhiteSpace(id))
                .Distinct()
                .ToList();

            if (permissionIds.Count == 0)
            {
                return new List<string>();
            }

            // 3. 查询所有有效权限
            List<Permission> allPermissions = permissionService.GetAllPermissions();

            // 4. 根据 PermissionId 找到 PermissionCode
            // 这里只返回启用状态的权限，禁用权限不生效
            List<string> permissionCodes = allPermissions
                .Where(p =>
                    p.IsEnable == true &&
                    permissionIds.Contains(p.PermissionId))
                .Select(p => p.PermissionCode)
                .Where(code => !string.IsNullOrWhiteSpace(code))
                .Distinct()
                .ToList();

            return permissionCodes;
        }

        /// <summary>
        /// 判断用户是否拥有某个权限编码。
        /// </summary>
        public bool HasPermission(string userId, string permissionCode)
        {
            if (string.IsNullOrWhiteSpace(userId) ||
                string.IsNullOrWhiteSpace(permissionCode))
            {
                return false;
            }

            // 先获取当前用户拥有的所有权限编码
            List<string> permissionCodes = GetPermissionCodesByUserId(userId);

            // 判断里面是否包含指定权限编码
            return permissionCodes.Contains(permissionCode);
        }
    }
}
