using day07_3_WMS系统_Antd_UI.Constants;
using day07_3_WMS系统_Antd_UI.Service;
using day07_3_WMS系统_Antd_UI.ServiceImpl;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace day07_3_WMS系统_Antd_UI.Utils
{
    /// <summary>
    /// 检查工具类
    /// </summary>
    public class CheckUtil
    {
        /// <summary>
        /// 检查用户输入是否合法
        /// </summary>
        /// <returns></returns>
        public static bool CheckUserInput(string str)
        {
            return CheckUserInput(str, UserConstant.USER_INPUT_LENGTH);
        }

        /// <summary>
        /// 检查用户输入是否合法
        /// </summary>
        /// <returns></returns>
        public static bool CheckUserInput(string str, int length)
        {
            if (string.IsNullOrEmpty(str) || str.Length < length)
            {
                return false;
            }
            return true;
        }


        /// <summary>
        /// 检查是否是邮箱格式
        /// </summary>
        /// <param name="userEmail"></param>
        /// <returns></returns>
        public static bool IsEmail(string userEmail)
        {
            //172893789 @ 32432.com
            // 使用正则表达式检查邮箱格式
            string pattern = @"^[^\s]+@[^\s]+\.[^\s]+$";
            return Regex.IsMatch(userEmail, pattern);
        }

        /// <summary>
        /// 判断用户输入的是不是手机
        /// </summary>
        public static bool IsPhone(string userPhone)
        {
            //1 3-9 9
            // 使用正则表达式检查手机格式
            //1 3-9 9
            string pattern = @"^1[3-9]\d{9}$";
            return Regex.IsMatch(userPhone, pattern);
        }



        /// <summary>
        /// 判断邮箱是否存在
        /// </summary>
        /// <param name="email"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public static bool CheckEmailRepeat(string email)
        {
            ILocalUserSystemService localUser = new LocalUserSystemServiceImpl();

            foreach (var item in localUser.GetAllLocalUser())
            {
                if (item.Email == email)
                {
                    return false;
                }
            }

            return true;
        }


    }
}
