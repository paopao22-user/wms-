using AntdUI;
using day07_3_WMS系统_Antd_UI.Constants;
using day07_3_WMS系统_Antd_UI.Model;
using day07_3_WMS系统_Antd_UI.Utils;
using System.ComponentModel;

namespace day07_3_WMS系统_Antd_UI.Ui.Main
{
    /*
     * FrmMain 是登录成功以后进入的 WMS 主页面。
     *
     * 当前这个文件只负责“主窗体的业务逻辑”：
     * 1. 左侧菜单点击后，切换右侧显示的模块。
     * 2. 用户管理模块中，对 Users/user.txt 里的个人信息做增删改查。
     * 3. 权限管理、角色管理、入库管理等模块目前先显示占位内容，方便后面继续接页面。
     *
     * 注意：
     * - 具体控件布局都放在 FrmMain.Designer.cs，设计器可以直接看到。
     * - 这里只写事件、数据读取、数据保存和表格刷新逻辑。
     */
    public partial class FrmMain : AntdUI.Window
    {
        // _users 保存当前从 Users/user.txt 读出来的所有用户，BindingList 方便绑定到表格。
        private readonly BindingList<User> _users = new();

        // BindingSource 是表格和数据之间的中间层，查询过滤后直接替换它的数据源。
        private readonly BindingSource _userBindingSource = new();

        // 当前在表格里选中的用户；为空时点击“新增”，不为空时点击“修改”。
        private User? _currentUser;

        public FrmMain()
        {
            InitializeComponent();

            // 表格控件在 Designer 里创建，这里只负责把数据源接上。
            userGrid.DataSource = _userBindingSource;

            // 主窗体打开时，先加载用户数据，再默认进入用户管理模块。
            LoadUsers();
            ClearForm();
            ShowUserModule();
        }

        // 点击首页菜单：当前还没有独立首页窗体，所以先显示模块说明。
        private void btnMenuHome_Click(object sender, EventArgs e)
        {
            ShowPlaceholderModule("首页", "这里后续可以放 WMS 总览、库存预警、入库/出库统计。", btnMenuHome);
        }

        // 点击用户管理菜单：显示目前已经做好的用户增删改查区域。
        private void btnMenuUser_Click(object sender, EventArgs e)
        {
            ShowUserModule();
        }

        // 下面这些菜单先预留入口，后续做对应窗体或控件时再替换占位内容。
        private void btnMenuPermission_Click(object sender, EventArgs e)
        {
            ShowPlaceholderModule("权限管理", "这里后续可以维护菜单权限、按钮权限和接口权限。", btnMenuPermission);
        }

        private void btnMenuRole_Click(object sender, EventArgs e)
        {
            ShowPlaceholderModule("角色管理", "这里后续可以维护角色，并给角色分配权限。", btnMenuRole);
        }

        private void btnMenuChart_Click(object sender, EventArgs e)
        {
            ShowPlaceholderModule("数据可视化", "这里后续可以放仓库数据看板和业务图表。", btnMenuChart);
        }

        private void btnMenuInbound_Click(object sender, EventArgs e)
        {
            ShowPlaceholderModule("入库管理", "这里后续可以维护采购入库、退货入库等业务。", btnMenuInbound);
        }

        private void btnMenuReceive_Click(object sender, EventArgs e)
        {
            ShowPlaceholderModule("收货管理", "这里后续可以维护收货、质检、上架流程。", btnMenuReceive);
        }

        private void btnMenuOutbound_Click(object sender, EventArgs e)
        {
            ShowPlaceholderModule("出库管理", "这里后续可以维护领料出库、销售出库等业务。", btnMenuOutbound);
        }

        private void btnMenuInventory_Click(object sender, EventArgs e)
        {
            ShowPlaceholderModule("月底盘点", "这里后续可以维护盘点单、盈亏确认和库存调整。", btnMenuInventory);
        }

        private void btnMenuPrint_Click(object sender, EventArgs e)
        {
            ShowPlaceholderModule("打印功能", "这里后续可以放单据打印和标签打印。", btnMenuPrint);
        }

        private void btnMenuDify_Click(object sender, EventArgs e)
        {
            ShowPlaceholderModule("Dify问答", "这里后续可以接入仓库系统智能问答。", btnMenuDify);
        }

        // 显示用户管理模块，同时刷新标题、面包屑和用户表格。
        private void ShowUserModule()
        {
            lblHeader.Text = "用户管理";
            lblBreadcrumb.Text = "首页 / 系统管理 / 用户管理";
            pnlUserModule.Visible = true;
            pnlPlaceholder.Visible = false;
            pnlUserModule.BringToFront();
            SetActiveMenu(btnMenuUser);
            RefreshGrid();
        }

