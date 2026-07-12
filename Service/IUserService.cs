using day07_3_WMS系统_Antd_UI.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace day07_3_WMS系统_Antd_UI.Service
{
    public interface IUserService //接口：定义一个规范，规定了实现这个接口的类必须要实现的方法
    {
        //1.定义要登录得接口
        bool Login(User user);


        /// <summary>
        /// 注册接口
        /// </summary>
        /// <param name="user"></param>
        /// <returns></returns>
        bool Register(User user);

        /// <summary>
        /// 记住我
        /// </summary>
        /// <param name="user"></param>
        /// <returns></returns>
        void RememberMe(User user);

        /// <summary>
        /// 获取记住我的用户信息
        /// </summary>
        /// <returns></returns>
        User GetRememberUser();
        

        
    }
}
