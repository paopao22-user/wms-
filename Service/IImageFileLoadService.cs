using day07_3_WMS系统_Antd_UI.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace day07_3_WMS系统_Antd_UI.Service
{
    /// <summary>
    /// 图片上传服务接口
    /// </summary>
    public interface IImageFileLoadService
    {
        


        /// <summary>
        /// 上传图片方法
        /// </summary>
        public void UpdateUserAvatarImage(string fileName);

        /// <summary>
        /// 获取图片地址
        /// </summary>
        /// <param name="user"></param>
        /// <returns></returns>
        public string GetUserAvatarImagePath(User user );



    }
}
