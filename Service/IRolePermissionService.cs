using day07_3_WMS系统_Antd_UI.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace day07_3_WMS系统_Antd_UI.Service
{
    /// <summary>
    /// 角色权限关系业务接口
    /// 
    /// RolePermission 表不是普通主表，
    /// 它表示“某个角色拥有哪些权限”。
    /// </summary>
    public interface IRolePermissionService
    {
        /// <summary>
        /// 获取所有未删除的角色权限关系
        /// </summary>
        List<RolePermission> GetAllRolePermissions();

        /// <summary>
        /// 根据角色 ID，获取这个角色拥有的所有权限 ID
        /// 
        /// 用途：
        /// 打开“分配权限”窗口时，
        /// 根据 RoleId 查出哪些权限应该被勾选。
        /// </summary>
        List<string> GetPermissionIdsByRoleId(string roleId);

        /// <summary>
        /// 保存某个角色的权限
        /// 
        /// roleId：要分配权限的角色
        /// permissionIds：当前勾选的权限 ID 列表
        /// </summary>
        void SaveRolePermissions(string roleId, List<string> permissionIds);
    }
}
