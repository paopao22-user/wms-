using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace day07_3_WMS系统_Antd_UI.Model.GlobalInfo
{
    public class GlobalUser
    {
        /// <summary>
        /// 登录成功的用户id，登录成功后会将用户id存储在这里，供其他窗体使用
        /// </summary>
        public static string  Id { get; set; } 

        /// <summary>
        /// 没有加密的密码
        /// </summary>
        public static string Password { get; set; }
    }
}
