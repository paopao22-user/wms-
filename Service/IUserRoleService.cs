using day07_3_WMS系统_Antd_UI.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace day07_3_WMS系统_Antd_UI.Service
{
    /// <summary>
    /// 用户角色关系业务接口
    ///
    /// UserRole 表不是普通主表，
    /// 它表示“某个用户拥有哪些角色”。
    /// </summary>
    public interface IUserRoleService
    {
        /// <summary>
        /// 获取所有未删除的用户角色关系。
        /// </summary>
        List<UserRole> GetAllUserRoles();

        /// <summary>
        /// 根据用户 ID，获取这个用户拥有的所有角色 ID。
        ///
        /// 用途：
        /// 打开“分配角色”窗口时，
        /// 根据 UserId 查出哪些角色应该被默认勾选。
        /// </summary>
        List<string> GetRoleIdsByUserId(string userId);

        /// <summary>
        /// 保存某个用户的角色。
        ///
        /// userId：要分配角色的用户
        /// roleIds：当前勾选的角色 ID 列表
        /// </summary>
        void SaveUserRoles(string userId, List<string> roleIds);
    }
}
