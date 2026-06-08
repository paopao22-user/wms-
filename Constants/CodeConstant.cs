using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace day07_3_WMS系统_Antd_UI.Constants
{
    public class CodeConstant
    {
        // 发送
        // 授权码：请不要写死在代码里
        // QQ邮箱SMTP服务器配置
        public const string SMTP_SERVER = "smtp.qq.com";
        public const int SMTP_PORT = 587; // 或使用465端口(SSL)
        public const string FROM_EMAIL = "1084057133@qq.com";
        public const string FROM_PASSWORD = "bjtdzvpcmvjpjdig"; // QQ邮箱授权码


        public const int CODE_LENGTH = 4; // 验证码长度
        public const string CODE_SOURCE = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789"; // 验证码字符来源
        public const int CODE_EXPIRATION_Time = 5; // 验证码过期时间，单位为秒
    }
}
