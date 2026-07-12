using day07_3_WMS系统_Antd_UI.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace day07_3_WMS系统_Antd_UI.ThreadLocalDb
{
    /// <summary>
    /// 用户上下文对象 保存全家的登录用户信息
    /// </summary>
    public class UserDbContext
    {
        private static ThreadLocal<User> threadLocal = new ThreadLocal<User>();

        /// <summary>
        /// 获取用户信息
        /// </summary>
        /// <returns></returns>
        public static User GetUser()
        {
            return threadLocal.Value;
        }

        /// <summary>
        /// 保存用户信息
        /// </summary>
        /// <param name="user"></param>
        public static void SaveUser(User user)
        {
            threadLocal.Value = user;
        }

        /// <summary>
        /// 清除用户信息
        /// </summary>
        public static void DeleteUser()
        {
            threadLocal.Value = null;
        }
    }
}
