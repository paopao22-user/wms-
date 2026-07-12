using day07_3_WMS系统_Antd_UI.Constants;
using day07_3_WMS系统_Antd_UI.Model;
using day07_3_WMS系统_Antd_UI.Service;
using day07_3_WMS系统_Antd_UI.ThreadLocalDb;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace day07_3_WMS系统_Antd_UI.ServiceImpl
{
    public class ImageFileLoadServiceImpl : IImageFileLoadService
    {

        private IUserDataService userDataService { get; set; }

        //快捷键ctor 构造函数
        public ImageFileLoadServiceImpl()
        {
            //注入
            userDataService = new UserDataFileServiceImpl();
        }

        /// <summary>
        /// 文件上传
        /// </summary>
        /// <param name="fileName">文件路径</param>
        public void UpdateUserAvatarImage(string fileName)
        {

            //Random r = new Random();

            ////a.jpg
            //string newFileName= Path.GetFileName(fileName); //通过路径获取文件名
            //string guid = Guid.NewGuid().ToString();
            //guid.Substring(r.Next(guid.Length));
            //newFileName += DateTime.Now.ToString("yyyy-MM-dd"); //加时间戳,防止a.jpg有多个不唯一
            try
            { //用户id/分类 + 时间戳 + GUID + 后示例；
                string NewFileName = CreateFileName(fileName); //创建文件名字
                                                               //先创建一个用户名的文件夹，存放的该用户的图片
                User user = UserDbContext.GetUser(); //拿到ThreadLocal里面登录的用户信息
                Directory.CreateDirectory(ImageConstant.USER_AVATARFOLDER + "\\" + user.UserName); //创建了用户名的文件夹



                //要上传的文件名字/路径
                string uploadedFileName = Path.Combine(Environment.CurrentDirectory ,ImageConstant.USER_AVATARFOLDER, user.UserName, NewFileName); //要上传的文件名字

                //复制过来
                File.Copy(fileName, uploadedFileName);//第一个参数是原来的路径，第二个参数是目标的路径

                user.AvatarPath = NewFileName;//用户头像的地址

                //上传成功，数据库里面要保存文件的路径
                userDataService.UpdateUserById(user.Id, user); //这里是调用更新用户来直接更新，它里面threadlocal上下文和数据库都保存了一份

                //上下文更新文件的路径

            }

            catch
            {

            }
        }

        /// <summary>
        /// 创建文件名字
        /// </summary>
        /// <returns></returns>
        private string CreateFileName(string fileName)
        {
            //Random r = new Random();

            ////a.jpg
            //string newFileName = Path.GetFileName(fileName); //通过路径获取文件名
            //string guid = Guid.NewGuid().ToString();
            ////guid.Substring(r.Next(guid.Length));
            //newFileName = DateTime.Now.ToString("yyyy-MM-dd") + guid.Substring(r.Next(guid.Length)) + Path.GetExtension(fileName) ; //加时间戳,防止a.jpg有多个不唯一

            //return newFileName;
            ////用户id/分类 + 时间戳 + GUID + 后示例；
            ////先创建一个用户名的文件夹，存放的该用户的图片
            ///


            //要创建的文件名为：文件名 + 时间戳 + GUID + 后缀
            string nameWithoutExtension = Path.GetFileNameWithoutExtension(fileName);//文件名
            string extension = Path.GetExtension(fileName);//后缀

            string time = DateTime.Now.ToString("yyyyMMddHHmmss");//时间戳
            string guid = Guid.NewGuid().ToString("N").Substring(0, 8);//guid

            return $"{nameWithoutExtension}_{time}_{guid}{extension}";
        }

        /// <summary>
        /// 获取图片地址
        /// </summary>
        /// <param name="user"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public string GetUserAvatarImagePath(User user)
        {
            string NewFileName = user.AvatarPath;
            string FilePath = Path.Combine(ImageConstant.USER_AVATARFOLDER, user.UserName, NewFileName);
            return FilePath;
        }
    }
}
