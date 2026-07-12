using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace day07_3_WMS系统_Antd_UI.Service
{
    /// <summary>
    /// 用户权限判断服务接口
    ///
    /// 这个服务不负责保存数据，
    /// 只负责根据 UserRole / RolePermission / Permission
    /// 判断“某个用户拥有哪些权限”。
    /// </summary>
    public interface IUserPermissionService
    {
        /// <summary>
        /// 根据用户 ID，获取这个用户拥有的所有权限编码。
        ///
        /// 例如返回：
        /// user:manager
        /// role:manager
        /// permission:manager
        /// </summary>
        List<string> GetPermissionCodesByUserId(string userId);

        /// <summary>
        /// 判断某个用户是否拥有指定权限编码。
        ///
        /// userId：当前登录用户 ID
        /// permissionCode：要判断的权限编码，例如 role:manager
        /// </summary>
        bool HasPermission(string userId, string permissionCode);
    }
}
