using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace day07_3_WMS系统_Antd_UI.Enum
{
    public enum ExceptionEnum
    {
        发送验证码失败 = 1001,
        注册失败 = 1002,
        登录失败 = 1003,
        验证码过期 = 1004,
        验证码错误 = 1005,
        用户不存在 = 1006,
        密码错误 = 1007,
        权限不足 = 1008,
        数据库连接失败 = 1009,
        数据库操作失败 = 1010,
        文件上传失败 = 1011,
        文件下载失败 = 1012,
        网络异常 = 1013,
        未知错误 = 1014
    }
}