        // 显示暂未开发模块的占位页面，保持主框架菜单可以先完整展示。
        private void ShowPlaceholderModule(string title, string description, System.Windows.Forms.Button activeButton)
        {
            lblHeader.Text = title;
            lblBreadcrumb.Text = $"首页 / {title}";
            lblPlaceholderTitle.Text = title;
            lblPlaceholderDesc.Text = $"{description}\r\n\r\n当前模块页面已预留，后续可以在这里接入对应的窗体或控件。";
            pnlUserModule.Visible = false;
            pnlPlaceholder.Visible = true;
            pnlPlaceholder.BringToFront();
            SetActiveMenu(activeButton);
        }

        // 切换菜单时同步左侧高亮，用户可以明确看到当前选中了哪个模块。
        private void SetActiveMenu(System.Windows.Forms.Button activeButton)
        {
            System.Windows.Forms.Button[] menuButtons =
            [
                btnMenuHome,
                btnMenuUser,
                btnMenuPermission,
                btnMenuRole,
                btnMenuChart,
                btnMenuInbound,
                btnMenuReceive,
                btnMenuOutbound,
                btnMenuInventory,
                btnMenuPrint,
                btnMenuDify,
            ];

            foreach (System.Windows.Forms.Button button in menuButtons)
            {
                button.UseVisualStyleBackColor = false;
                button.BackColor = Color.White;
                button.ForeColor = Color.FromArgb(90, 96, 108);
                button.Font = new Font("Microsoft YaHei UI", 10F);
            }

            activeButton.BackColor = Color.FromArgb(230, 245, 255);
            activeButton.ForeColor = Color.FromArgb(24, 144, 255);
            activeButton.Font = new Font("Microsoft YaHei UI", 10F, FontStyle.Bold);
        }

        private void txtKeyword_TextChanged(object sender, EventArgs e)
        {
            RefreshGrid();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            RefreshGrid();
        }

        private void btnReload_Click(object sender, EventArgs e)
        {
            LoadUsers();
            ClearForm();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        // 从本地 txt 文件读取用户。文件不存在时会先创建空文件，避免程序报错。
        private void LoadUsers()
        {
            _users.Clear();
            EnsureUserFile();

            foreach (var line in File.ReadAllLines(UserConstant.USER_DB_PATH))
            {
                var user = ParseUser(line);
                if (user != null)
                {
                    _users.Add(user);
                }
            }

            RefreshGrid();
        }

        // 根据搜索框关键字刷新表格；关键字为空时显示全部用户。
        private void RefreshGrid()
        {
            string keyword = txtKeyword.Text.Trim();
            IEnumerable<User> query = _users;

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                query = query.Where(user =>
                    Contains(user.NickName, keyword) ||
                    Contains(user.UserName, keyword) ||
                    Contains(user.Email, keyword) ||
                    Contains(user.Phone, keyword));
            }

            _userBindingSource.DataSource = new BindingList<User>(query.ToList());
            lblStatus.Text = $"共 {_users.Count} 条，当前显示 {_userBindingSource.Count} 条";
        }

        // 查询时使用的小工具方法：判断某个字段里是否包含搜索关键字。
        private static bool Contains(string? text, string keyword)
        {
            return !string.IsNullOrEmpty(text) && text.Contains(keyword, StringComparison.OrdinalIgnoreCase);
        }

        // 把 user.txt 的一行文本转成 User 对象。
        // 当前项目注册保存的格式是：Id NickName UserName PassWord Email Phone IsDetected。
        private User? ParseUser(string line)
        {
            if (string.IsNullOrWhiteSpace(line))
            {
                return null;
            }

            string[] parts = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length < 7)
            {
                return null;
            }

            return new User
            {
                Id = parts[0],
                NickName = parts[1],
                UserName = parts[2],
                PassWord = parts[3],
                Email = parts[4],
                Phone = parts[5],
                IsDetected = bool.TryParse(parts[6], out bool isDetected) && isDetected,
            };
        }

        // 选中表格行时，把该用户信息回填到上面的编辑区，按钮从“新增”切换成“修改”。
        private void userGrid_SelectionChanged(object sender, EventArgs e)
        {
            if (userGrid.CurrentRow?.DataBoundItem is not User user)
            {
                return;
            }

            _currentUser = _users.FirstOrDefault(item => item.Id == user.Id);
            if (_currentUser == null)
            {
                return;
            }

            txtNickName.Text = _currentUser.NickName;
            txtUserName.Text = _currentUser.UserName;
            txtPassWord.Text = _currentUser.PassWord;
            txtEmail.Text = _currentUser.Email;
            txtPhone.Text = _currentUser.Phone;
            btnSave.Text = "修改";
        }

