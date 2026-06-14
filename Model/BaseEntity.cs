using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace day07_3_WMS系统_Antd_UI.Model
{
    public class BaseEntity
    {
        public string Id { get; set; }

        public long NumericId { get; set; }



        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreateTime;


        /// <summary>
        /// 更新时间
        /// </summary>
        public DateTime UpdateTime;


        /// <summary>
        /// 是否被删除。 0 未删除 1 已删除
        /// </summary>
        public bool IsDetected;
    }
}
