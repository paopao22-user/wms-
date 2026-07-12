using AntdUI;
using day07_3_WMS系统_Antd_UI.Model;
using day07_3_WMS系统_Antd_UI.Model.GlobalInfo;
using day07_3_WMS系统_Antd_UI.Service;
using day07_3_WMS系统_Antd_UI.ServiceImpl;
using day07_3_WMS系统_Antd_UI.Utils;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace day07_3_WMS系统_Antd_UI.Ui.Main
{
    public partial class FrmOpenEdit : Form
    {
        private IUserManagerService userManagerService { get; set; }
        private string? id = null;
        private User exitUser;
        //// 无参 → 新增模式
        public FrmOpenEdit()
        {
            InitializeComponent();
            userManagerService = new UserManagerServiceImpl();//注入
        }

        //// 有参 → 编辑模式
        public FrmOpenEdit(string ID)
        {
            InitializeComponent();
            userManagerService = new UserManagerServiceImpl();//注入
            this.id = ID; // 记住要编辑的是哪个用户

        }

        //窗体加载时做什么：
        private void FrmOpenEdit_Load(object sender, EventArgs e)
        {

            //Text = id.HasValue ? "编辑用户" : "新增用户";

            if (!string.IsNullOrEmpty(id)) // 有 id → 编辑模式
            {
                Text = "编辑用户"; //编辑用户的时候不能修改密码
                txt_PassWord.Enabled = false;// 编辑时不能改密码
                exitUser =  userManagerService.GetUserById(id);// 查出用户信息
                txt_Email.Text = exitUser.Email;// 填到表单
                txt_Phone.Text = exitUser.Phone;
                txt_NickName.Text = exitUser.NickName;
                txt_PassWord.Text = exitUser.PassWord;
            }
            else // 无 id → 新增模式
            {

                Text = "新增用户";
            }
                
            btnSaveEdit.Text = !string.IsNullOrEmpty(id) ? "修改用户" : "保存用户";
            //Size = new Size(480, 440);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        //点"保存/修改"按钮做什么：
        private void btnSaveEdit_Click(object sender, EventArgs e)
        {
            //构建新的用户对象:保存匿名、手机号、邮箱。以及账号和密码需要根据是按照新增或者编辑不同的模式进行讨论。
            User user1 = new User();
            //右边：读取昵称输入框;
            //左边：放进User的NickName属性
            user1.NickName = txt_NickName.Text.Trim(); // 从表单读取
            user1.Phone = txt_Phone.Text.Trim();
            user1.Email = txt_Email.Text.Trim();

            //判断手机号、邮箱是否重复
            if(CheckUtil.CheckPhoneRepeat(user1.Phone) || CheckUtil.CheckEmailRepeat(user1.Email))
            {
                Notification.error(this, "手机号或者邮箱重复请重试", "null");
            }

            //新增模式以及编辑模式需要分开讨论，因为新增需要添加账号

            //编辑用户无法修改密码，只有新增用户的时候才能修改密码
            if (string.IsNullOrEmpty(id)) // 无 id → 新增模式
            {
                //这种是无id的情况，新增模式，需要账号和密码
                //创建账号
                user1.UserName = userCountUtil.CreateUserCount();

                //保存用户 编辑用户：密码是明文
                user1.PassWord = MD5Util.GetMD5(txt_PassWord.Text.Trim()); //添加数据
                //保存用户信息：这里的user信息有前面的匿名、手机号、邮箱。以及这里的账号和密码
                userManagerService.SaveUser(user1);
                //提示成功
                Notification.success(this, "添加数据成功", "已更新");
                //关闭弹窗
                this.Close();
            }
            else  // 有 id → 编辑模式
            {
                //这种是有id的情况是编辑模式：需要重新临时一个对象User来接收，因为里面的内容有修改。这里还需要更新时间，不需要密码因为不改密码没权限
                exitUser.NickName = user1.NickName;
                exitUser.Phone = user1.Phone;
                exitUser.Email = user1.Email;
                exitUser.UpdateTime = DateTime.Now;
                //user1.PassWord = txt_PassWord.Text.Trim();
                //更新用户信息
                userManagerService.UpDateUser(id, exitUser);//修改
                //修改数据
                Notification.success(this, "修改数据成功", "已更新");
                this.Close();
            }

            //if (localUserSystemService.UpDateUserById(GlobalUser.Id, user1)) //
            //{
            //    AntdUI.Notification.success(this, "保存成功", "管理员资料已保存到当前页面。", AntdUI.TAlignFrom.TR);
            //    SetProfileEditorVisible(false);
            //}
            //else
            //{
            //    AntdUI.Notification.error(this, "保存失败", "手机号或者邮箱重复。", AntdUI.TAlignFrom.TR);
            //}
        }
    }
}
