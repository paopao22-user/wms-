using MiniExcelLibs.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace day07_3_WMS系统_Antd_UI.Model.ExcelModel
{
    public class MiniExcelDto
    {

        /// <summary>
        /// 用户ID
        /// Excel列：A
        /// </summary>
        [ExcelColumnName("UserId")]
        public string UserId { get; set; }

        /// <summary>
        /// 昵称
        /// Excel列：B
        /// </summary>
        [ExcelColumnName("NickName")]
        public string NickName { get; set; }

        /// <summary>
        /// 用户名
        /// Excel列：C
        /// </summary>
        [ExcelColumnName("UserName")]
        public string UserName { get; set; }

        /// <summary>
        /// 密码
        /// Excel列：D
        /// </summary>
        [ExcelColumnName("PassWord")]
        public string PassWord { get; set; }

        /// <summary>
        /// 邮箱
        /// Excel列：E
        /// </summary>
        [ExcelColumnName("Email")]
        public string Email { get; set; }

        /// <summary>
        /// 手机号
        /// Excel列：F
        /// </summary>
        [ExcelColumnName("Phone")]
        public string Phone { get; set; }

        /// <summary>
        /// 头像路径
        /// Excel列：G
        /// </summary>
        [ExcelColumnName("AvatarPath")]
        public string AvatarPath { get; set; }

        /// <summary>
        /// 是否删除/是否检测
        /// Excel列：H
        /// </summary>
        [ExcelColumnName("IsDetected")]
        public bool IsDetected { get; set; }

        /// <summary>
        /// 创建时间
        /// Excel列：I
        /// </summary>
        [ExcelColumnName("CreateTime")]
        public DateTime? CreateTime { get; set; }

        /// <summary>
        /// 更新时间
        /// Excel列：J
        /// </summary>
        [ExcelColumnName("UpdateTime")]
        public DateTime? UpdateTime { get; set; }
    }
}
