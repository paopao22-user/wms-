using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace day07_3_WMS系统_Antd_UI.Constants
{
    public class UserConstant
    {
        //常量里面所有字符都大写，单词与单词之间下划线_  来连接
        public const int USER_INPUT_LENGTH = 2;

        public const int USER_COUNT_LENGTH = 5;//用户账户长度

        /// <summary>
        /// 用户数据保存的路径
        /// </summary>
        public const string USER_DB_PATH = "Users/user.txt";

        //用户密码加盐
        public const string SALT = "slbbcpp";

        /// <summary>
        /// 记住我文件的路径
        /// </summary>
        public const string USER_REMEMBER_PATH = "Users\\rememberUser.txt";

        /// <summary>
        /// 记住我 加盐
        /// </summary>
        public const string REMEMBER_SALT = "Rembmberslbbcpp";

        /// <summary>
        /// 用户过期时间
        /// </summary>
        public const int USER_EXPIRATION_TIME = 7;


    }
}
