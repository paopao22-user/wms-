using day07_3_WMS系统_Antd_UI.Model;
using day07_3_WMS系统_Antd_UI.Model.DB;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace day07_3_WMS系统_Antd_UI.Service
{
    public interface ICodeService
    {
        /// <summary>
        /// 发送邮件验证码
        /// </summary>
        /// <param name="toEmail">发送给的邮箱地址</param>
        /// <param name="VerificationCode">验证码</param>
        /// <param name="NickName">匿名</param>
        public void SendVerificationCode(string toEmail, string VerificationCode, string NickName);

        /// <summary>
        /// 生成验证码
        /// </summary>
        /// <returns></returns>
        public Code CreateCode();

        /// <summary>
        /// 生成指定长度的验证码
        /// </summary>
        /// <param name="length"></param>
        /// <returns></returns>
        public Code CreateCode(int length);

        /// <summary>
        /// 检查验证码是否正确
        /// </summary>
        /// <param name="systemCode"></param>
        /// <returns></returns>
        public bool CheckCode(Code systemCode, string userCode);

        /// <summary>
        /// 检查验证码是否过期
        /// </summary>
        /// <param name="code"></param>
        /// <returns></returns>
        public bool CheckCodeExpiration(Code code);

        
    }
}
