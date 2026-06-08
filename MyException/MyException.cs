using day07_3_WMS系统_Antd_UI.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace day07_3_WMS系统_Antd_UI.MyException
{
    public class MyException : ApplicationException
    {
        public int Code { get; set; }
        public string Msg { get; set; }
        public MyException() : base("应用程序错误")
        {
            Code = 200; //Code 是状态码，Msg 是状态码对应的消息
            Msg = "应用程序错误";

        }

        public MyException(ExceptionEnum message) : base(message.ToString())
        {
            Code = (int)message;
            Msg = message.ToString();
        }

        public MyException(string message, Exception innerException) : base(message, innerException)
        {
            Code = 500;
            Msg = message;
        }
    }
}
