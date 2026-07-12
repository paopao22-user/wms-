using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace day07_3_WMS系统_Antd_UI.Model.Page
{
    public class PageResult
    {

        public  int Page { get; set; } = 1;
        public int PageSize { get; set; } = 15;
        public int Total { get; set; }
    }
}
