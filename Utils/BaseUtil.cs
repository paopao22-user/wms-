using day07_3_WMS系统_Antd_UI.Constants;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace day07_3_WMS系统_Antd_UI.Utils
{
    public class BaseUtil
    {

        public static string GetBase64(string str)
        {
            if (string.IsNullOrEmpty(str))
            {
                return null;
            }
            //加盐 增加复杂度
            str += UserConstant.REMEMBER_SALT;

            //先将字符串转为byte[]
            byte[] bytes = Encoding.UTF8.GetBytes(str);
            //再将byte[]转为Base64编码
            return Convert.ToBase64String(bytes);
        }


        public static string FromBase64(string base64)
        {

            if (string.IsNullOrEmpty(base64))
            {
                return null;
            }

            try
            {
               byte[] bytes = Convert.FromBase64String(base64);

                string str = Encoding.UTF8.GetString(bytes);
                string result = str.Substring(0, str.IndexOf(UserConstant.REMEMBER_SALT));
                return result;

            }
            catch
            {
                return null;
            }
        }
    }

}
