using day07_3_WMS系统_Antd_UI.Model;
using day07_3_WMS系统_Antd_UI.Model.DB;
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
    public class LocalUserSystemServiceImpl : ILocalUserSystemService
    {
        //注意，为什么我们这里特意new了一个UserDb对象呢，因为这样就可以在这个类中操作UserDb这个实体类了，来实现对用户数据的增删改查功能了。
        //不会影响到其他类对UserDb的操作，因为每个类都有自己的UserDb对象，互不干扰。
        //localUserSystemService 的作用：就是对本地用户数据做增删改查，让 UserServiceImpl 不直接操作 UserDb。

        /// <summary>
        /// 本地用户
        /// </summary>
        private UserDb userDb; //userDb是一个实体类，我们应该用一个服务去操作这个实体类
        /* 实体类只负责表示数据，Service 负责操作这些数据。
         User       = 用户数据长什么样        = 一个用户的数据
        UserDb     = 用户数据放在哪里     = 存很多用户的地方   UserDb 可以理解成一个临时数据库。
        UserService   = 用户数据怎么操作   = 负责登录、注册、查询、修改用户的人
        FrmLogin = 用户界面怎么显示
        调用关系：
        FrmLogin
          ↓ 调用
        UserService
          ↓ 使用
        UserDb
          ↓ 保存
        List<User>


        这里有用到user和userDb，user是一个用户的数据，在进行传输。而userDb是一个存储用户数据的地方，里面有一个List<User>来保存所有的用户信息。
         */

        private IUserDataService userDataService { get; set; }

        /*
         LocalUserSystemServiceImpl 的作用：
        1. 专门管理本地用户数据
        2. 提供增删改查方法
        3. 不让外部直接操作 UserDb.Users
        4. 把数据操作逻辑集中在一个地方
        5. 以后方便把 List 存储换成 txt、json、数据库
         */
        /// <summary>
        /// 所有的用户信息
        /// </summary>
        private List<User> userList;
        /// <summary>
        /// 通过构造方法来进行注入UserDb对象，来实现对用户数据的操作
        /// </summary>
        /// <param name="userDb"></param>
        public LocalUserSystemServiceImpl()
        {
            ////创建了一份新的本地用户数据仓库。
            //userDb = new UserDb(); //实例化一个UserDb对象，来存储用户数据
            ////注意：这里的users 与 Users指向的是同一个对象，users是UserDb中的Users属性的引用，所以对users的操作就是对UserDb中的Users属性的操作。
            ////如果修改了users，那么UserDb中的Users属性也会被修改，因为它们指向的是同一个对象。
            //userList = userDb.Users; //将UserDb中的Users赋值给userList，这样就可以通过users来操作用户数据了。  拿到 UserDb 里面 Users 列表的引用

            // 原来的代码现在由于是单例设计模式了，无法new 对象
            userList = UserDb.GetUserDb(); //通过UserDb的静态方法GetUserDb来获取用户数据，这样就可以通过userList来操作用户数据了。

            userDataService = new UserDataFileServiceImpl();  //注入
        }


        /// <summary>
        /// 查询所有的用户信息
        /// </summary>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public List<User> GetAllLocalUser()
        {
            return userList; //返回所有的用户信息
        }
        /// <summary>
        /// 删除用户信息
        /// </summary>
        /// <param name="user"></param>
        public void DeleteUser(User user)
        {
            //真实删除：从用户列表中删除指定的用户
            userList.Remove(user); //从用户列表中删除指定的用户
        }

        /// <summary>
        /// 删除所有的用户信息
        /// </summary>
        /// <exception cref="NotImplementedException"></exception>
        public void DeleteUserList()
        {
            userDataService.DeleteUserList(); //调用UserDataFileServiceImpl里面的DeleteUserList方法，来删除所有的用户信息
        }


        /// <summary>
        /// 增加用户信息
        /// </summary>
        /// <param name="user"></param>
        public void SaveUser(User user)
        {
            userList.Add(user); //将用户添加到用户列表中
            //TODO:这里还需要保存到txt文件中，来实现数据的持久化
            //本地数据持久化
            userDataService.SaveUser(user);  //在txt文件里面也保持user信息
        }

        /// <summary>
        /// 更新用户信息
        /// </summary>
        /// <param name="user1"></param>
        /// <param name="user2"></param>
        public void updateUser(User user1, User user2)
        {
            /* 怎么更新用户？ 需要保证id一致
             * 1.把user2的id设置成和user1一样
             * 更新时间修改为当前时间
             * 2.把user1从用户列表中删除掉
             * 3.把user2添加到用户列表中
             
             */
            user2.Id = user1.Id; //把user2的id设置成和user1一样
            user2.UpdateTime = DateTime.Now; //把user2的更新时间设置成当前时间
            userList.Remove(user1); //从用户列表中删除user1
            userList.Add(user2);

        }

        /// <summary>
        /// 通过id来更新用户信息
        /// </summary>
        /// <param name="id"></param>
        /// <param name="user"></param>
        /// <exception cref="NotImplementedException"></exception>
        public bool UpDateUserById(string id, User user)
        {
            ////业务层
            ////1.如果邮箱和手机号重复了，直接修改失败，返回false

            //if(!CheckUtil.CheckEmailRepeat(user.Email) || !CheckUtil.CheckPhoneRepeat(user.Phone))
            //{
            //    return false; //邮箱或手机号重复了，修改失败
            //}

            //userDataService.UpdateUserById(id, user); //调用UserDataFileServiceImpl里面的UpdateUserById方法，来更新用户信息
            //return true;
            return userDataService.UpdateUserById(id,user); //调用userDataFileServiceImpl里面写好的方法

        }

        /// <summary>
        /// 通过id来查找用户
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public User GetUserById(string id)
        {
            //没有被删除的用户信息
            User user = userDataService.GetUserById(id); //调用UserDataFileServiceImpl里面的GetUserById方法

            //对用户对象进行再一层的封装:比如有些属性我不想返回就重新封装一个新对象进行返回
            //AutoMapper 第三方框架返回
            User userBack = new User();
            userBack.UserName = user.UserName;
            userBack.Id = user.Id;
            //userBack.PassWord = user.PassWord;  //加密后的密码就不返回了
            userBack.PassWord = GlobalUser.Password;
            userBack.NickName = user.NickName;
            userBack.Email = user.Email;
            userBack.Phone = user.Phone;




            return userBack;
        }
    }
}
