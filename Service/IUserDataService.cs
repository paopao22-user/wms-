using day07_3_WMS系统_Antd_UI.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace day07_3_WMS系统_Antd_UI.Service
{
    /// <summary>
    /// 获取用户数据的服务接口 ----> FileService ， ExcelService， DatabaseService
    /// </summary>
    public interface IUserDataService
    {
        /// <summary>
        /// 保存用户信息---->用于注册
        /// </summary>
        /// <param name="user"></param>
        /// <returns></returns>
        public bool SaveUser(User user);

        /// <summary>
        /// 获取所有的用户信息 -->用于登录
        /// </summary>
        /// <returns></returns>
        public List<User> GetUsersList();


        /// <summary>
        /// 通过用户id来获取用户信息
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public User GetUserById(string id);


        /// <summary>
        /// 通过用户id来更新用户信息
        /// </summary>
        public bool UpdateUserById(string id, User user);

        /// <summary>
        /// 通过用户id来更新用户管理信息
        /// </summary>
        /// <param name="id"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        public bool UpdateUserManagerById(string id, User user);

        /// <summary>
        /// 通过用户id来删除用户信息
        /// </summary>
        public void DeleteUserById(string id);


        /// <summary>
        /// 删除所有的用户信息
        /// </summary>
        public void DeleteUserList();
    }
}
