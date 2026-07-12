using day07_3_WMS系统_Antd_UI.Model;
using day07_3_WMS系统_Antd_UI.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace day07_3_WMS系统_Antd_UI.ServiceImpl
{
    public class UserManagerServiceImpl : IUserManagerService
    {

        public IUserDataService userDataService { get; set; }


        public UserManagerServiceImpl()
        {
            userDataService = new UserDataFileServiceImpl(); //注入
        }



        /// <summary>
        /// 加载所有用户数据
        /// </summary>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public List<User> GetAllUser()
        {

            return userDataService.GetUsersList();
        }

        /// <summary>
        /// 保存用户
        /// </summary>
        /// <exception cref="NotImplementedException"></exception>
        public void SaveUser(User user)
        {
            userDataService.SaveUser(user);
        }

        /// <summary>
        /// 跟新用户
        /// </summary>
        /// <exception cref="NotImplementedException"></exception>
        public void UpDateUser(string id,User user)
        {
            userDataService.UpdateUserManagerById(id,user);
        }

        /// <summary>
        /// 根据用户id删除用户
        /// </summary>
        /// <param name="id"></param>
        public void DeleteUser(string id)
        {
            userDataService.DeleteUserById(id);
        }

        /// <summary>
        /// 根据用户id获取用户信息
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public User GetUserById(string id)
        {
           return  userDataService.GetUserById(id);
        }
    }
}
