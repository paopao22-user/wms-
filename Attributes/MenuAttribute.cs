using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace day07_3_WMS系统_Antd_UI.Attributes
{
    /// <summary>
    /// 菜单特性
    /// 给自定义控件打标签：菜单名、图标、排序
    /// </summary>
    [AttributeUsage(AttributeTargets.Class)] // 只能标记在类上
    public class MenuAttribute : Attribute
    {
        /// <summary>
        /// 菜单名称
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// 图标
        /// </summary>
        public string Icon { get; set; }

        /// <summary>
        /// 排序号（越小越靠前）
        /// </summary>
        public int Order { get; set; }


        /// <summary>
        /// 菜单需要的权限编码。
        /// 如果为空字符串，代表这个菜单不需要权限，所有登录用户都能看到。
        /// 例如：首页可以不设置，角色管理可以设置为 role:manager。
        /// </summary>
        public string PermissionCode { get; set; } = "";


        // 构造函数必须填菜单名
        public MenuAttribute(string title)
        {
            Title = title;
        }
    }
}
