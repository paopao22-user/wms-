using day07_3_WMS系统_Antd_UI.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace day07_3_WMS系统_Antd_UI.Service
{
    /// <summary>
    /// 本地用户服务接口，定义了与本地用户相关的操作方法，如登录、注册等
    /// </summary>
    public interface ILocalUserSystemService
    {

        /// <summary>
        /// 获取所有本地用户
        /// </summary>
        /// <returns></returns>
        public List<User> GetAllLocalUser();

        /// <summary>
        /// 保存用户
        /// </summary>
        /// <param name="user"></param>
        public void SaveUser(User user);


        /// <summary>
        /// 删除用户
        /// </summary>
        /// <param name="user"></param>
        public void DeleteUser(User user);

        /// <summary>
        /// 更新其他用户信息
        /// </summary>
        /// <param name="user1">要修改的用户</param>
        /// <param name="user2">修改成的用户信息</param>
        public void updateUser(User user1, User user2);

        /// <summary>
        /// 删除所有用户信息
        /// </summary>
        public void DeleteUserList();

        /// <summary>
        /// 通过id来更新用户信息
        /// </summary>
        /// <param name="id"></param>
        /// <param name="user"></param>
        public bool UpDateUserById(string id, User user);

        /// <summary>
        /// 通过用户id来获取用户信息
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public User GetUserById(string id);
    }
}
