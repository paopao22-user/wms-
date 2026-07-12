using AntdUI;
using AntdUI.In;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using day07_3_WMS系统_Antd_UI.Model.Menu;
using day07_3_WMS系统_Antd_UI.Service;
using day07_3_WMS系统_Antd_UI.ServiceImpl;
using day07_3_WMS系统_Antd_UI.ThreadLocalDb;
using day07_3_WMS系统_Antd_UI.Utils;
using day07_3_WMS系统_Antd_UI.Ui.Main;

namespace day07_3_WMS系统_Antd_UI.NewFrm
{
    public partial class FrmNewMain : Form
    {
        private static readonly Color CFg = Color.FromArgb(89, 89, 89);
        private static readonly Color CBlue = Color.FromArgb(24, 144, 255);
        private static readonly Color CSelBg = Color.FromArgb(230, 247, 255);
        private static readonly Color CHoverBg = Color.FromArgb(245, 245, 245);

        // WMS 子菜单展开/收起
        private bool _wmsExpanded = true;

        // 所有菜单按钮 + WMS 子菜单按钮
        private List<AntdUI.Button> _allBtns = null!;
        private List<AntdUI.Button> _wmsSubs = null!;

        private AntdUI.Button? _selBtn;
        private Form? _curForm;
        private string _curKey = "";

        public FrmNewMain()
        {
            InitializeComponent();
            if (IsDesignMode) return;

            InitMenu();    //初始化菜单
            BindEvents();  //刷新事件
            //OpenModule("首页");
            ShowForm(typeof(FrmHome));
        }

        private static bool IsDesignMode =>
            System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime;

        // ═══════════════════════════════════════════════════
        //  菜单初始化（设置图标、悬停效果、点击事件）
        // ═══════════════════════════════════════════════════
        // 全局保存菜单列表
        private List<MenuInfo> _menuList;
     
        /// <summary>
        /// 【核心】反射扫描 + 动态构建左侧菜单
        /// </summary>
        private void LoadDynamicMenu()
        {
            // 1. 反射扫描所有带 [Menu] 的页面
            _menuList = ReflectionMenuHelper.ScanMenuControls();


            //// 2. 获取当前登录用户
            //var currentUser = UserDbContext.GetUser();

            //// 3. 根据当前用户，查询他拥有的所有权限编码
            //IUserPermissionService userPermissionService = new UserPermissionServiceImpl();

            //List<string> permissionCodes = userPermissionService.GetPermissionCodesByUserId(currentUser.Id);

            //// 4. 过滤菜单
            //// 规则：
            //// 1）PermissionCode 为空：公开菜单，直接显示，比如首页
            //// 2）PermissionCode 不为空：当前用户必须拥有这个权限编码，才显示菜单
            //_menuList = _menuList
            //    .Where(menu =>
            //        string.IsNullOrWhiteSpace(menu.PermissionCode) ||
            //        permissionCodes.Contains(menu.PermissionCode))
            //    .ToList();


            // 5. 清空原有菜单
            menuFlow.Controls.Clear();


            // 按钮基础样式（可自行调整）
            int btnHeight = 40;
            int btnMargin = 2;
            int currentTop = 0;
            int index = 0;
            // 3. 循环添加到 FlyoutLayout


            

            //_allBtns = new() { btnHome, btnUserMgr, btnPermMgr, btnRoleMgr,
            //btnInbound, btnReceive, btnOutbound, btnInventory, btnPrint, btnDify };
            //_wmsSubs = new() { btnInbound, btnReceive, btnOutbound, btnInventory, btnPrint, btnDify };

            foreach (var menu in _menuList)
            {
                menuFlow.FlowDirection = FlowDirection.TopDown;//menuFlow的排列方向是向下排列

        


                //创建button
                AntdUI.Button btnMenu = new AntdUI.Button
                {
                    Text = $"{menu.Icon} {menu.Title}",
                    Tag = index //存储id;
                                // Dock = DockStyle.Top,
                                // Height = btnHeight,
                                //  Margin = new Padding(btnMargin),
                                //TextAlign = ContentAlignment.MiddleLeft
                };
          

                btnMenu.Cursor = Cursors.Hand;
                btnMenu.Font = new Font("微软雅黑", 9F);
                btnMenu.ForeColor = Color.FromArgb(89, 89, 89);
                btnMenu.Ghost = true;
                btnMenu.Location = new Point(30, 306);
                btnMenu.Margin = new Padding(30, 0, 0, 0);
               // btnMenu.Name = $"{menu.Icon} {menu.Title}";
                btnMenu.Radius = 0;
                btnMenu.Size = new Size(270, 48);
                btnMenu.TabIndex = index;
                btnMenu.Tag = index;
                btnMenu.Text = $"  {menu.Icon} {menu.Title}";
                btnMenu.TextAlign = ContentAlignment.MiddleLeft;
                index++;
                btnMenu.Click += BtnMenu_Click; //绑定事件
                _allBtns = new List<AntdUI.Button>(); //所有的菜单按钮_allBtns  创建一个List集合
                _allBtns.Add(btnMenu); //_allBtns里添加按钮
                //  btnMenu.Size = new Size(200, 100);

                // 4. 绑定点击事件

                // flowLayoutPanel1.FlowDirection = FlowDirection.TopDown;
                //添加button
                menuFlow.Controls.Add(btnMenu);

            }

            // 5. 默认打开第一个菜单
            if (_menuList.Count > 0)
            {
                //打开
            }
        }

