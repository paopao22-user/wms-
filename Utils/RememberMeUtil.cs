using day07_3_WMS系统_Antd_UI.Constants;
using day07_3_WMS系统_Antd_UI.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace day07_3_WMS系统_Antd_UI.Utils
{
    /// <summary>
    /// 记住我工具类
    /// </summary>
    public class RememberMeUtil
    {
        /// <summary>
        /// 加密用户信息---把格式改成txt格式，即把数据写入txt文件保持格式
        /// </summary>
        /// <param name="user"></param>
        /// <returns></returns>
        public static string EneryUser(User user)
        {

            StringBuilder sb = new StringBuilder();
            sb.Append($"{user.UserName} {user.PassWord} {DateTime.Now.AddDays(UserConstant.USER_EXPIRATION_TIME)}");

            //base64编码
            
            return BaseUtil.GetBase64(sb.ToString());
        }

        /// <summary>
        /// 解析用户
        /// </summary>
        /// <param name="str"></param>
        /// <returns></returns>
        public static User ParseUser(string str, out DateTime OutTime)
        {
            ////先解密
            //BaseUtil.FromBase64(str);
            //User user = new User();
            //OutTime = DateTime.Now;


            //try
            //{string[] str1 =  str.Split(" ", StringSplitOptions.RemoveEmptyEntries);

            //if(str1.Length <= 0)
            //{
            //    return null;
            //}

            //user.UserName = str1[0];
            //user.PassWord = str1[1];
            //    //TODO 过期时间
            //    OutTime = DateTime.Parse(str1[2]);
            //}

            //catch
            //{

            //}

            //return user;

            string text = BaseUtil.FromBase64(str);

            User user = new User();
            OutTime = DateTime.Now;

            if (string.IsNullOrEmpty(text))
            {
                return null;
            }

            string[] str1 = text.Split(" ", StringSplitOptions.RemoveEmptyEntries);

            if (str1.Length < 4)
            {
                return null;
            }

            user.UserName = str1[0];
            user.PassWord = str1[1];

            OutTime = DateTime.Parse($"{str1[2]} {str1[3]}");

            return user;
        }
    }
}
