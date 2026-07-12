using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace day07_3_WMS系统_Antd_UI.Model.ExcelModel
{
    public class UserExcelDto
    {

        /// <summary>
        /// 用户ID
        /// Excel列：A
        /// </summary>
        
        public string UserId { get; set; }

        /// <summary>
        /// 昵称
        /// Excel列：B
        /// </summary>
        
        public string NickName { get; set; }

        /// <summary>
        /// 用户名
        /// Excel列：C
        /// </summary>
        
        public string UserName { get; set; }

        /// <summary>
        /// 密码
        /// Excel列：D
        /// </summary>
        
        public string PassWord { get; set; }

        /// <summary>
        /// 邮箱
        /// Excel列：E
        /// </summary>
        
        public string Email { get; set; }

        /// <summary>
        /// 手机号
        /// Excel列：F
        /// </summary>
       
        public string Phone { get; set; }

        /// <summary>
        /// 头像路径
        /// Excel列：G
        /// </summary>
        
        public string AvatarPath { get; set; }

        /// <summary>
        /// 是否删除/是否检测，根据你的业务含义决定
        /// Excel列：H
        /// </summary>
        
        public bool IsDetected { get; set; }

        /// <summary>
        /// 创建时间
        /// Excel列：I
        /// </summary>
        
        public DateTime? CreateTime { get; set; }

        /// <summary>
        /// 更新时间
        /// Excel列：J
        /// </summary>
        
        public DateTime? UpdateTime { get; set; }
    }
}