        // 保存按钮：没有选中用户时执行新增，选中用户时执行修改。
        private void btnSave_Click(object sender, EventArgs e)
        {
            var (valid, message) = ValidateForm();
            if (!valid)
            {
                Notification.warn(this, "提示", message, TAlignFrom.TR);
                return;
            }

            if (_currentUser == null)
            {
                if (_users.Any(user => user.UserName == txtUserName.Text.Trim()))
                {
                    Notification.warn(this, "提示", "账号已存在，请换一个账号", TAlignFrom.TR);
                    return;
                }

                if (_users.Any(user => user.Phone == txtPhone.Text.Trim()))
                {
                    Notification.warn(this, "提示", "手机号已存在，请换一个手机号", TAlignFrom.TR);
                    return;
                }

                _users.Add(new User
                {
                    Id = SnowflakeIdGenerator.Instance.NextId().ToString(),
                    NickName = txtNickName.Text.Trim(),
                    UserName = txtUserName.Text.Trim(),
                    PassWord = txtPassWord.Text.Trim(),
                    Email = txtEmail.Text.Trim(),
                    Phone = txtPhone.Text.Trim(),
                    IsDetected = false,
                    CreateTime = DateTime.Now,
                    UpdateTime = DateTime.Now,
                });

                SaveUsers();
                RefreshGrid();
                ClearForm();
                Notification.success(this, "成功", "新增个人信息成功", TAlignFrom.TR);
                return;
            }

            if (_users.Any(user => user.Id != _currentUser.Id && user.UserName == txtUserName.Text.Trim()))
            {
                Notification.warn(this, "提示", "账号已存在，请换一个账号", TAlignFrom.TR);
                return;
            }

            if (_users.Any(user => user.Id != _currentUser.Id && user.Phone == txtPhone.Text.Trim()))
            {
                Notification.warn(this, "提示", "手机号已存在，请换一个手机号", TAlignFrom.TR);
                return;
            }

            _currentUser.NickName = txtNickName.Text.Trim();
            _currentUser.UserName = txtUserName.Text.Trim();
            _currentUser.PassWord = txtPassWord.Text.Trim();
            _currentUser.Email = txtEmail.Text.Trim();
            _currentUser.Phone = txtPhone.Text.Trim();
            _currentUser.UpdateTime = DateTime.Now;

            SaveUsers();
            RefreshGrid();
            ClearForm();
            Notification.success(this, "成功", "修改个人信息成功", TAlignFrom.TR);
        }

        // 删除按钮：必须先在表格里选中一条数据，再确认删除。
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (_currentUser == null)
            {
                Notification.warn(this, "提示", "请先在表格中选择要删除的数据", TAlignFrom.TR);
                return;
            }

            DialogResult result = MessageBox.Show(
                $"确定删除账号 {_currentUser.UserName} 吗？",
                "删除确认",
                MessageBoxButtons.OKCancel,
                MessageBoxIcon.Warning);

            if (result != DialogResult.OK)
            {
                return;
            }

            _users.Remove(_currentUser);
            SaveUsers();
            RefreshGrid();
            ClearForm();
            Notification.success(this, "成功", "删除个人信息成功", TAlignFrom.TR);
        }

        // 新增/修改前统一校验输入，避免保存不完整或格式错误的数据。
        private (bool Valid, string Message) ValidateForm()
        {
            if (string.IsNullOrWhiteSpace(txtNickName.Text)) return (false, "请输入昵称");
            if (string.IsNullOrWhiteSpace(txtUserName.Text)) return (false, "请输入账号");
            if (txtPassWord.Text.Trim().Length < 6) return (false, "密码长度不能少于6位");
            if (!CheckUtil.IsEmail(txtEmail.Text.Trim())) return (false, "请输入正确的邮箱");
            if (!CheckUtil.IsPhone(txtPhone.Text.Trim())) return (false, "请输入正确的手机号");
            return (true, string.Empty);
        }

        // 清空编辑区，并把保存按钮恢复为“新增”状态。
        private void ClearForm()
        {
            _currentUser = null;
            txtNickName.Text = string.Empty;
            txtUserName.Text = string.Empty;
            txtPassWord.Text = string.Empty;
            txtEmail.Text = string.Empty;
            txtPhone.Text = string.Empty;
            btnSave.Text = "新增";
            userGrid.ClearSelection();
        }

        // 把内存里的 _users 全量写回 user.txt。
        // 由于只能改 FrmMain，这里直接按现有文件格式保存，不改服务层代码。
        private void SaveUsers()
        {
            EnsureUserFile();
            var lines = _users.Select(user =>
                $"{user.Id} {user.NickName} {user.UserName} {user.PassWord} {user.Email} {user.Phone} {user.IsDetected}");

            File.WriteAllLines(UserConstant.USER_DB_PATH, lines);
        }

        // 确保 Users 文件夹和 user.txt 存在。
        // 这样首次运行或文件被删除时，主窗体仍然可以正常打开。
        private void EnsureUserFile()
        {
            string? directory = Path.GetDirectoryName(UserConstant.USER_DB_PATH);
            if (!string.IsNullOrWhiteSpace(directory) && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            if (!File.Exists(UserConstant.USER_DB_PATH))
            {
                File.WriteAllText(UserConstant.USER_DB_PATH, string.Empty);
            }
        }
    }
}
