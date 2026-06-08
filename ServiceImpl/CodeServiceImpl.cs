using day07_3_WMS系统_Antd_UI.Constants;
using day07_3_WMS系统_Antd_UI.Model.DB;
using day07_3_WMS系统_Antd_UI.Service;
using day07_3_WMS系统_Antd_UI.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Tab;

namespace day07_3_WMS系统_Antd_UI.ServiceImpl
{
    public class CodeServiceImpl : ICodeService
    {
        /// <summary>
        /// 发送邮件验证码
        /// </summary>
        /// <param name="toEmail">发送给的邮箱地址</param>
        /// <param name="VerificationCode">验证码</param>
        /// <param name="NickName">昵称</param>
        public void SendVerificationCode(string toEmail, string VerificationCode, string NickName)
        {
            try
            {
                //封装邮件收发人、标题、正文内容, 用对象初始化器来初始化
                //对象初始化器本质是new一个对象，然后给对象的属性赋值，最后返回这个对象
                MailMessage mailMessage = new MailMessage()
                {
                    //发件人地址
                    From = new MailAddress(CodeConstant.FROM_EMAIL), //From这个属性类型是MailAddress类型，MailAddress类有一个构造函数，
                                                                     //参数是一个字符串类型的邮箱地址。构造函数需要new一个对象
                                                                     //这句代码是把 "xxx@qq.com" 这个字符串包装成一个 MailAddress 邮箱地址对象。
                    //邮件标题
                    Subject = "验证码邮件",
                    //IsBodyHtml ：邮件正文是否是HTML格式的字符串，默认为false, 可用ai来生成一个HTML格式的邮件正文
                    IsBodyHtml = true,
                    //邮件正文
                    Body = InitBody(NickName, VerificationCode)


                };

                //发给谁
                mailMessage.To.Add(toEmail);


                //创建SmtpClient对象，设置SMTP服务器地址和端口号.  发送邮件的客户端
                //传参数，第一个参数：SMTP服务器地址 host  第二个参数：SMTP服务器端口号 port
                SmtpClient smtpClient = new SmtpClient(CodeConstant.SMTP_SERVER, CodeConstant.SMTP_PORT);

                smtpClient.EnableSsl = true; //启用SSL加密连接
                                             //身份凭证  设置发件人邮箱和授权码  发送邮件的客户端需要提供身份凭证才能成功发送邮件
                smtpClient.Credentials = new System.Net.NetworkCredential(CodeConstant.FROM_EMAIL, CodeConstant.FROM_PASSWORD); //设置发件人邮箱和授权码
                                                                                                                                // 发送邮件
                smtpClient.Send(mailMessage);
                Console.WriteLine("邮件发送成功");
                //保存验证码
                MyLog<CodeServiceImpl>.LogDebug($"发送验证码成功，验证码：{VerificationCode}，发送给：{toEmail}");
            }
            //自定义异常类  继承Exception类
            /*
             
             */
            catch 
            { 
                //加入日志
                MyLog<CodeServiceImpl>.LogError("发送验证码失败");
                throw new MyException.MyException(Enum.ExceptionEnum.发送验证码失败); //抛出一个自定义异常，异常类型是发送验证码失败
            }
            

        }

        public string InitBody(string NickName, string VerificationCode) 
        {
            return $@"
            <!DOCTYPE html>
            <html>
            <head>
                <meta charset='UTF-8'>
            </head>
            <body style='margin:0; padding:0; background-color:#f5f7fa; font-family:Microsoft YaHei, Arial, sans-serif;'>
                <div style='max-width:600px; margin:30px auto; background-color:#ffffff; border-radius:8px; padding:30px; border:1px solid #e5e7eb;'>
                    <h2 style='margin:0 0 20px; color:#111827;'>验证码邮件</h2>

                    <p style='font-size:16px; color:#374151; line-height:1.8;'>
                        尊敬的 <strong>{NickName}</strong>，您好：
                    </p>

                    <p style='font-size:16px; color:#374151; line-height:1.8;'>
                        您正在进行邮箱验证，本次验证码为：
                    </p>

                    <div style='margin:24px 0; padding:18px; background-color:#f3f4f6; border-radius:6px; text-align:center;'>
                        <span style='font-size:32px; font-weight:bold; letter-spacing:6px; color:#2563eb;'>
                            {VerificationCode}
                        </span>
                    </div>

                    <p style='font-size:14px; color:#6b7280; line-height:1.8;'>
                        验证码仅用于本次操作，请勿泄露给他人。如果不是您本人操作，请忽略此邮件。
                    </p>

                    <p style='margin-top:30px; font-size:14px; color:#9ca3af;'>
                        WMS系统
                    </p>
                </div>
            </body>
            </html>";
        }
        public bool CheckCode(Code systemCode, string userCode)
        {
            
            if(userCode.ToUpper() == systemCode.NewCode.ToUpper() ) 
            {
                return true;
            }
            return false;
        }

        public bool CheckCodeExpiration(Code code)
        {
            if (code.Expiration > DateTime.Now)
            {
                return true;
            }
            return false;
        }

        public Code CreateCode()
        {
            return CreateCode(CodeConstant.CODE_LENGTH);
        }

        public Code CreateCode(int length)
        {
            //todo 验证码过期时间
            //code: 带空格的验证码  不带空格的验证码   过期时间
            // string code = null;
            Code code = new Code();
            Random r = new Random();
            for (int i = 0; i < length; i++)
            {
                int number = r.Next(CodeConstant.CODE_SOURCE.Length);
                code.OldCode += CodeConstant.CODE_SOURCE[number] + " ";
                code.NewCode += CodeConstant.CODE_SOURCE[number];
            }

            //过期时间
            //23:16   
            //21：15+1   22:15
            code.Expiration = DateTime.Now.AddMinutes(CodeConstant.CODE_EXPIRATION_Time);

            return code;
        }

        
    }
}
