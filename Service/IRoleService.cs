using day07_3_WMS系统_Antd_UI.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace day07_3_WMS系统_Antd_UI.Service
{
    /// <summary>
    /// 角色业务接口
    /// 定义角色的增删改查、唯一性校验方法
    /// </summary>
    public interface IRoleService
    {
        /// <summary>
        /// 获取所有角色
        /// </summary>
        /// <returns></returns>
        public List<Role> GetAllRoles();

        /// <summary>
        /// 通过角色id获取角色
        /// </summary>
        /// <param name="roleId"></param>
        /// <returns></returns>
        public Role GetRoleById(string roleId);

        /// <summary>
        /// 新增角色
        /// </summary>
        /// <param name="role"></param>
        public void AddRole(Role role);

        /// <summary>
        /// 修改角色
        /// </summary>
        /// <param name="role"></param>
        public void UpdateRole(Role role);

        /// <summary>
        /// 删除角色通过角色id
        /// </summary>
        /// <param name="roleId"></param>
        public void DeleteRoleById(string roleId);


        /// <summary>
        /// 检查角色名称是否已存在
        /// </summary>
        /// <param name="roleName">角色名称</param>
        /// <param name="excludeId">排除的角色 ID（编辑时排除自己）</param>
        /// <returns>true = 已存在，false = 不存在</returns>
        public bool CheckRoleNameExist(string roleName, string excludeId = null);

        /// <summary>
        /// 检查角色编码是否已存在
        /// </summary>
        /// <param name="roleCode">角色编码</param>
        /// <param name="excludeId">排除的角色 ID（编辑时排除自己）</param>
        /// <returns>true = 已存在，false = 不存在</returns>
        public bool CheckRoleCodeExist(string roleCode, string excludeId = null);
    }
}
