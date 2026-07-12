using AntdUI;
using day07_3_WMS系统_Antd_UI.Model;
using day07_3_WMS系统_Antd_UI.Model.GlobalInfo;
using day07_3_WMS系统_Antd_UI.Service;
using day07_3_WMS系统_Antd_UI.ServiceImpl;
using day07_3_WMS系统_Antd_UI.ThreadLocalDb;
using day07_3_WMS系统_Antd_UI.Ui.Main;
using day07_3_WMS系统_Antd_UI.Utils;

namespace day07_3_WMS系统_Antd_UI
{
    public partial class FrmLogin : AntdUI.Window
    {
        private  IUserService _userService { get; set; } //面向接口编程，定义一个用户服务接口

        /// <summary>
        /// 用户数据服务接口
        /// </summary>
        private IUserDataService _userDataService { get; set; }
        public FrmLogin()
        {
            InitializeComponent();
            _userService = new UserServiceImpl(); // 面向接口编程，创建一个用户服务对象
        }

        private void lbl_Title_TextChanged(object sender, EventArgs e)
        {

        }

        private void FrmLogin_Load(object sender, EventArgs e)
        {

            _userService = new UserServiceImpl(); // 面向接口编程，创建一个用户服务对象
            //下面两行可以省略了，因为new UserServiceImpl的时候构造函数又new LocalUserSystemServiceImpl,它又new UserDataFileServiceImpl,层层调用
            //_userDataService = new UserDataFileServiceImpl(); // 注入
            //_userDataService.GetUsersList();  //返回拿到的用户信息

            // 让用户名文本框默认获取焦距
            txt_UserName.Focus();

            User remUser =  _userService.GetRememberUser();
            if (remUser == null)
            {
                return;
            }


            if(remUser != null)
            {

                //开始登入中  开始加载模式
                btn_Login.Loading = true;
                btn_Login.Text = "登录中...";
                btn_Login.Enabled = false; //登录按钮不可用得状态

               
                var (success, resultMsg) = (false, "登录失败，用户名或密码错误"); //先赋值，默认登录失败

                //_userService = new UserServiceImpl(); //面向接口编程，创建一个用户服务对象
                if (_userService.Login(remUser))
                {
                    success = true;
                    resultMsg = "登录成功，欢迎回来";
                }

                //加载模式取消， 因为已经登录成功了
                btn_Login.Loading = false; //加载取消
                btn_Login.Enabled = true; //登录键可用了
                btn_Login.Text = "登  录";

                if (success)
                {
                    Notification.success(this, "登录成功", resultMsg, TAlignFrom.TR); //
                    MessageBox.Show("登录成功");
                    MyLog<FrmLogin>.LogWarn($"{remUser.UserName}登录成功！");
      
                    Thread.Sleep(2000); 
                    //修改当前窗体的状态，一旦窗体的状态被改变了，show就执行完成了
                    this.DialogResult = DialogResult.OK; //设置窗体的DialogResult属性为OK，表示登录成功了

                }
                else
                {
                    Notification.error(this, "登录失败", resultMsg, TAlignFrom.TR); //登录失败
                    MyLog<FrmLogin>.LogWarn($"{remUser.UserName}登录失败！");
                    this.txt_PassWord.Clear();//登录失败后清空密码输入框
                    
                }
            }

            
            // 窗体加载之前，登录按钮是无法点击的 ;只有账号、密码都输入了内容，且长度符合要求，登录按钮才能起作用
            this.btn_Login.Enabled = false;
        }


        /// <summary>
        /// 检查用户输入是否合法(用户名与密码不能为空),需要保证长度加一个参数length
        /// </summary>
        /// <param name="str"></param>
        /// <returns></returns>
        private bool CheckUserInput(string str, int length = 5)
        {
            if (string.IsNullOrEmpty(str) || str.Length < length)
            {
                return false;
            }
            return true;
        }

        private void txt_UserName_TextChanged(object sender, EventArgs e)
        {
            //获取用户名和密码输入框的内容
            //User user = new User(); //创建一个用户对象
            //user.UserName  = txt_UserName.Text.Trim();
            //user.PassWord = txt_PassWord.Text.Trim();
            string username = txt_UserName.Text.Trim();
            string pwd = txt_PassWord.Text.Trim();
            if (!CheckUtil.CheckUserInput(username, 2) || !CheckUtil.CheckUserInput(pwd, 6))
            {
                this.btn_Login.Enabled = false; //新加的，TextChanged值改变如果为假需要重新设置为false
                return;
            }
            //如果用户名与密码都不为空,则启动btn_Login.Enable
            this.btn_Login.Enabled = true;
        }

        private void txt_PassWord_TextChanged(object sender, EventArgs e)
        {
            //获取用户名和密码输入框的内容
            //User user = new User(); //创建一个用户对象
            //user.UserName = txt_UserName.Text.Trim();
            //user.PassWord = txt_PassWord.Text.Trim();
            string username = txt_UserName.Text.Trim();
            string pwd = txt_PassWord.Text.Trim();
            if (!CheckUtil.CheckUserInput(username, 2) || !CheckUtil.CheckUserInput(pwd, 6))
            {
                this.btn_Login.Enabled = false; //新加的，TextChanged值改变如果为假需要重新设置为false
                return;
            }
            //如果用户名与密码都不为空,则启动btn_Login.Enable
            this.btn_Login.Enabled = true;
        }

