using day07_3_WMS系统_Antd_UI.Service;
using day07_3_WMS系统_Antd_UI.ServiceImpl;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace day07_3_WMS系统_Antd_UI.Model.DB
{
    /// <summary>
    /// 存储所有的用户信息
    /// </summary>
    public class UserDb
    {
        /// <summary>
        /// 存储所有的用户信息
        /// </summary>
        private static List<User> Users { get; set; }

        private static IUserDataService _userDataService { get; set; } //用户数据服务接口 txt版本

        private UserDb()
        {
            Users = new List<User>();  //new 一个对象
           
            InitUser(); //初始化
        }


        //实例化所有的用户
        private  static void InitUser()
        {
            //保存一个用户信息
            //User user1 = new User()
            //{
            //    NickName = "管理员",
            //    UserName = "admin",
            //    PassWord = "123456",
            //    Email = "1084057133@qq.com",
            //    Phone = "17602924709",
            //    UpdateTime = DateTime.Now,
            //    CreateTime = DateTime.Now,
            //    IsDetected = false,
            //};

            //Users.Add(user1);//添加一个管理员用户

            _userDataService = new UserDataFileServiceImpl(); //注入
            Users = _userDataService.GetUsersList(); //从txt文件中获取用户信息，来初始化用户对象
        }

        /// <summary>
        /// 返回用户对象
        /// </summary>
        /// <returns></returns>
        public static List<User> GetUserDb()
        {
            //如果用户对象为空，则new一个对象，并且初始化用户信息
            //如果用户对象不为空，则直接返回用户对象
            if (Users == null)
            {
                Users = new List<User>();
                InitUser();
            }

            return Users;

        }
    }
}
