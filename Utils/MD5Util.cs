using day07_3_WMS系统_Antd_UI.Constants;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace day07_3_WMS系统_Antd_UI.Utils
{
    public class MD5Util
    {
        public static string GetMD5(string pwd)
        {
            //密码加盐
            pwd += UserConstant.SALT; //密码加盐

            //1.创建MD5对象  它是抽象类创建方式
           MD5 md5 = MD5.Create();

            //2.将字符串转换成字节数组
            byte[] bytes =  Encoding.UTF8.GetBytes(pwd);

            //3.加密得到byte[] 数组
           byte[] newbuffer =  md5.ComputeHash(bytes);

            //4. 将byte[] 转换为string字符串.注意newbuffer是二进制的数据流，不能使用Encoding.Utf8来转换
            StringBuilder sb = new StringBuilder();
            for(int i = 0; i < newbuffer.Length; i++)
            {
                sb.Append(newbuffer[i].ToString("x2"));
            }
            return sb.ToString();
        }
    }
}
