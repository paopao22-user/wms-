using AntdUI;
using day07_3_WMS系统_Antd_UI.Model;
using day07_3_WMS系统_Antd_UI.Service;
using day07_3_WMS系统_Antd_UI.ThreadLocalDb;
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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace day07_3_WMS系统_Antd_UI.Ui.Main
{
    public partial class FrmRegister : AntdUI.Window
    {
        private System.Windows.Forms.Timer? _countdownTimer; // 定义一个倒计时器，用于验证码发送后的防刷机制

        public IUserService userService { get; set; } // 面向接口编程，定义一个用户服务接口
        public FrmRegister()
        {
            InitializeComponent();
        }

        /// <summary>
        /// 退出注册界面
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btn_exit_Click(object sender, EventArgs e)
        {
            RegisterClose(); // 调用 RegisterClose 方法，记录剩余时间到 ThreadLocal 中
            this.Close();
        }

        /// <summary>
        /// 返回登录界面
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btn_tologin_Click(object sender, EventArgs e)
        {
            RegisterClose(); // 调用 RegisterClose 方法，记录剩余时间到 ThreadLocal 中
            Close(); // 关闭当前注册界面
        }

        void RegisterClose()
        {
            try
            {
                string[] timeout = this.btn_code.Text.Split(['剩', '余', 's'], StringSplitOptions.RemoveEmptyEntries); //分割获取剩余时间
                int leavetime = int.Parse(timeout[0]); //把数组里的第一个数转为int类型，拿到数据
                CodeThreadLocal.SetCodeDB(leavetime);//把这个剩余时间放到ThreadLocal里，等下次打开注册界面的时候就可以继续倒计时了}
            }
            catch
            {

            }
        }

        /// <summary>
        /// 注册按钮点击事件，调用用户服务的注册方法进行注册
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private async void btn_register_Click(object sender, EventArgs e)
        {
            User user = new User();
            user.NickName = txt_NickName.Text.Trim();
            user.PassWord = txt_PassWord.Text.Trim();
            string PwdConfirm = txt_PwdConfirm.Text.Trim();
            user.Email = txt_Email.Text.Trim();
            user.Phone = txt_Phone.Text.Trim();
            string VerifyCode = txt_VerifyCode.Text.Trim();


            //输入验证码
            //注册之前校验验证码


            // 调用用户服务的注册方法进行注册  Digher.ValidateRegisterForm,校验你有没有输入
            var (valid, msg) = Digher.ValidateRegisterForm(user.NickName, user.Phone, user.PassWord, PwdConfirm, VerifyCode, user.Email);
            if (!valid) //如果校验不通过，提示用户输入有误，并返回
            {
                Notification.warn(this, "提示", msg, TAlignFrom.TR);
                //await Digher.ShakeControl(pnlCard);
                return;
            }

            //开始注册模式，显示注册中...的状态，调用用户服务的注册方法进行注册，注册完成后根据结果提示用户注册成功还是失败
            btn_register.Loading = true;
            btn_register.Text = "注册中...";

            var (success, resultMsg) = (false, "注册失败,手机号重复了");

            //判断验证码是否正确
            if(code == null) //判断验证码是否为空
            {
                Notification.error(this, "验证码为空，请重新输入", resultMsg, TAlignFrom.TR);
                return;
            }
            if (!codeService.CheckCode(code, txt_VerifyCode.Text.Trim())) //判断生成的验证码与输入的验证码是否相等
            {
                Notification.error(this, "验证码输入有误，请重新输入", resultMsg, TAlignFrom.TR);
                return;
            }
            if (!codeService.CheckCodeExpiration(code)) //判断验证码是否过期
            {
                Notification.error(this, "验证码过期，请重新发送", resultMsg, TAlignFrom.TR);
                return;
            }

            //生成的用户账户存入UserName里面
            user.UserName = userCountUtil.CreateUserCount();


            //调用用户服务的注册方法进行注册
            if (userService.Register(user))
            {
                success = true;


                resultMsg = "注册成功,请返回登录界面登录";

            }

            //注册完成后根据结果提示用户注册成功还是失败
            btn_register.Loading = false;
            btn_register.Text = "注  册";

            if (success)
            {
                Notification.success(this, "注册成功", resultMsg, TAlignFrom.TR);
                //TODO 输出返回的账号给它
                //注册成功之后，返回系统生成的账号
                MessageBox.Show($"注册成功，您当前的账号为{user.UserName}");
                //生成日志
                MyLog<FrmRegister>.LogDebug($"注册成功，您当前的账号为{user.UserName}");


                await Task.Delay(1500); // 等待1.5秒后自动关闭注册界面
                Close();
            }
            else
            {
                Notification.error(this, "注册失败,手机号重复", resultMsg, TAlignFrom.TR);
                //await Digher.ShakeControl(pnlCard);
                this.txt_Phone.Clear(); //清空手机号输入框，提示用户重新输入
            }

        }

        /// <summary>
        /// 监听文本是否输入
        /// </summary>
        private void WatchText()
        {
            string NickName = txt_NickName.Text.Trim();
            string Phone = txt_Phone.Text.Trim();
            string PassWord = txt_PassWord.Text.Trim();
            string Email = txt_Email.Text.Trim();
            string VerifyCode = txt_VerifyCode.Text.Trim();
            string ConfirmPwd = txt_PwdConfirm.Text.Trim();

            if (CheckUtil.IsEmail(Email) &&
                CheckUtil.IsPhone(Phone) &&
                CheckUtil.CheckUserInput(NickName, 1) &&
                CheckUtil.CheckUserInput(PassWord, 6) &&
                PassWord == ConfirmPwd &&
                CheckUtil.CheckUserInput(ConfirmPwd, 6) &&
                CheckUtil.CheckUserInput(VerifyCode, 4)) 

            {
                this.btn_register.Enabled = true;
            }

            else
            {
                this.btn_register.Enabled = false;

            }

        }


        private ICodeService codeService {  get; set; } // 面向接口编程，定义一个验证码服务接口
        private MyLog<FrmRegister> myLog { get; set; }

        private void FrmRegister_Load(object sender, EventArgs e)
        {
            if (CodeThreadLocal.GetCodeDB() > 0)
            {
                _countdownTimer?.Stop();//如果 _countdownTimer 不为 null，就停止这个计时器。如果 _countdownTimer 是 null，就什么也不做。
                                        //Dispose() 的作用是：销毁这个旧计时器，不再让它占资源
                _countdownTimer?.Dispose();//如果 _countdownTimer 不为 null，就释放它占用的资源。如果是 null，就跳过。
                                           //重新创建一个新的倒计时器，倒计时时间是 60 秒，控制的按钮是 btn_code，然后把这个新计时器保存到 _countdownTimer 变量里
                _countdownTimer = Digher.CreateCountdownTimer(CodeThreadLocal.GetCodeDB(), btn_code);
            }

            WatchText();
            //注入用户服务的实现类
            userService = new ServiceImpl.UserServiceImpl();
            //注入验证码服务的实现类
            codeService = new ServiceImpl.CodeServiceImpl();
            //注入日志服务的实现类
            myLog = new MyLog<FrmRegister>();

            this.btn_code.Enabled = false; //默认发送验证码按钮不可用，只有当用户输入了合法的邮箱后才启用
        }

        private Model.DB.Code code { get; set; } //验证码，这里提取成为全局变量

        /// <summary>
        /// 发送验证码按钮点击事件，调用验证码服务的发送验证码方法进行发送，并启动倒计时器
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btn_code_Click(object sender, EventArgs e)
        {
            //收邮件的地址
            string userEmail = txt_Email.Text.Trim();
            //生成验证码
            code = codeService.CreateCode();
            string nickname = txt_NickName.Text.Trim();

            //邮箱发送之前需要校验:检查用户的输入是否合法，邮箱格式是否正确，邮箱是否重复
            if (!CheckUtil.CheckUserInput(userEmail))
            {
                //MessageBox.Show("请输入邮箱后重试");
                Notification.error(this, "注册失败", "请输入邮箱后重试", TAlignFrom.TR);
                MyLog<FrmRegister>.LogDebug("请输入邮箱后重试");
                return;
            }

            if(!CheckUtil.IsEmail(userEmail))
            {
                //MessageBox.Show("请输入正确的邮箱");
                Notification.error(this, "注册失败", "请输入正确的邮箱后重试", TAlignFrom.TR);
                MyLog<FrmRegister>.LogDebug("请输入正确的邮箱  ");
                return;
            }

            if (!CheckUtil.CheckEmailRepeat(nickname))
            {
                //MessageBox.Show("邮箱重复!!!请重新输入邮箱");
                Notification.error(this, "注册失败", "邮箱重复!!!请重新输入邮箱", TAlignFrom.TR);
                MyLog<FrmRegister>.LogDebug("邮箱重复!!!请重新输入邮箱");
                return;
            }

           


            //发送验证码
            codeService.SendVerificationCode(userEmail, code.OldCode, nickname);
            //用日志记录验证码
            MyLog<FrmRegister>.LogDebug("验证码发送成功:" + code.OldCode);

            //验证码还需要防刷，验证码60s之后才能进行下一次发送，防刷机制
            var(succcess, msg) = (true, "验证码发送成功,请注意查收邮件"); //这个是自定义的，为了使用下面的Notification提示框，
                                                            //模拟了一个发送验证码的结果，实际应该根据codeService.SendVerificationCode的结果来判断



            //var (success, msg) = Digher.SendVerificationCode(Toemail);
            //if (!success)
            //{
            //    Notification.warn(this, "提示", msg, TAlignFrom.TR);
            //    txt_Email.Focus();
            //    return;
            //}

            //TODO
            //1.验证码发送之后，重新来到注册页面，继续记录上次的倒计时(没有关闭当前的程序前提下) 这种情况下没有关闭当前的程序，只是关闭了注册页面窗体
            //2.如果关闭了当前的程序，就不要重新计时了，去判断验证码是否过期了，过期了就重新发送验证码，没过期就弹出弹框，让它去查看邮箱

            Notification.success(this, "验证码已发送", msg, TAlignFrom.TR);

            //需要先stop，如果之前的_countdownTimer还在运行的话，先停止它，避免重复创建多个计时器
            _countdownTimer?.Stop();//如果 _countdownTimer 不为 null，就停止这个计时器。如果 _countdownTimer 是 null，就什么也不做。
            //Dispose() 的作用是：销毁这个旧计时器，不再让它占资源
            _countdownTimer?.Dispose();//如果 _countdownTimer 不为 null，就释放它占用的资源。如果是 null，就跳过。
            //重新创建一个新的倒计时器，倒计时时间是 60 秒，控制的按钮是 btn_code，然后把这个新计时器保存到 _countdownTimer 变量里
            _countdownTimer = Digher.CreateCountdownTimer(60,btn_code);
        }

        private void txt_NickName_TextChanged(object sender, EventArgs e)
        {
            WatchText();
        }

        private void txt_Phone_TextChanged(object sender, EventArgs e)
        {
            WatchText();
        }

        private void txt_PassWord_TextChanged(object sender, EventArgs e)
        {
            WatchText();
        }

        private void txt_PwdConfirm_TextChanged(object sender, EventArgs e)
        {
            WatchText();
        }

        private void txt_Email_TextChanged(object sender, EventArgs e)
        {
            WatchText();
            //当用户输入了合法的邮箱后启用发送验证码按钮，否则禁用发送验证码按钮
            if (CheckUtil.IsEmail(txt_Email.Text))
            {
                this.btn_code.Enabled = true; //当用户输入了合法的邮箱后启用发送验证码按钮

            }
            else
            {
                this.btn_code.Enabled = false; //当用户输入的邮箱不合法时禁用发送验证码按钮
            }
        }

        private void txt_VerifyCode_TextChanged(object sender, EventArgs e)
        {
            WatchText();
        }
    }
}