        private void btn_Exit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        /// <summary>
        /// 登录方法  如果勾选了记住我，要把数据保存到rememberme.txt文件里，  如果没勾选不需要做 查询账号是否可以登录 Frmload
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private async void btn_Login_Click(object sender, EventArgs e)
        {
            //1.获取用户名和密码输入框的内容
            User user = new User(); //创建一个用户对象
    
            user.UserName = txt_UserName.Text.Trim();
            user.PassWord = txt_PassWord.Text.Trim();   
            //string username = txt_UserName.Text.Trim();
            //string password = txt_PassWord.Text.Trim();

            //提示框组件校验账号和密码
            var (valid, msg) = Digher.ValidateLoginForm(user.UserName, user.PassWord); //返回一个元组，包含一个bool值和一个string值
            if (!valid) //校验失败
            {
                Notification.warn(this, "提示", msg, TAlignFrom.TR);
                return;
            }

            //开始登入中  开始加载模式
            btn_Login.Loading = true;
            btn_Login.Text = "登录中...";
            btn_Login.Enabled = false; //登录按钮不可用得状态

            //var (success, resultMsg) = await Digher.LoginAsync(username, password);
            //自己去写登录


            //项目分层：为什么进行分层：1.职责单一 2.便于维护 3.可测试 4.解耦  为了项目更好的维护和迭代
            //面向接口编程
            //为什么不采用分类库的模式呢？ 当前项目是小项目，用类库反而搞复杂了，用面向服务接口编程； 如果是中等项目，采用三层架构；大型项目采用仓储架构(DDD和微服务)
            //1.业务逻辑层： 服务层：放的是所有要实现的接口服务，给ui层进行调用  命名：业务逻辑 + service ,专业点 I + 业务逻辑 + service
            //2.业务逻辑的实现层：业务逻辑的具体实现，命名：业务逻辑 + service + impl， 专业点：业务逻辑 + service 
            //3.数据模型Model Entites实体层：存放实体类信息
            //4.Utils工具类：存放一些公共的方法，比如：加密、解密、文件操作、日志记录等。 专业点：逻辑名称 + Util
            //5.常量:Constants,存放一些公共的常量信息，比如长度length = 4等固定数值。 专业点：逻辑 + Constant
            //6.窗体放在ui层，命名：Frm + 功能 ，专业点：Frm + 功能，后面所有跟窗体相关的都放在ui层，命名：Frm + 功能
            var (success, resultMsg) = (false, "登录失败，用户名或密码错误"); //先赋值，默认登录失败

            //_userService = new UserServiceImpl(); //面向接口编程，创建一个用户服务对象
            if (_userService.Login(user))
            {
                success = true;
                resultMsg = "登录成功，欢迎回来";
            }

            //if(username == "admin" && password == "123456") //只有账号与密码对上时才登录成功
            //{
            //    success = true;
            //    resultMsg = "登录成功，欢迎回来";
            //}

            //加载模式取消， 因为已经登录成功了
            btn_Login.Loading = false; //加载取消
            btn_Login.Enabled = true; //登录键可用了
            btn_Login.Text = "登  录";

            if (success)
            {
                Notification.success(this, "登录成功", resultMsg, TAlignFrom.TR); //
                MessageBox.Show("登录成功");

                //记住我的功能不用管，后面自己写
                //if (ckRememberMe.Checked)
                //    Digher.SaveRememberMe(username, password);
                //else
                //    Digher.ClearRememberMe();
                //Thread.Sleep(2000);

                //选择了记住我
                if (chk_RememberMe.Checked)
                {
                    user.PassWord = GlobalUser.Password;

                    //记住我
                    _userService.RememberMe(user);
                    MyLog<FrmLogin>.LogWarn($"{user.UserName}记住我成功！");
                }
               
                Thread.Sleep(2000); //登录成功后停顿1秒钟，给用户一个提示的时间                                                             
                //隐藏窗体先注释掉
                //Hide();
                //修改当前窗体的状态，一旦窗体的状态被改变了，show就执行完成了
                this.DialogResult = DialogResult.OK; //设置窗体的DialogResult属性为OK，表示登录成功了


                //var frmMain = new FrmMain();
                //frmMain.FormClosed += (s, args) => Close();
                //frmMain.Show();
            }
            else
            {
                Notification.error(this, "登录失败", resultMsg, TAlignFrom.TR); //登录失败
                MyLog<FrmLogin>.LogWarn($"{user.UserName}登录失败！");
                this.txt_PassWord.Clear();//登录失败后清空密码输入框
                await Digher.ShakeControl(btn_Login);
            }
        }

        private void btn_Register_Click(object sender, EventArgs e)
        {
            using var frmRegister = new FrmRegister(); // 创建一个注册窗体对象
            frmRegister.StartPosition = FormStartPosition.CenterScreen; //设置注册窗体的启动位置为屏幕中心

            //注册窗体关闭以后，执行 FrmRegister_FormClosed 方法。
            frmRegister.FormClosed += FrmRegister_FormClosed;//注册窗体关闭事件，注册一个事件处理方法，当注册窗体关闭时，显示登录窗体

            this.Hide(); //隐藏登录窗体

            
            frmRegister.ShowDialog(); //显示注册窗体
        }


        private void FrmRegister_FormClosed(object? sender, FormClosedEventArgs e)
        {
            // 显示 login 窗体
            this.Show();
        }



    }
}
