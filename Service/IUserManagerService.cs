using day07_3_WMS系统_Antd_UI.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace day07_3_WMS系统_Antd_UI.Service
{
    public interface IUserManagerService
    {
        /// <summary>
        /// 获取所有用户信息
        /// </summary>
        /// <returns></returns>
        public List<User> GetAllUser();

        /// <summary>
        /// 保存用户信息
        /// </summary>
        public void SaveUser(User user);

        /// <summary>
        /// 删除用户信息
        /// </summary>
        public void DeleteUser(string id);


        /// <summary>
        /// 修改用户信息
        /// </summary>
        public void UpDateUser(string id, User user);

        /// <summary>
        /// 根据用户Id获取用户信息
        /// </summary>
        /// <param name="id">用户Id</param>
        /// <returns>用户信息</returns>
        public User GetUserById(string id);
    }
}
