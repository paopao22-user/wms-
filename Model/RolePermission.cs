using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace day07_3_WMS系统_Antd_UI.Model
{
    /// <summary>
    /// 角色权限关系表
    /// 
    /// 一行数据表示：
    /// 某一个角色拥有某一个权限。
    /// </summary>
    public class RolePermission
    {
        /// <summary>
        /// 关系 ID，主键
        /// </summary>
        public string Id { get; set; }

        /// <summary>
        /// 角色 ID，对应 Role 表里的 RoleId
        /// </summary>
        public string RoleId { get; set; }

        /// <summary>
        /// 权限 ID，对应 Permission 表里的 PermissionId
        /// </summary>
        public string PermissionId { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 是否软删除
        /// false = 有效
        /// true = 已删除
        /// </summary>
        public bool IsDetected { get; set; }
    }
}