        private void BtnMenu_Click(object? sender, EventArgs e)
        {
            if (sender is AntdUI.Button btn)
            {
                Type type = _menuList[(int)btn.Tag].ControlType;

                ShowForm(type);
            }
        }



        /// <summary>
        /// 点击创建页面
        /// </summary>
        private void ShowForm(Type type)
        {
            //清空信息
            pnlContent.Controls.Clear();

            //获取用户权限 判断

            //通过反射创建对象
            Form form = ReflectionMenuHelper.CreateControl(type);

            form.TopLevel = false;//这一行是让Form能够装入容器的关键：让这个窗体不要作为独立窗口显示
            form.FormBorderStyle = FormBorderStyle.None;// 去掉窗体边框
            form.MinimumSize = Size.Empty; //不让最小化
            form.MaximumSize = Size.Empty; //不让最大化
          //  plnRight.Controls.Add(form);
            pnlContent.Controls.Add(form); // 把这个窗体当作控件塞到右侧内容区域

            form.Show();
        }


        private void InitMenu()
        {
            // 设置各按钮的 SVG 图标
            //btnHome.IconSvg = IHome;
            //btnUserMgr.IconSvg = IUsers;
            //btnPermMgr.IconSvg = IShield;
            //btnRoleMgr.IconSvg = IBadge;
            //btnInbound.IconSvg = IIn;
            //btnReceive.IconSvg = IRecv;
            //btnOutbound.IconSvg = IOut;
            //btnInventory.IconSvg = IInv;
            //btnPrint.IconSvg = IPrn;
            //btnDify.IconSvg = IChat;

            // 收集按钮列表


            LoadDynamicMenu(); // 加载动态菜单



            // 绑定悬停 + 点击
            foreach (var b in _allBtns)
            {
                var btn = b; // 闭包捕获
                btn.MouseEnter += (_, _) => { if (btn != _selBtn) btn.BackColor = CHoverBg; };
                btn.MouseLeave += (_, _) => { if (btn != _selBtn) btn.BackColor = Color.Transparent; };
                btn.Click += OnMenuClick;
            }

            // WMS 分组：悬停 + 点击
            pnlWmsGroup.MouseEnter += (_, _) => { if (_selBtn == null) pnlWmsGroup.BackColor = CHoverBg; };
            pnlWmsGroup.MouseLeave += (_, _) => pnlWmsGroup.BackColor = Color.Transparent;
            pnlWmsGroup.Click += (_, _) => ToggleWms();

            // 菜单按钮宽度跟随 menuFlow
            menuFlow.SizeChanged += (_, _) =>
            {
                int w = menuFlow.Width;
                foreach (var b in _allBtns) b.Width = w - b.Margin.Left;
                pnlWmsGroup.Width = w;
                sepWms.Width = w - 40;
            };
            // 初始化宽度
            int iw = menuFlow.Width;
            foreach (var b in _allBtns) b.Width = iw - b.Margin.Left;
            pnlWmsGroup.Width = iw;
            sepWms.Width = iw - 40;
        }

        private void ToggleWms()
        {
            _wmsExpanded = !_wmsExpanded;
            foreach (var b in _wmsSubs) b.Visible = _wmsExpanded;
            labWmsArrow.Text = _wmsExpanded ? "▼" : "▶";
        }

