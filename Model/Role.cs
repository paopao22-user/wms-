using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace day07_3_WMS系统_Antd_UI.Model
{
    /// <summary>
    /// 角色实体类
    /// </summary>
    public class Role
    {
        /// <summary>
        /// 角色ID（雪花算法生成，主键）
        /// </summary>
        public string RoleId { get; set; }

        /// <summary>
        /// 角色名称（如"系统管理员"、"仓库操作员"）
        /// 用于页面展示，要求唯一
        /// </summary>
        public string RoleName { get; set; }

        /// <summary>
        /// 角色编码（如"admin"、"operator"、"guest"）
        /// 用于代码里判断权限，要求唯一
        /// </summary>
        public string RoleCode { get; set; }

        /// <summary>
        /// 角色描述（如"拥有系统全部权限"）
        /// 说明这个角色的职责范围
        /// </summary>
        public string RoleDesc { get; set; }

        /// <summary>
        /// 是否启用
        /// true = 启用（这个角色可以正常使用）
        /// false = 禁用（这个角色暂时不能用）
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
        /// 是否被删除（软删除标记）
        /// true = 已删除
        /// false = 未删除
        /// </summary>
        public bool IsDetected { get; set; }
    }
}
