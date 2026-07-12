using day07_3_WMS系统_Antd_UI.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace day07_3_WMS系统_Antd_UI.Service
{
    /// <summary>
    /// 权限业务接口
    /// 
    /// 接口只定义“能做什么”，不关心数据到底存在哪里。
    /// 以后页面只调用 IPermissionService，不直接操作 Excel。
    /// </summary>
    public interface IPermissionService
    {
        /// <summary>
        /// 获取所有未删除的权限
        /// </summary>
       public List<Permission> GetAllPermissions();

        /// <summary>
        /// 根据权限 ID 获取单个权限
        /// 找不到时返回 null
        /// </summary>
        public Permission? GetPermissionById(string permissionId);

        /// <summary>
        /// 新增权限
        /// </summary>
        public void AddPermission(Permission permission);

        /// <summary>
        /// 修改权限
        /// </summary>
        public void UpdatePermission(Permission permission);

        /// <summary>
        /// 根据权限 ID 软删除权限
        /// </summary>
        public void DeletePermissionById(string permissionId);

        /// <summary>
        /// 检查权限名称是否已经存在
        /// excludeId 用于编辑时排除自己
        /// </summary>
        public bool CheckPermissionNameExist(string permissionName, string excludeId = null);

        /// <summary>
        /// 检查权限编码是否已经存在
        /// excludeId 用于编辑时排除自己
        /// </summary>
        public bool CheckPermissionCodeExist(string permissionCode, string excludeId = null);
    }
}