        // ═══════════════════════════════════════════════════
        //  页面切换
        // ═══════════════════════════════════════════════════
        //key是要切换页面的字符串
        private void OpenModule(string key)
        {
            //切换还是当前的页面 
            if (_curKey == key) return;
            //切换其他页面  刷新当前页面的资源
            if (_curForm != null) //当前页面不是空页面
            {
                pnlContent.Controls.Clear(); //页面内容清空
                _curForm.Dispose(); //当前窗体刷新

                //拿到要切换的页面的窗体实例
                var form = Digher.CreateModuleForm(key);
                form.TopLevel = false;
                form.FormBorderStyle = FormBorderStyle.None;
                form.MinimumSize = Size.Empty; //不让最小化
                form.MaximumSize = Size.Empty; //不让最大化

                //往panel里面去添加一个页面
                pnlContent.Controls.Add(form);
                //展示出来
                form.Show();

                // AntdUI.Window 会自己改大小，这里暴力拉满
                void Fit() => form.Bounds = pnlContent.ClientRectangle;
                Fit();
                pnlContent.SizeChanged += (_, _) => Fit();
                form.SizeChanged += (_, _) => Fit();

                _curForm = form;
                _curKey = key;
                labPageTitle.Text = key;
                labBreadcrumb.Text = key == "首页" ? "首页" : $"首页 / {key}";
                SelMenu(key);
            }
        }

        private void OnMenuClick(object? s, EventArgs e)
        {
            if (s is AntdUI.Button b && b.Tag is string key) OpenModule(key);
        }

        private void SelMenu(string key)
        {
            if (_selBtn != null) { _selBtn.BackColor = Color.Transparent; _selBtn.ForeColor = CFg; }
            var t = _allBtns.Find(b => b.Tag?.ToString() == key);
            if (t != null) { t.BackColor = CSelBg; t.ForeColor = CBlue; _selBtn = t; }
        }

        #region 刷新事件
        // ═══════════════════════════════════════════════════
        //  事件
        // ═══════════════════════════════════════════════════

        private void BindEvents()
        {
            btnRefresh.Click += (_, _) =>
            {
                if (!string.IsNullOrEmpty(_curKey))
                {
                    var old = _curKey; _curKey = "";
                    OpenModule(old);
                    Notification.info(this, "刷新", $"{old} 已刷新", TAlignFrom.TR);
                }
            };
            Resize += (_, _) =>
            {
                pnlTopBar.Width = ClientSize.Width - pnlSidebar.Width;
                btnRefresh.Left = pnlTopBar.Width - btnRefresh.Width - 24;
            };
            Load += (_, _) => Digher.SetupFloatButton(this);
        }

        #endregion


        #region 图标
        // ═══════════════════════════════════════════════════
        //  SVG 图标
        // ═══════════════════════════════════════════════════
       

        private void button1_Click(object sender, EventArgs e)
        {
            //退出 清楚UserDbContext
            UserDbContext.DeleteUser();

            this.Close();
        }

        #endregion

        /// <summary>
        /// 登入的用户信息（模拟，实际项目中应通过用户系统服务获取当前用户）
        /// </summary>
        private day07_3_WMS系统_Antd_UI.Model.User user { get; set; }

        private IImageFileLoadService imageFileUploadService { get; set; }

        void LoadUser()
        {
            user = UserDbContext.GetUser();


            labAvatar.BackgroundImage = Image.FromFile(imageFileUploadService.GetUserAvatarImagePath(user
                     ));

            labUser.Text = user?.NickName ?? "普通用户";

        }

        private void FrmMain_Load(object sender, EventArgs e)
        {
            imageFileUploadService = new ImageFileLoadServiceImpl();
            LoadUser();

            //System.Windows.Forms.
            //     Button button = new System.Windows.Forms.Button();
            // button.Size = new Size(100,100);
            // button.Text = "点击我";
            // this.menuFlow.Controls.Add(button);
        }

        private void labWmsIcon_Click(object sender, EventArgs e)
        {
            //true :false
            _wmsExpanded = !_wmsExpanded;

            foreach (var b in _wmsSubs)
                b.Visible = _wmsExpanded;

            labWmsArrow.Text = _wmsExpanded ? "▼" : "▶";
        }

        private void labWmsTitle_Click(object sender, EventArgs e)
        {
            ToggleWms();
        }

        private void pnlWmsGroup_Paint(object sender, PaintEventArgs e)
        {
            //    ToggleWms();
        }
    }
}
