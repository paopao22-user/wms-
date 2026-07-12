using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace day07_3_WMS系统_Antd_UI.Model
{
    /// <summary>
    /// 用户角色关系表
    ///
    /// 一行数据表示：
    /// 某一个用户拥有某一个角色。
    ///
    /// 例如：
    /// 用户 kk 拥有 超级管理员 角色
    /// 用户 zs 拥有 仓库操作员 角色
    /// </summary>
    public class UserRole
    {
        /// <summary>
        /// 关系 ID，主键
        /// 用雪花算法生成，保证每一行关系都有唯一编号。
        /// </summary>
        public string Id { get; set; }

        /// <summary>
        /// 用户 ID
        /// 对应 User sheet 里面的 UserId。
        /// </summary>
        public string UserId { get; set; }

        /// <summary>
        /// 角色 ID
        /// 对应 Role sheet 里面的 RoleId。
        /// </summary>
        public string RoleId { get; set; }

        /// <summary>
        /// 创建时间
        /// 记录这条用户角色关系是什么时候创建的。
        /// </summary>
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 是否软删除
        ///
        /// false = 有效
        /// true = 已删除
        ///
        /// 注意：
        /// 这里不是真的删除 Excel 行，而是把 IsDetected 改成 true。
        /// </summary>
        public bool IsDetected { get; set; }
    }
}
