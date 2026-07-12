using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace day07_3_WMS系统_Antd_UI.Model
{
    public class Permission
    {

        public string PermissionId { get; set; }

        /// <summary>
        /// 权限名称：例如 用户管理、角色管理、新增角色
        /// </summary>
        public string PermissionName { get; set; }

        /// <summary>
        /// 权限编码：例如 user:manager、role:add、role:edit
        /// 后面代码判断权限主要靠它。
        /// </summary>
        public string PermissionCode { get; set; }

        /// <summary>
        /// 权限类型：Menu = 菜单权限，Button = 按钮权限
        /// </summary>
        public string PermissionType { get; set; }

        /// <summary>
        /// 权限描述
        /// </summary>
        public string PermissionDesc { get; set; }


        /// <summary>
        /// 是否启用
        /// true = 启用，这个权限可以正常使用
        /// false = 禁用，这个权限暂时不生效
        /// </summary>
        public bool IsEnable { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 更新时间
        /// </summary>
        public DateTime UpdateTime { get; set; }

        /// <summary>
        /// 软删除
        /// </summary>
        public bool IsDetected { get; set; }
    }
}
