using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace day07_3_WMS系统_Antd_UI.Constants
{
    /// <summary>
    /// 图片常量
    /// </summary>
    public class ImageConstant
    {
        //头像存储子目录名(相对于程序运行目录)
        public const string USER_AVATARFOLDER = "avatars\\UserImages";


        //允许上图的图片后缀(小写)
        public static readonly string[] ALLOWED_EXTENSIONS = { ".jpg", ".jpeg", ".png", ".bmp", ".gif" };

        //最大文件大小(2MB)
        public const long MAX_FILE_SIZE_BYTES = 2 * 1024 * 1024;


    }
}
