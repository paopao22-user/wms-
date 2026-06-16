using day07_3_WMS系统_Antd_UI.Constants;
using day07_3_WMS系统_Antd_UI.Model;
using day07_3_WMS系统_Antd_UI.Model.GlobalInfo;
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

        /// <summary>
        /// 根据id查询用户信息  -->用于修改和删除
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public User GetUserById(string id)
        {
            foreach(var item in GetUsersList())
            {
                if(item.Id == id)
                {
                    return item;
                }
            }
            return null;
        }

        /// <summary>
        /// 根据id修改用户信息  -->用于修改
        /// </summary>
        /// <exception cref="NotImplementedException"></exception>
        public bool UpdateUserById(string id, User user)
        {
            /*
            1. 读取所有用户
            2. 找到当前登录用户
            3. 判断新邮箱/手机号是否被别人占用
            4. 修改当前用户对象
            5. 删除旧 user.txt
            6. 把修改后的用户列表重新写回 user.txt
            7. 返回 true
             */

            //1.拿到所有的用户信息
            List<User> allusers = GetUsersList();
            User olduser = new User();

            bool IsPhoneOrEmailChange = false;   //判断手机号或者密码是否发生了修改

            //如果手机号和邮箱重复，则不能修改



            //2.拿到需要修改的用户信息，进行修改
            foreach(var item in allusers)
            {
                if(item.Id == id)
                {
                    
                    //修改的是手机号或者邮箱
                    if(item.Email != user.Email || item.Phone != user.Phone) //判断是否有重复
                    {
                        IsPhoneOrEmailChange = true;
                    }
                    //修改的不是手机号或者邮箱
                    olduser = item;
                    
                }
            }

            //判断你修改的是不是手机号和邮箱
            allusers.Remove(olduser); //删掉
            if (IsPhoneOrEmailChange)
            {
                foreach(var item in allusers)
                {
                    if(item.Email == user.Email || item.Phone == user.Phone)
                    {
                        //手机号或者邮箱重复的情况下
                        return false;
                    }
                }
            }
            //不重复的情况
            //allusers.Remove(olduser);
            user.Id = GlobalUser.Id; //生成的用户没有id,需要拿到id
            allusers.Add(user); //添加用户

            //3.删除数据文件
            DeleteUserList();


            //4.保存数据文件
            foreach (var u in allusers)
            {
                SaveUser(u);
            }
            return true;
        }

        /// <summary>
        /// 根据id删除用户信息  -->用于删除
        /// </summary>
        /// <exception cref="NotImplementedException"></exception>
        public void DeleteUserById()
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// 删除所有的用户信息  -->用于删除
        /// </summary>
        /// <exception cref="NotImplementedException"></exception>
        public void DeleteUserList()
        {
            //1.删除数据文件
            File.Delete(UserConstant.USER_DB_PATH);
            //2.打印日志
            MyLog<UserDataFileServiceImpl>.LogWarn("删除了用户数据文件");
        }
    }
}
