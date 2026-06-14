using day07_3_WMS系统_Antd_UI.Model;
using day07_3_WMS系统_Antd_UI.Model.DB;
using day07_3_WMS系统_Antd_UI.Model.GlobalInfo;
using day07_3_WMS系统_Antd_UI.Service;
using day07_3_WMS系统_Antd_UI.Utils;
using Microsoft.VisualBasic.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace day07_3_WMS系统_Antd_UI.ServiceImpl
{
    public class UserServiceImpl : IUserService
    {
        //UserDb是一个实体类，我们应该用一个服务去操作这个实体类
        //UserDb 是仓库。
        //UserServiceImpl 是仓库管理员。
        //FrmLogin 是前台。
        //我们在UserServiceImpl里去操作UserDb这个仓库，来实现登录和注册的功能
        /*
         不要让外面直接碰 UserDb。
        外面只调用 UserService。
        UserService 负责决定怎么查、怎么改、怎么校验。
        */
        //private UserDb userDb;

        /// <summary>
        /// 注入本地用户系统服务接口，来操作用户数据
        /// </summary>
        private ILocalUserSystemService localUserSystemService;
        //private MyLog<UserServiceImpl> myLog;

        public UserServiceImpl()
        {
            localUserSystemService = new LocalUserSystemServiceImpl(); //实例化一个本地用户系统服务对象，来操作用户数据
             //myLog = new MyLog<UserServiceImpl>(); //实例化一个日志对象，来记录用户注册时的日志信息
        }


        /// <summary>
        /// 登录方法，接收用户名和密码，返回一个布尔值表示登录是否成功
        /// </summary>
        /// <param name="userName"></param>
        /// <param name="pwd"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public bool Login(User user) //这里进行用User user来接收
        {
            if(user == null)
            {
                return false;
            }

            //// 模拟登录逻辑，实际应用中应该连接数据库验证用户信息
            //if (user.UserName == "admin" && user.PassWord == "123456") //只有账号与密码对上时才登录成功
            //{
            //    return true;
            //}

            //存储没有加密的密码到全局变量里，供其他窗体使用
            GlobalUser.Password = user.PassWord;
            //对密码进行MD5加密
            user.PassWord = MD5Util.GetMD5(user.PassWord); //对密码进行MD5加密，来保护用户的隐私安全

            foreach (var item in localUserSystemService.GetAllLocalUser()) //调用本地用户系统服务的获取所有用户方法来获取用户数据
            {
                if (item.UserName == user.UserName && item.PassWord == user.PassWord) //如果输入的用户名和密码与某个用户的数据匹配，则登录成功
                {
                    //登录成功后，我们可以将用户id存储在全局变量里，供其他窗体使用
                    GlobalUser.Id = item.Id; //将用户id存储在全局变量里，供其他窗体使用

                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// 注册方法，接收一个User对象，返回一个布尔值表示注册是否成功
        /// </summary>
        /// <param name="user"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public bool Register(User user)
        {
            
            // 判断用户输入的内容是否为空，如果为空直接注册失败
            if (user == null ||
                !CheckUtil.CheckUserInput(user.NickName, 1) ||
                !CheckUtil.CheckUserInput(user.PassWord, 6) ||
                !CheckUtil.IsEmail(user.Email) ||
                !CheckUtil.IsPhone(user.Phone))
            {
                return false;
            }

            // 判断手机号是否存在，如果存在直接注册失败

            foreach(var item in localUserSystemService.GetAllLocalUser())
            {
                if (item.Phone == user.Phone)
                {
                    //手机号重复，我们可以打印日志
                    MyLog<UserServiceImpl>.LogError("手机号重复，注册失败");
                    return false;
                }
                
            }

            //对密码进行MD5加密
            user.PassWord = MD5Util.GetMD5(user.PassWord); //对密码进行MD5加密，来保护用户的隐私安全



            //TODO: 存储数据到txt文件里
            localUserSystemService.SaveUser(user); //调用本地用户系统服务的保存用户方法来保存用户数据
            //这里用到SaveUser方法不仅可以保存用户数据，还可以保存到txt文件里面

            //如果输入合法，模拟注册成功，实际应用中应该连接数据库保存用户信息
            return true;
        }
    }
}
