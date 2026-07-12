using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace day07_3_WMS系统_Antd_UI.Model.Menu
{
    /// <summary>
    /// 菜单实体
    /// </summary>
    public class MenuInfo
    {

        public string Title { get; set; }
        public string Icon { get; set; }
        public int Order { get; set; }

        /// <summary>
        /// 当前菜单需要的权限编码。
        /// 主窗体加载菜单时，会用它和当前用户拥有的权限编码做比较。
        /// </summary>
        public string PermissionCode { get; set; } = "";
        public Type ControlType { get; set; }
    }
}
