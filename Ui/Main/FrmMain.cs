using day07_3_WMS系统_Antd_UI.Model;
using day07_3_WMS系统_Antd_UI.Service;
using day07_3_WMS系统_Antd_UI.ServiceImpl;
using day07_3_WMS系统_Antd_UI.ThreadLocalDb;
using Microsoft.VisualBasic.ApplicationServices;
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
    public partial class FrmMain : Form
    {
        /// <summary>
        /// 登录的用户信息
        /// </summary>
        private day07_3_WMS系统_Antd_UI.Model.User user { get; set; }

        public IImageFileLoadService imageFileLoadService { get; set; }
        public FrmMain()
        {
            InitializeComponent();
            LoadMenus();
        }

        private void LoadMenus()
        {
            menuFlow.Controls.Clear();
            AddMenuButton("入库管理");
            AddMenuButton("收货管理");
            AddMenuButton("出库管理");
            AddMenuButton("月底盘点");
            AddMenuButton("打印功能");
            AddMenuButton("退出", btnExit_Click);
        }

        private void AddMenuButton(string text, EventHandler? clickHandler = null)
        {
            var button = new AntdUI.Button
            {
                Text = text,
                Size = new Size(112, 28),
                Margin = new Padding(8, 1, 8, 1),
                TextAlign = ContentAlignment.MiddleCenter
            };

            if (clickHandler is not null)
                button.Click += clickHandler;

            menuFlow.Controls.Add(button);
        }

        void LoadUser()
        {
            //从ThreadLocal里面获取当前登录的用户
            user = UserDbContext.GetUser();

            lblAvatar.Text = null;
            lblUser.Text = user?.NickName ?? "普通用户";
            //int index = user.AvatarPath.LastIndexOf(".jpg");
            //user.AvatarPath = user.AvatarPath.Substring(0, index);

            //user.AvatarPath = user.AvatarPath.Replace(".jpg_.jpg", ".jpg");
            //lblAvatar.BackgroundImage = Image.FromFile(user.AvatarPath);//获取图片
            //加载图片
            lblAvatar.BackgroundImage = Image.FromFile(imageFileLoadService.GetUserAvatarImagePath(user));
        }

        private void FrmMain_Load(object sender, EventArgs e)
        {
            imageFileLoadService = new ImageFileLoadServiceImpl();
            LoadUser();

            //添加按钮
            Button button = new Button();
            button.Size = new Size(100, 100);
            button.Text = "点击我";
            this.menuFlow.Controls.Add(button);
        }

        private void btnExit_Click(object? sender, EventArgs e)
        {
            //退出  清空上下文threadLocal
            UserDbContext.DeleteUser();
            this.Close();
        }

        private bool isWmsMenuExpanded = true;
        private void lblwms_Click(object sender, EventArgs e)
        {
            isWmsMenuExpanded = !isWmsMenuExpanded;

            menuFlow.Visible = isWmsMenuExpanded; //让菜单的visible隐藏起来
            lblwmsgroup.Text = isWmsMenuExpanded
                ? "▼ WMS仓库管理"
                : "▶ WMS仓库管理";
        }
    }
}
