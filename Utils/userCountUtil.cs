using day07_3_WMS系统_Antd_UI.Constants;
using day07_3_WMS系统_Antd_UI.Model;
using day07_3_WMS系统_Antd_UI.Service;
using day07_3_WMS系统_Antd_UI.ServiceImpl;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace day07_3_WMS系统_Antd_UI.Utils
{
    /// <summary>
    /// 用户账号工具类
    /// </summary>
    public class userCountUtil
    {

        

        /// <summary>
        /// 生成用户随机账号
        /// </summary>
        /// <returns></returns>
        public static string CreateUserCount(int length)
        {
            /* 生成随机账号：
             CreateUserCount(length)
        {
            创建随机数对象 Random
            创建一个空字符串 userCount
            循环 length 次
                随机生成一个 0 到 9 的数字
                把这个数字拼接到 userCount 后面
            返回 userCount
        }
             */
            //Random r = new Random();
            //string userCount = "";
            //for(int i = 0; i< length; i++)
            //{
            //    userCount += r.Next(10);
            //}
            //return userCount;

            /*
             创建 StringBuilder
            循环 length 次
                生成一个随机数字
                Append 追加进去
            最后 ToString 返回字符
             */
            

            //账号重复 产生新账号
            while (true)
            {
                Random r = new Random();
                StringBuilder sb = new StringBuilder();
                for (int i = 0; i < length; i++)
                {
                    sb.Append(r.Next(10));
                }

                if (!CheckUserAccountRepeat(sb.ToString()))
                {
                    return sb.ToString();
                }
                
            }

           

        }

        /// <summary>
        /// 判断生成的账号是否重复
        /// </summary>
        /// <returns></returns>
        private static bool CheckUserAccountRepeat(string userCount)
        {
            /*伪代码：
             * IsUserCountRepeat(account, 已有账号列表)
            {
                遍历 已有账号列表
                    如果 当前账号 == account
                        返回 true
                返回 false
            }
             */


            ILocalUserSystemService localUserSystemService = new LocalUserSystemServiceImpl();
            foreach(var item in localUserSystemService.GetAllLocalUser())
            {
                if(item.UserName == userCount)
                {
                    return true;
                }
            }
            return false;






        }


        /// <summary>
        /// 生成用户随机账号
        /// </summary>
        /// <returns></returns>
        public static string CreateUserCount()
        {
            return CreateUserCount(UserConstant.USER_COUNT_LENGTH);
        }
    }
}
