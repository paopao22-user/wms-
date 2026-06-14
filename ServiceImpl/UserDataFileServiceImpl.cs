using day07_3_WMS系统_Antd_UI.Constants;
using day07_3_WMS系统_Antd_UI.Model;
using day07_3_WMS系统_Antd_UI.Service;
using day07_3_WMS系统_Antd_UI.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace day07_3_WMS系统_Antd_UI.ServiceImpl
{
    /// <summary>
    /// 文本文件的实现
    /// </summary>
    public class UserDataFileServiceImpl : IUserDataService
    {
        /// <summary>
        /// 查询所有的用户信息  -->用于登录
        /// </summary>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public List<User> GetUsersList()
        {
            List<User> users = new List<User>();
            //1.读取本地文件
            using (StreamReader dr = new StreamReader(UserConstant.USER_DB_PATH))
            {
                while (!dr.EndOfStream)
                {
                    string localuser = dr.ReadLine();
                    if (localuser != null)
                    {
                        users.Add(ParseUser(localuser));  //拿到数据
                        
                    }

                }
             }
            return users;



            //2.解析文件内容，转换为user对象列表



        }

        /// <summary>
        /// 解析用户对象
        /// </summary>
        /// <param name="str"></param>
        /// <returns></returns>
        private User ParseUser(string str)
        {
            if(str == null)
            {
                return null;
                
            }
            User user = new User();
            string[] users = str.Split(' ', StringSplitOptions.RemoveEmptyEntries);

            try
            {
                user.Id = users[0];
                user.NickName = users[1];
                user.UserName = users[2];
                user.PassWord = users[3];
                user.Email = users[4];
                user.Phone = users[5];
                user.IsDetected = bool.Parse(users[6]);


            }
            catch
            {

            }
            return user;
        }

        /// <summary>
        /// 保存用户信息  -->用于注册
        /// </summary>
        /// <param name="user"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public bool SaveUser(User user)
        {
            if (user == null)
            {
                return false;
            }

            string userDB = EncryUser(user);

            using (StreamWriter sw = new StreamWriter(UserConstant.USER_DB_PATH, true))
            {
                sw.WriteLine(userDB);
            }

            return true;
        }


        /// <summary>
        /// 加密用户信息
        /// </summary>
        /// <param name="user"></param>
        /// <returns></returns>
        private string EncryUser(User user)
        {
            if (user == null)
            {
                return null;
            }

            //user.Id = Guid.NewGuid().ToString();  //生成Guid 
            user.Id = SnowflakeIdGenerator.Instance.NextId().ToString(); //这里用雪花算法来生成id

            return $"{user.Id} {user.NickName} {user.UserName} {user.PassWord} {user.Email} {user.Phone} {user.IsDetected}";
        }
    }
}
