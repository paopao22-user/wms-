using day07_3_WMS系统_Antd_UI.Constants;
using day07_3_WMS系统_Antd_UI.Model;
using day07_3_WMS系统_Antd_UI.Model.GlobalInfo;
using day07_3_WMS系统_Antd_UI.Service;
using day07_3_WMS系统_Antd_UI.ThreadLocalDb;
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
                user.AvatarPath = users[7];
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
            //加密
            string userDB = EncryUser(user);
            //追加到文件中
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

            return $"{user.Id} {user.NickName} {user.UserName} {user.PassWord} {user.Email} {user.Phone} {user.IsDetected} {user.AvatarPath}";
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
            //参数id为找到要修改谁， 参数user为保存修改后的信用户信息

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

            //这里的user是传进来的参数用户信息，是没有加密的，需要进行加密
            string pwd = user.PassWord; //先保存一个没有加密的密码，用临时变量来保存
            user.PassWord = MD5Util.GetMD5(user.PassWord); //密码是加密后的密码
            allusers.Add(user); //添加用户

            //3.删除数据文件
            DeleteUserList();


            //4.保存数据文件
            foreach (var u in allusers)
            {
                SaveUser(u);//这里修改的是内存里面的用户信息
            }
            //更新之后在ThreadLocal里面保存的用户信息也需要更新，先删除再保存
            UserDbContext.DeleteUser();
            user.PassWord = pwd; //ThreadLocal里面的密码保存是用没有加密的密码，即上下文里面存放的是明文密码
            UserDbContext.SaveUser(user);
            return true;
        }

        /// <summary>
        /// 通过用户id来更新用户管理信息
        /// </summary>
        /// <param name="id"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        public bool UpdateUserManagerById(string id, User user)
        {
            //参数id为找到要修改谁， 参数user为保存修改后的信用户信息

            //1.拿到所有的用户信息
            List<User> allusers = GetUsersList();
            User olduser = new User();

            bool IsPhoneOrEmailChange = false;   //判断手机号或者密码是否发生了修改

            //如果手机号和邮箱重复，则不能修改



            //2.拿到需要修改的用户信息，进行修改
            foreach (var item in allusers)
            {
                if (item.Id == id)
                {

                    //修改的是手机号或者邮箱
                    if (item.Email != user.Email || item.Phone != user.Phone) //判断是否有重复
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
                foreach (var item in allusers)
                {
                    if (item.Email == user.Email || item.Phone == user.Phone)
                    {
                        //手机号或者邮箱重复的情况下
                        return false;
                    }
                }
            }
            
            allusers.Add(user); //添加用户

            //3.删除数据文件
            DeleteUserList();


            //4.保存数据文件
            foreach (var u in allusers)
            {
                SaveUser(u);//这里修改的是内存里面的用户信息
            }
           
            return true;
        }

        /// <summary>
        /// 根据id删除用户信息  -->用于删除
        /// </summary>
        /// <exception cref="NotImplementedException"></exception>
        public void DeleteUserById(string id)
        {
            //// 1.读取全部用户
            //List<User> allUsers = GetUsersList();

            //// 2.删除指定 ID 的用户
            //int deleteCount = allUsers.RemoveAll(user => user.Id == id);

            //// 没找到对应用户，不需要重写文件
            //if (deleteCount == 0)
            //{
            //    return;
            //}

            //// 3.覆盖写入剩余用户
            //using (StreamWriter sw = new StreamWriter(
            //    UserConstant.USER_DB_PATH,
            //    false))
            //{
            //    foreach (User user in allUsers)
            //    {
            //        string userData =
            //            $"{user.Id} {user.NickName} {user.UserName} " +
            //            $"{user.PassWord} {user.Email} {user.Phone} " +
            //            $"{user.IsDetected} {user.AvatarPath}";

            //        sw.WriteLine(userData);
            //    }
            //}

            //// 4.记录日志
            //MyLog<UserDataFileServiceImpl>
            //    .LogWarn($"删除了用户，用户ID：{id}");
            var allusers = GetUsersList();
            foreach(var item in allusers)
            {
                if(item.Id == id)
                {
                    item.IsDetected = true;
                }
            }
            
            //删除数据文件
            DeleteUserList();

            //保存数据文件
            foreach (var u in allusers)
            {
                SaveUser(u);//这里修改的是内存里面的用户信息
            }
            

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
