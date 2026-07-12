using AntdUI;
using day07_3_WMS系统_Antd_UI.Attributes;
using day07_3_WMS系统_Antd_UI.Model;
using day07_3_WMS系统_Antd_UI.Model.Page;
using day07_3_WMS系统_Antd_UI.Service;
using day07_3_WMS系统_Antd_UI.ServiceImpl;
using day07_3_WMS系统_Antd_UI.Ui.Main;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Text;
using System.Windows.Forms;
using System.Xml.Linq;
//using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace day07_3_WMS系统_Antd_UI.NewFrm
{

    [Menu("用户管理", Icon = "👤", Order = 2)]
    public partial class FrmUserManager1 : Window
    {
        private PageResult pageModel { get; set; }

        //画界面 → 初始化 → 加载数据
        public FrmUserManager1()
        {
            InitializeComponent(); //画界面
            if (IsDesignMode) return;
            pageModel = new PageResult(); // 初始化分页（当前页、每页条数）
            userManagerService = new UserManagerServiceImpl();  //注入用户服务


            InitGridColumns(); //定义表格列
            WireEvents(); //事件绑定
            LoadData(); //数据加载
        }

        private static bool IsDesignMode =>
            LicenseManager.UsageMode == LicenseUsageMode.Designtime;

        #region 初始化 输出
        //InitGridColumns()  定义了"表格长什么样",加载数据在LoadData()
        //DataGridView 是 WinForms 里专门用来显示表格数据的控件。
        private void InitGridColumns()
        {
            grdUsers.AutoGenerateColumns = false; //关闭自动生成列
            //在grdUsers这个框里面增加列   grdUsers.Columns.AddRange(...)：一次性添加多列。 参数：一个 DataGridViewColumn[] 数组，里面包含多个列定义。
            grdUsers.Columns.AddRange(new DataGridViewColumn[] {
            new DataGridViewTextBoxColumn { Name = "Id", HeaderText = "用户ID", Width = 60 },
            new DataGridViewTextBoxColumn { Name = "Username", HeaderText = "用户名", Width = 100 },
            new DataGridViewTextBoxColumn { Name = "NickName", HeaderText = "匿名", Width = 100 },
            new DataGridViewTextBoxColumn { Name = "Pwd", HeaderText = "密码", Width = 110 },
            new DataGridViewTextBoxColumn { Name = "Email", HeaderText = "邮箱", Width = 150 },
            new DataGridViewTextBoxColumn { Name = "Phone", HeaderText = "手机号", Width = 110 },
            new DataGridViewTextBoxColumn { Name = "IsDeleted", HeaderText = "是否被删除", Width = 110 },
            new DataGridViewTextBoxColumn { Name = "CreateTime", HeaderText = "创建时间", Width = 130 },
            new DataGridViewTextBoxColumn { Name = "ImageUrl", HeaderText = "图片地址", Width = 130 },

            //new DataGridViewTextBoxColumn { Name = "Role", HeaderText = "角色", Width = 90 },
            //new DataGridViewTextBoxColumn { Name = "Dept", HeaderText = "部门", Width = 90 },
            //new DataGridViewTextBoxColumn { Name = "Status", HeaderText = "状态", Width = 70 },
            //new DataGridViewButtonColumn { Name = "Action", HeaderText = "操作", Width = 100, Text = "编辑", UseColumnTextForButtonValue = true },
        });
        }

        #endregion

        #region 事件绑定
        //这里重点理解new FrmOpenEdit(null) → 新增模式（弹窗标题是"新增用户"）
        //            new FrmOpenEdit(id) → 编辑模式（弹窗标题是"编辑用户"，并回显数据）
        private void WireEvents()
        {
            //搜索
            //点搜索时，先把页码重置为 1（从第一页开始显示搜索结果）;然后调用 LoadData() 重新加载数据
            btnSearch.Click += (s, e) => 
            { 
                pageModel.Page = 1; 
                LoadData(); 
            };
            //重置
            btnReset.Click += (s, e) => 
            { 
                txtSearchName.Text = ""; //清空搜索框（用户名、手机号）
                txtSearchPhone.Text = ""; 
                cmbStatus.SelectedIndex = 0; //状态下拉框重置为第 0 项（"全部"）
                pageModel.Page = 1; //页码重置为 1
                LoadData(); //重新加载数据
            };
            //新增数据
            btnAdd.Click += (s, e) => 
            {
                //创建弹窗 参数传null:
                //null → 新增模式 ;
                //有ID → 编辑模式
                FrmOpenEdit frmAdd =  new FrmOpenEdit(null); // 创建弹窗，参数传 null → 新增模式

                //监听弹窗关闭时绑定事件，刷新页面:
                //FrmOpenEdit关闭;
                //→ 重新执行LoadData;
                //→ 刷新用户表格
                frmAdd.FormClosed += (s, e) =>
                {
                    LoadData();
                };
                //ShowDialog() 表示模态打开：弹窗未关闭时→
                //用户不能继续操作后面的用户管理窗体
                frmAdd.ShowDialog();
            };

            //编辑数据
            btnEdit.Click += (s, e) => 
            {   
                //看选中行的User的id 是不是传入的参数id ,如果为false代表没有选中行
                if (GetSelectedId() is string id)
                {
                    //创建弹窗，参数有id是编辑模式
                    FrmOpenEdit frmEdit = new FrmOpenEdit(id);
                    //监听弹窗关闭时绑定事件，刷新页面:
                    frmEdit.FormClosed += (s, e) =>
                    {
                        LoadData();
                    };
                    frmEdit.ShowDialog();
                }
                else 
                    Notification.warn(this, "提示", "请选择一条记录"); };

            //删除数据
            btnDelete.Click += (s, e) => 
            {
                if (GetSelectedId() is string id)
                {
                    //var (ok, msg) = Digher.DeleteUser(id); 
                    userManagerService.DeleteUser(id);//删除用户
                    Notification.info(this, true ? "成功" : "失败", "删除用户信息成功"); 
                    LoadData(); 
                } 
                else 
                    Notification.warn(this, "提示", "请选择一条记录"); 
            };

            btnExport.Click += (s, e) => _ = ExportAsync();
            btnImport.Click += (s, e) => _ = ImportAsync();
            btnRefresh.Click += (s, e) => LoadData(); //刷新绑定了数据加载

            //上一页
            btnPrev.Click += (s, e) => 
            { 
                if (pageModel.Page > 1) 
                { 
                    pageModel.Page--; //页码减一
                    LoadData(); 
                } 
            };
            //下一页
            btnNext.Click += (s, e) => 
            { 
                if (pageModel.Page * pageModel.PageSize < pageModel.Total) 
                { 
                    pageModel.Page++; //页码加一
                    LoadData(); 
                } 
            };
            //grdUsers.CellContentClick += (s, e) =>
            //{
            //    if (e.ColumnIndex == grdUsers.Columns["Action"]?.Index && e.RowIndex >= 0)
            //    {
            //        if (MessageBox.Show("编辑该用户？", "操作", MessageBoxButtons.YesNo) == DialogResult.Yes)
            //            OpenEditDialog((int)grdUsers.Rows[e.RowIndex].Cells["Id"].Value);
            //    }
            //};
        }

        #endregion

        private IUserManagerService userManagerService { get; set; }


        #region 数据加载
        //清空表格 -> 查全部用户 -> 按条件筛选 -> 分页显示 -> 逐行显示 -> 更新分页信息
        private void LoadData()
        {
            //1.清空表格旧数据
            grdUsers.Rows.Clear(); //为什么先清空？ 因为每次加载新数据前，要把旧的擦掉，不然会重复显示

            //2.取得全部用户
            var list = userManagerService.GetAllUser(); //通过用户服务拿到所有用户信息

            var r = QueryUser(list, txtSearchName.Text.Trim(), txtSearchPhone.Text.Trim(), "启用", pageModel.Page, pageModel.PageSize);//筛选 + 分页
            //如果没有找到数据
            if (r == null)
            {
                grdUsers.Rows.Clear(); //清空数据
                return;
            }

            //var r = Digher.QueryUsers(
            //    txtSearchName.Text.Trim(),
            //    txtSearchPhone.Text.Trim(),
            //    cmbStatus.Text == "全部" ? null : cmbStatus.Text,
            //    _page, _pageSize);
            //_total = r.Total;

            
            pageModel.Total = r.Total;//把筛选后的总条数存到 pageModel.Total

            r.Rows = r.Rows.Distinct().ToList();//去重并转换为List

            // 3.逐个显示到表格
            foreach (var u in r.Rows) //逐行加到表格
            {
                //只显示未删除的用户（IsDetected 是"是否被删除"，false 表示未删除）
                if (u.IsDetected == false)
                {
                    //往表格里面添加一行数据
                    // grdUsers.Rows.Add(...) → 把用户信息加到表格的一行
                    grdUsers.Rows.Add(u.Id, u.UserName,u.NickName, u.PassWord, u.Email, u.Phone, u.IsDetected ? "禁用" : "启用", u.CreateTime.ToString("yyyy-MM-dd HH:mm:ss"), u.AvatarPath?? "null");
                    //cmbStatus.SelectedItem = ... → 更新状态下拉框
                    cmbStatus.SelectedItem = u.IsDetected ? "禁用" : "启用";
                }
                
            }
            //(pageModel.Total + pageModel.PageSize - 1) / pageModel.PageSize → 计算总页数（向上取整）
            lblPageInfo.Text = $"共 {pageModel.Total} 条，第 {pageModel.Page}/{Math.Max(1, (pageModel.Total + pageModel.PageSize - 1) / pageModel.PageSize)} 页";
        }

        /// <summary>
        /// 查询用户信息
        /// </summary>
        /// <param name="listUser">所有用户信息</param>
        /// <param name="name">搜索名字框的内容</param>
        /// <param name="phone">搜索手机号的内容</param>
        /// <param name="IsDetected">是否被删除</param>
        /// <param name="page">当前是多少页</param>
        /// <param name="pageSize">这页有多少条数据</param>
        /// 
        //QueryUser() = 全部用户 → 链式筛选（名字、手机号、状态）→ 分页（Skip + Take）→ 返回当前页数据 + 总条数。它是用户管理的"搜索引擎"，支持多条件组合查询和分页。
        PageResult<User> QueryUser(List<User> listUser, string? name, string? phone, string? IsDetected, int page, int pageSize)
        {
            //表示先把全部用户放进查询流水线。
            //1.全部用户放进查询流水线
            var q = listUser.AsEnumerable();//先把 users 转成可查询对象.  AsEnumerable() 的作用是把 List<User> 转成 IEnumerable<User>。
                                                                          //为什么要转？ 因为 IEnumerable 支持 LINQ 查询（Where、Skip、Take 等）
            //这时候的query = 当前候选用户集合,即query = 所有用户

            //name：
            //如果 name 不为空，就按用户名筛选
            if (!string.IsNullOrWhiteSpace(name))
            {
                //q.Where()  返回一个bool类型true 或者 false； q.Where(...) → 筛选符合条件的用户
                //包含：返回 true，留下;
                //不包含：返回 false，过滤掉
                //// 2. 按用户名筛选:Where 返回一个新的 IEnumerable，只包含符合条件的元素;q = q.Where(...) 把筛选后的结果重新赋值给 q，实现链式筛选
                q = q.Where(u => u.UserName.Contains(name));//(u => u.UserName.Contains(name))等价于   user => user.UserName.Contains(name)
            }
            //如果 phone 不为空，就按手机号筛选
            if (!string.IsNullOrWhiteSpace(phone))
            {
                // 3. 按手机号筛选
                q = q.Where(u => u.Phone.Contains(phone));
            }
            //如果 IsDetected 不为空，就按状态筛选
            if (!string.IsNullOrWhiteSpace(IsDetected))
            {
                bool IsDetected1 = true;
                if (IsDetected == "启用")
                {
                    IsDetected1 = false;
                }
                //// 4. 按状态筛选
                q = q.Where(u => u.IsDetected == IsDetected1);//将string类型转为bool类型进行判断
            }
            //执行查询并转成 List
            // ToList的作用：把 IEnumerable<User> 里面符合条件的数据，一个个取出来，装进新的 List<User> 里面
            //// 5. 执行查询:
            //前面的 Where 只是定义筛选条件，还没真正执行;  .ToList() 触发延迟执行，真正遍历数据，返回 List<User>;
            //LINQ 查询是"懒加载"的，定义时不执行，调用 ToList()、Count() 等时才执行
            var list = q.ToList(); //转为list集合



            //理解 Rows = list.Skip((page - 1) * pageSize).Take(pageSize).ToList()
            //Skip：跳过几条数据
            // (page - 1) * pageSize)
            //Take:获取几条数据

            if(list.Count <= 0)
            {
                return null;
            }
            //Skip：跳过前面多少条
            //Take：接下来取多少条
            //Rows  = 当前页显示的数据
            //Total = 筛选后全部数据的数量
            //6. 分页：跳过前 (page-1)*pageSize 条，取 pageSize 条
            return new PageResult<User>
            {
                Rows = list.Skip((page - 1) * pageSize).Take(pageSize).ToList(),
                Total = list.Count
            };
        }

        /// <summary>
        /// 这个是根据选中行获取该user的id
        /// </summary>
        /// <returns></returns>
        private string? GetSelectedId()
        {
            //判断是否选择了数据
            if (grdUsers.SelectedRows.Count > 0)
                //grdUsers.SelectedRows → 获取所有选中的行;SelectedRows[0] → 第一行（通常只选一行）;
                //.Cells["Id"] → 找到名为 "Id" 的列;  .Value → 获取这个格子的值
                return (string)grdUsers.SelectedRows[0].Cells["Id"].Value;
            return null;
        }

        #endregion

        #region 新增/编辑弹窗

        private void OpenEditDialog(int? id)
        {
            //传入id就是修改，不传id就是添加
            var user = id.HasValue
                ? Digher.QueryUsers(null, null, null, 1, 100).Rows.FirstOrDefault(u => u.Id == id.Value)
                : null;

            using var dlg = new Form
            {
                Text = id.HasValue ? "编辑用户" : "新增用户",
                Size = new Size(480, 440),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false,
            };

            var pnl = new System.Windows.Forms.Panel { Dock = DockStyle.Fill, Padding = new Padding(24) };
            var fields = new[] {
            ("用户名", user?.Username ?? ""),
            ("密码", ""),
            ("手机号", user?.Phone ?? ""),
            ("邮箱", user?.Email ?? ""),
            ("角色", user?.Role ?? ""),
            ("部门", user?.Dept ?? ""),
        };
            var inputs = new AntdUI.Input[fields.Length];
            for (int i = 0; i < fields.Length; i++)
            {
                int y = 16 + i * 50;
                pnl.Controls.Add(new AntdUI.Label
                {
                    Text = fields[i].Item1,
                    Font = new Font("微软雅黑", 10F),
                    Location = new Point(0, y + 8),
                    Size = new Size(80, 28),
                    TextAlign = ContentAlignment.MiddleRight,
                });
                inputs[i] = new AntdUI.Input
                {
                    Text = fields[i].Item2,
                    PlaceholderText = $"请输入{fields[i].Item1}",
                    Font = new Font("微软雅黑", 10F),
                    Location = new Point(90, y),
                    Size = new Size(320, 44),
                };
                pnl.Controls.Add(inputs[i]);
            }

            var btnOk = new AntdUI.Button { Text = "保存", Font = new Font("微软雅黑", 10F, FontStyle.Bold), Size = new Size(110, 40), Location = new Point(120, 16 + fields.Length * 50 + 12), Type = AntdUI.TTypeMini.Primary };
            var btnCancel = new AntdUI.Button { Text = "取消", Font = new Font("微软雅黑", 10F, FontStyle.Bold), Size = new Size(110, 40), Location = new Point(240, 16 + fields.Length * 50 + 12), Type = AntdUI.TTypeMini.Default, Ghost = true };

            btnOk.Click += (s, e) =>
            {
                var u = new UserModel
                {
                    Id = id ?? 0,
                    Username = inputs[0].Text,
                    Phone = inputs[2].Text,
                    Email = inputs[3].Text,
                    Role = inputs[4].Text,
                    Dept = inputs[5].Text,
                    Status = "启用",
                };
                var (ok, msg) = Digher.SaveUser(u, !id.HasValue);
                Notification.info(dlg, ok ? "成功" : "失败", msg);
                if (ok) { dlg.DialogResult = DialogResult.OK; dlg.Close(); }
            };
            btnCancel.Click += (s, e) => { dlg.DialogResult = DialogResult.Cancel; dlg.Close(); };

            pnl.Controls.Add(btnOk);
            pnl.Controls.Add(btnCancel);
            dlg.Controls.Add(pnl);
            if (dlg.ShowDialog() == DialogResult.OK) LoadData();
        }

        #endregion

        #region 导入导出

        private async Task ExportAsync()
        {
            var (ok, msg, data) = await Digher.ExportUsers(null);
            if (ok && data != null) { File.WriteAllBytes("users_export.csv", data); Notification.success(this, "导出成功", "文件已保存"); }
        }

        private async Task ImportAsync()
        {
            using var dlg = new OpenFileDialog { Filter = "Excel/CSV|*.xlsx;*.csv" };
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                var (ok, msg, _) = await Digher.ImportUsers(dlg.FileName);
                Notification.info(this, ok ? "成功" : "失败", msg);
                if (ok) LoadData();
            }
        }

        #endregion

        /// <summary>
        /// 选择项发生改变时的事件
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void cmbStatus_SelectedIndexChanged(object sender, EventArgs e)
        {

            //加载用户信息
            var list = userManagerService.GetAllUser(); //通过用户服务拿到所有用户信息

            var r = QueryUser(list, txtSearchName.Text.Trim(), txtSearchPhone.Text.Trim(), cmbStatus.SelectedItem.ToString(), pageModel.Page, pageModel.PageSize);

            if(r == null)
            {
                //原先的所有数据都清空了
                grdUsers.Rows.Clear();
                return;
            }

            pageModel.Total = r.Total;
            //原先的所有数据都清空了
            grdUsers.Rows.Clear();
            foreach (var u in r.Rows)
            {
                grdUsers.Rows.Add(u.Id, u.UserName, u.PassWord, u.Email, u.Phone, u.IsDetected ? "禁用" : "启用", u.CreateTime, u.AvatarPath);
                cmbStatus.SelectedItem = u.IsDetected ? "禁用" : "启用";
            }
            lblPageInfo.Text = $"共 {pageModel.Total} 条，第 {pageModel.Page}/{Math.Max(1, (pageModel.Total + pageModel.PageSize - 1) / pageModel.PageSize)} 页";
        }
    }

}
