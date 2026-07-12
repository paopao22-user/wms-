using AntdUI;
using day07_3_WMS系统_Antd_UI.Attributes;
using day07_3_WMS系统_Antd_UI.Constants;
using day07_3_WMS系统_Antd_UI.Model;
using day07_3_WMS系统_Antd_UI.Model.ExcelModel;
using day07_3_WMS系统_Antd_UI.Model.Page;
using day07_3_WMS系统_Antd_UI.Service;
using day07_3_WMS系统_Antd_UI.ServiceImpl;
using day07_3_WMS系统_Antd_UI.Ui.Main;
using day07_3_WMS系统_Antd_UI.Utils.ExcelHelper;
using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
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

    [Menu("用户管理Poi", Icon = "👤", Order = 3)]
    public partial class FrmUserManagerPoi : Window
    {
        private PageResult pageModel { get; set; }

        public FrmUserManagerPoi()
        {
            InitializeComponent();
            if (IsDesignMode) return;
            pageModel = new PageResult();
            userManagerService = new UserManagerServiceImpl();  //注入用户服务


            InitGridColumns(); //初始化输出
            WireEvents(); //事件绑定
            //LoadData(); //数据加载
            LoadMyData();
        }

        private void LoadMyData()
        {
           grdUsers.DataSource =  NPOIExcelHelper.QueryAll<UserExcelDto>(ExcelConstant.EXCEL_DB_PATH);
        }

        private static bool IsDesignMode =>
            LicenseManager.UsageMode == LicenseUsageMode.Designtime;

        #region 初始化 输出

        private void InitGridColumns()
        {
            grdUsers.AutoGenerateColumns = false; //设置自增  这里关闭了
                                                  //在grdUsers这个框里面增加列
                                                  //grdUsers.Columns.AddRange(new DataGridViewColumn[] {
                                                  //new DataGridViewTextBoxColumn { Name = "Id", HeaderText = "用户ID", Width = 60 },
                                                  //new DataGridViewTextBoxColumn { Name = "Username", HeaderText = "用户名", Width = 100 },
                                                  // new DataGridViewTextBoxColumn { Name = "NickName", HeaderText = "匿名", Width = 100 },
                                                  //new DataGridViewTextBoxColumn { Name = "Pwd", HeaderText = "密码", Width = 110 },
                                                  //new DataGridViewTextBoxColumn { Name = "Email", HeaderText = "邮箱", Width = 150 },
                                                  //new DataGridViewTextBoxColumn { Name = "Phone", HeaderText = "手机号", Width = 110 },
                                                  //new DataGridViewTextBoxColumn { Name = "IsDeleted", HeaderText = "是否被删除", Width = 110 },
                                                  //new DataGridViewTextBoxColumn { Name = "CreateTime", HeaderText = "创建时间", Width = 130 },
                                                  //new DataGridViewTextBoxColumn { Name = "ImageUrl", HeaderText = "图片地址", Width = 130 },

            //new DataGridViewTextBoxColumn { Name = "Role", HeaderText = "角色", Width = 90 },
            //new DataGridViewTextBoxColumn { Name = "Dept", HeaderText = "部门", Width = 90 },
            //new DataGridViewTextBoxColumn { Name = "Status", HeaderText = "状态", Width = 70 },
            //new DataGridViewButtonColumn { Name = "Action", HeaderText = "操作", Width = 100, Text = "编辑", UseColumnTextForButtonValue = true },
            //});


            // 清空原有列
            grdUsers.Columns.Clear();

            // 逐列定义中文标题 + 绑定实体属性
            grdUsers.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "col_UserId",
                HeaderText = "用户编号",
                DataPropertyName = "UserId", // 和实体属性名对应
                Width = 160
            });

            grdUsers.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "col_NickName",
                HeaderText = "用户昵称",
                DataPropertyName = "NickName",
                Width = 120
            });

          

            grdUsers.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "col_UserName",
                HeaderText = "登录账号",
                DataPropertyName = "UserName",
                Width = 200
            });

            grdUsers.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "col_PassWord",
                HeaderText = "登录密码",
                DataPropertyName = "PassWord",
                Width = 180
            });

            grdUsers.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "col_Email",
                HeaderText = "登录邮箱",
                DataPropertyName = "Email",
                Width = 180
            });

            grdUsers.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "col_Phone",
                HeaderText = "联系电话",
                DataPropertyName = "Phone",
                Width = 140
            });

            grdUsers.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "col_AvatarPath",
                HeaderText = "头像路径",
                DataPropertyName = "AvatarPath",
                Width = 240
            });

            grdUsers.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "col_IsDetected",
                HeaderText = "是否检测",
                DataPropertyName = "IsDetected",
                Width = 80
            });

            grdUsers.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "col_CreateTime",
                HeaderText = "创建时间",
                DataPropertyName = "CreateTime",
                Width = 160
            });

            grdUsers.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "col_UpdateTime",
                HeaderText = "更新时间",
                DataPropertyName = "UpdateTime",
                Width = 160
            });

            //绑定数据源
            
        }

        #endregion

        #region 事件绑定

        private void WireEvents()
        {
            //搜索
            btnSearch.Click += (s, e) => { pageModel.Page = 1; LoadData(); };
            //重置
            btnReset.Click += (s, e) => { txtSearchName.Text = ""; txtSearchPhone.Text = ""; cmbStatus.SelectedIndex = 0; pageModel.Page = 1; LoadData(); };
            //新增数据
            btnAdd.Click += (s, e) =>
            {
                FrmOpenEdit frmAdd = new FrmOpenEdit(null);
                frmAdd.FormClosed += (s, e) =>
                {
                    LoadData();
                };
                frmAdd.ShowDialog();
            };

            //编辑数据
            btnEdit.Click += (s, e) =>
            {
                if (GetSelectedId() is string id)
                {
                    FrmOpenEdit frmEdit = new FrmOpenEdit(id);
                    frmEdit.FormClosed += (s, e) =>
                    {
                        LoadData();
                    };
                    frmEdit.ShowDialog();
                }
                else
                    Notification.warn(this, "提示", "请选择一条记录");
            };

            //删除数据
            btnDelete.Click += (s, e) =>
            {
                if (GetSelectedId() is string id)
                {
                    //var (ok, msg) = Digher.DeleteUser(id); 
                    userManagerService.DeleteUser(id);
                    Notification.info(this, true ? "成功" : "失败", "删除用户信息成功");
                    LoadData();
                }
                else
                    Notification.warn(this, "提示", "请选择一条记录");
            };

            btnExport.Click += (s, e) => _ = ExportAsync();
            btnImport.Click += (s, e) => ImportAsync();
            btnRefresh.Click += (s, e) => LoadData(); //刷新绑定了数据加载
            //上一页
            btnPrev.Click += (s, e) => { if (pageModel.Page > 1) { pageModel.Page--; LoadData(); } };
            //下一页
            btnNext.Click += (s, e) => { if (pageModel.Page * pageModel.PageSize < pageModel.Total) { pageModel.Page++; LoadData(); } };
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

        private void LoadData()
        {
            //1.清空表格旧数据
            grdUsers.Rows.Clear();

            //2.取得全部用户
            var list = userManagerService.GetAllUser(); //通过用户服务拿到所有用户信息

            var r = QueryUser(list, txtSearchName.Text.Trim(), txtSearchPhone.Text.Trim(), "启用", pageModel.Page, pageModel.PageSize);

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


            pageModel.Total = r.Total;

            r.Rows = r.Rows.Distinct().ToList();
            // 3.逐个显示到表格
            foreach (var u in r.Rows)
            {
                if (u.IsDetected == false)
                {
                    grdUsers.Rows.Add(u.Id, u.UserName, u.NickName, u.PassWord, u.Email, u.Phone, u.IsDetected ? "禁用" : "启用", u.CreateTime.ToString("yyyy-MM-dd HH:mm:ss"), u.AvatarPath ?? "null");
                    cmbStatus.SelectedItem = u.IsDetected ? "禁用" : "启用";
                }

            }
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
        PageResult<User> QueryUser(List<User> listUser, string? name, string? phone, string? IsDetected, int page, int pageSize)
        {
            //表示先把全部用户放进查询流水线。
            var q = listUser.AsEnumerable();//先把 users 转成可查询对象.  AsEnumerable() 的作用是把 List<User> 转成 IEnumerable<User>。
            //name：
            //如果 name 不为空，就按用户名筛选
            if (!string.IsNullOrWhiteSpace(name))
            {
                //q.Where()  返回一个bool类型true 或者 false
                q = q.Where(u => u.UserName.Contains(name));//(u => u.UserName.Contains(name))等价于   user => user.UserName.Contains(name)
            }
            //如果 phone 不为空，就按手机号筛选
            if (!string.IsNullOrWhiteSpace(phone))
            {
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

                q = q.Where(u => u.IsDetected == IsDetected1);//将string类型转为bool类型进行判断
            }
            //执行查询并转成 List
            var list = q.ToList(); //转为list集合

            //理解 Rows = list.Skip((page - 1) * pageSize).Take(pageSize).ToList()
            //Skip：跳过几条数据
            // (page - 1) * pageSize)
            //Take:获取几条数据

            if (list.Count <= 0)
            {
                return null;
            }

            return new PageResult<User>
            {
                Rows = list.Skip((page - 1) * pageSize).Take(pageSize).ToList(),
                Total = list.Count
            };
        }


        private string? GetSelectedId()
        {
            //判断是否选择了数据
            if (grdUsers.SelectedRows.Count > 0)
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

        //导出方向：用户服务 → List<User> → IRow/ICell → Excel
        private async Task ExportAsync()
        {
            IWorkbook? workbook = null;

            try
            {
                // 1. 先读取用户数据，避免文件对话框改变当前目录
                var userList = await Task.Run(
                    () => userManagerService.GetAllUser());

                if (userList == null || userList.Count == 0)
                {
                    Notification.warn(
                        this,
                        "提示",
                        "暂无用户数据可导出");

                    return;
                }

                // 2. 选择文件保存位置
                using var dialog = new SaveFileDialog
                {
                    Title = "导出用户Excel",

                    InitialDirectory = Path.Combine(
                        AppContext.BaseDirectory,
                        ExcelConstant.EXCEL_IE_PATH),

                    // 关闭窗口后恢复程序原来的工作目录
                    RestoreDirectory = true,

                    Filter = "Excel 工作簿 (*.xlsx)|*.xlsx|" +
                             "Excel 97-2003 工作簿 (*.xls)|*.xls",

                    DefaultExt = "xlsx",
                    AddExtension = true,

                    FileName =
                        $"用户数据_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx"
                };

                if (dialog.ShowDialog() != DialogResult.OK)
                    return;

                // 3. 根据扩展名创建工作簿
                string extension = Path.GetExtension(dialog.FileName);

                if (extension.Equals(
                        ".xls",
                        StringComparison.OrdinalIgnoreCase))
                {
                    workbook = new HSSFWorkbook();
                }
                else
                {
                    workbook = new XSSFWorkbook();
                }

                // 4. 创建工作表
                ISheet sheet = workbook.CreateSheet("User");

                // 5. 定义Excel表头
                string[] headers =
                {
            "用户编号",
            "用户昵称",
            "登录账号",
            "登录密码",
            "电子邮箱",
            "联系电话",
            "头像路径",
            "是否检测",
            "创建时间",
            "更新时间"
        };

                // 6. 创建表头样式
                IFont headerFont = workbook.CreateFont();
                headerFont.IsBold = true;

                ICellStyle headerStyle =
                    workbook.CreateCellStyle();

                headerStyle.SetFont(headerFont);

                // 7. 创建日期格式
                IDataFormat dataFormat =
                    workbook.CreateDataFormat();

                ICellStyle dateStyle =
                    workbook.CreateCellStyle();

                dateStyle.DataFormat =
                    dataFormat.GetFormat(
                        "yyyy-MM-dd HH:mm:ss");

                // 8. 创建文本格式
                // UserId必须使用文本，防止长数字丢失精度
                ICellStyle textStyle =
                    workbook.CreateCellStyle();

                textStyle.DataFormat =
                    dataFormat.GetFormat("@");

                // 9. 写入表头
                IRow headerRow = sheet.CreateRow(0);

                for (int i = 0; i < headers.Length; i++)
                {
                    NPOI.SS.UserModel.ICell headerCell =
                        headerRow.CreateCell(i);

                    headerCell.SetCellValue(headers[i]);
                    headerCell.CellStyle = headerStyle;
                }

                // 10. 写入用户数据
                for (int i = 0; i < userList.Count; i++)
                {
                    User user = userList[i];

                    // 第0行是表头，用户数据从第1行开始
                    IRow row = sheet.CreateRow(i + 1);

                    // 用户编号
                    NPOI.SS.UserModel.ICell idCell = row.CreateCell(0);
                    idCell.SetCellValue(
                        user.Id ?? string.Empty);
                    idCell.CellStyle = textStyle;

                    // 用户昵称
                    row.CreateCell(1).SetCellValue(
                        user.NickName ?? string.Empty);

                    // 登录账号
                    row.CreateCell(2).SetCellValue(
                        user.UserName ?? string.Empty);

                    // 登录密码
                    row.CreateCell(3).SetCellValue(
                        user.PassWord ?? string.Empty);

                    // 电子邮箱
                    row.CreateCell(4).SetCellValue(
                        user.Email ?? string.Empty);

                    // 联系电话
                    row.CreateCell(5).SetCellValue(
                        user.Phone ?? string.Empty);

                    // 头像路径
                    row.CreateCell(6).SetCellValue(
                        user.AvatarPath ?? string.Empty);

                    // 是否检测
                    row.CreateCell(7).SetCellValue(
                        user.IsDetected);

                    // 创建时间
                    NPOI.SS.UserModel.ICell createTimeCell =
                        row.CreateCell(8);

                    if (user.CreateTime != DateTime.MinValue)
                    {
                        createTimeCell.SetCellValue(
                            user.CreateTime);

                        createTimeCell.CellStyle =
                            dateStyle;
                    }

                    // 更新时间
                    NPOI.SS.UserModel.ICell updateTimeCell =
                        row.CreateCell(9);

                    if (user.UpdateTime != DateTime.MinValue)
                    {
                        updateTimeCell.SetCellValue(
                            user.UpdateTime);

                        updateTimeCell.CellStyle =
                            dateStyle;
                    }
                }

                // 11. 冻结第一行表头
                sheet.CreateFreezePane(0, 1);

                // 12. 自动调整列宽
                for (int i = 0; i < headers.Length; i++)
                {
                    sheet.AutoSizeColumn(i);
                }

                // 13. 写入Excel文件
                using (FileStream fileStream =
                       new FileStream(
                           dialog.FileName,
                           FileMode.Create,
                           FileAccess.Write))
                {
                    workbook.Write(fileStream);
                }

                Notification.success(
                    this,
                    "导出成功",
                    $"文件已保存到：{dialog.FileName}");
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.ToString(),
                    "导出失败",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                workbook?.Close();
            }
        }

        private void ImportAsync()
        {
            //1.创建对话框
            using var dlg = new OpenFileDialog
            {
                Title = "导入Excel",
                ShowHelp = true,
                InitialDirectory = ExcelConstant.EXCEL_IE_PATH,
                RestoreDirectory = true,
                //不要多选
                Multiselect = false,
                Filter = "Excel/CSV|*.xlsx;*.xls"
            };

            //if (dlg.ShowDialog() == DialogResult.OK)
            //{
            //    var (ok, msg, _) = await Digher.ImportUsers(dlg.FileName);
            //    Notification.info(this, ok ? "成功" : "失败", msg);
            //    if (ok) LoadData();
            //}

            //1.创建工作簿对象
            IWorkbook workbook = null;
            List<UserExcelDto> userExcelDtos = new List<UserExcelDto>();//
            if (dlg.ShowDialog() == DialogResult.OK)
            {

                using (FileStream fs = new FileStream(dlg.FileName, FileMode.OpenOrCreate, FileAccess.Read))
                {
                    if (Path.GetExtension(dlg.FileName) == "xls")
                    {
                        workbook = new HSSFWorkbook(fs); // .xls 格式
                    }
                    else
                    {
                        workbook = new XSSFWorkbook(fs); // .xlsx 格式
                    }

                    //读取excel
                    var sheet = workbook.GetSheet("User");
                    for(int i = 1;i <= sheet.LastRowNum; i++)
                    {
                        //拿到每一行的数据
                       IRow row = sheet.GetRow(i);
                        //
                        if (row == null) continue;
                        
                        userExcelDtos.Add(RowToUserDto(row));

                    }
                }
            }
            //集合控件都有一个数据源对象
            //绑定数据源对象  DataSource
            grdUsers.DataSource = userExcelDtos;
            Notification.success(this, "成功" , "导入成功");
        }

        #endregion

        private static bool GetCellBoolValue(NPOI.SS.UserModel.ICell cell)
        {
            var str = Convert.ToString(cell).ToUpper();
            return str == "TRUE" || str == "1";
        }

        //private static DateTime GetCellDateTimeValue(NPOI.SS.UserModel.ICell cell)
        //{
        //    if (cell == null)
        //        return DateTime.MinValue;

        //    return cell.CellType == CellType.Numeric &&
        //           DateUtil.IsCellDateFormatted(cell)
        //        ? cell.DateCellValue : DateTime.TryParse(GetCellStringValue(cell),out var dateTime)
        //        ? dateTime: DateTime.MinValue;
        //}



        //private static string GetCellStringValue(NPOI.SS.UserModel.ICell cell)
        //{
        //    if (cell == null)
        //        return string.Empty;

        //    cell.SetCellType(CellType.String);

        //    return cell.StringCellValue?.Trim() ?? string.Empty;
        //}


        private static DateTime? GetCellDateTimeValue(NPOI.SS.UserModel.ICell cell)
        {
            if (cell == null || cell.CellType == CellType.Blank)
                return null;

            // Excel 日期通常以数字形式保存
            if (cell.CellType == CellType.Numeric &&
                DateUtil.IsCellDateFormatted(cell))
            {
                return cell.DateCellValue;
            }

            // 兼容文本形式的日期
            string text = cell.ToString()?.Trim() ?? "";

            return DateTime.TryParse(text, out DateTime dateTime)
                ? dateTime
                : null;
        }

        /// <summary>
        /// Excel行转实体
        /// </summary>
        public static UserExcelDto RowToUserDto(IRow row)
            {
                if (row == null)
                    return null;

                var dto = new UserExcelDto();

                dto.UserId = Convert.ToString(row.GetCell(0));
                dto.NickName = Convert.ToString(row.GetCell(1));
                dto.UserName = Convert.ToString(row.GetCell(2));
                dto.PassWord = Convert.ToString(row.GetCell(3));
                dto.Email = Convert.ToString(row.GetCell(4));
                dto.Phone = Convert.ToString(row.GetCell(5));
                dto.AvatarPath = Convert.ToString(row.GetCell(6));
                dto.IsDetected = GetCellBoolValue(row.GetCell(7));
                dto.CreateTime = Convert.ToDateTime(GetCellDateTimeValue(row.GetCell(8)));
                dto.UpdateTime = Convert.ToDateTime(GetCellDateTimeValue(row.GetCell(9)));

                return dto;
        }


        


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

            if (r == null)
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

        /// <summary>
        /// 导入excel文件
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnExport_Click(object sender, EventArgs e)
        {
            //1.创建对话框

        }

        /// <summary>
        /// 导出excel文件
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnImport_Click(object sender, EventArgs e)
        {

        }
    }

}
