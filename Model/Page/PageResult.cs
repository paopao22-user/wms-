using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace day07_3_WMS系统_Antd_UI.Model.Page
{
    /// <summary>
    /// 分页对象
    /// </summary>
    public class PageResult<T>
    {
        /// <summary>
        /// 所有的数据
        /// </summary>
        public List<T> Rows { get; set; } = new();

        /// <summary>
        /// 总共的数量
        /// </summary>
        public int Total { get; set; }
    }
}
