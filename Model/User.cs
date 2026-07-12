using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace day07_3_WMS系统_Antd_UI.Model
{
    // 用户模型层，用来表示用户的基本信息，可以根据需要添加属性，如用户名、密码、邮箱等
    public class User : BaseEntity
    {

        /// <summary>
        /// 账号
        /// </summary>
        public string UserName { get; set; }


        /// <summary>
        /// 密码
        /// </summary>
        public string PassWord { get; set; }


        /// <summary>
        /// 邮箱
        /// </summary>
        public string Email { get; set; }


        /// <summary>
        /// 手机号
        /// </summary>
        public string Phone { get; set; }


        /// <summary>
        /// 匿名
        /// </summary>
        public string NickName { get; set; }

        /// <summary>
        /// 多个角色信息
        /// </summary>
        //public List<Role> Roles { get; set; } = new List<Role>();


        /// <summary>
        /// 存头像相对路径  示例：/images/avatar/1.jpg
        /// </summary>
        public string AvatarPath { get; set; } //头像路径



        //重写ToString方法，方便输出用户信息
        public override string ToString()
        {
            return $"{NickName} \t {UserName} \t {PassWord} \t {Email} \t {Phone} \t {IsDetected}";
        }

        public string ViewId { get; set; }

        public string DisPlayInfo
        {
            get
            {
                //int id = Convert.ToInt32(ViewId);
                //ViewId = id++.ToString();
                return $"{ViewId} {NickName} \t {UserName} \t {PassWord} \t {Email} \t {Phone} ";
            }
        }


    }
}
