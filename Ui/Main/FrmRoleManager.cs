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


namespace day07_3_WMS系统_Antd_UI.NewFrm
{

    [Menu("角色管理MiniExcel", Icon = "👤", Order = 6, PermissionCode = "role:manager")]
    public partial class FrmRoleManager : Window
    {
        private PageResult pageModel { get; set; }

        private IRoleService roleService { get; set; }



        public FrmRoleManager()
        {
            InitializeComponent();
            if (IsDesignMode) return;
            pageModel = new PageResult();
            roleService = new RoleServiceImpl();  //注入角色服务
            //cmbStatus.SelectedIndex = 0;  // 默认选第一项"启用"


            InitGridColumns(); //初始化输出
            WireEvents(); //事件绑定
            //LoadData(); //数据加载
            LoadData();
        }

        //private void LoadMyData()
        //{
        //    // 1. 通过角色服务查出所有角色
        //    List<Role> roles = roleService.GetAllRoles();

        //    // 2. 绑定到表格
        //    grdUsers.DataSource = roles;

        //    // 3. 更新分页信息
        //    pageModel.Total = roles.Count;
        //    lblPageInfo.Text = $"共 {pageModel.Total} 条，第 {pageModel.Page}/{Math.Max(1, (pageModel.Total + pageModel.PageSize - 1) / pageModel.PageSize)} 页";
        //}

        private static bool IsDesignMode =>
            LicenseManager.UsageMode == LicenseUsageMode.Designtime;

        #region 初始化 输出

        private void InitGridColumns()
        {
            grdUsers.AutoGenerateColumns = false; //设置自增  这里关闭了 

            // 清空原有列
            grdUsers.Columns.Clear();

            // 角色 ID
            grdUsers.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "col_RoleId",
                HeaderText = "角色编号",
                DataPropertyName = "RoleId",
                Width = 160
            });

            // 角色名称
            grdUsers.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "col_RoleName",
                HeaderText = "角色名称",
                DataPropertyName = "RoleName",
                Width = 150
            });



            // 角色编码
            grdUsers.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "col_RoleCode",
                HeaderText = "角色编码",
                DataPropertyName = "RoleCode",
                Width = 120
            });

            // 角色描述
            grdUsers.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "col_RoleDesc",
                HeaderText = "角色描述",
                DataPropertyName = "RoleDesc",
                Width = 200
            });

            // 是否启用
            grdUsers.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "col_IsEnable",
                HeaderText = "是否启用",
                DataPropertyName = "IsEnable",
                Width = 80
            });

            // 创建时间
            grdUsers.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "col_CreateTime",
                HeaderText = "创建时间",
                DataPropertyName = "CreateTime",
                Width = 160
            });

            // 更新时间
            grdUsers.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "col_UpdateTime",
                HeaderText = "更新时间",
                DataPropertyName = "UpdateTime",
                Width = 160
            });

        }

        #endregion

        #region 事件绑定

        private void WireEvents()
        {
            //搜索
            btnSearch.Click += (s, e) => { pageModel.Page = 1; LoadData(); };
            //重置
            btnReset.Click += (s, e) => { txtSearchName.Text = ""; txtSearchCode.Text = ""; cmbStatus.SelectedIndex = 0; pageModel.Page = 1; LoadData(); };

            //新增按钮
            btnAdd.Click += (s, e) =>
            {
                // 打开角色编辑弹窗，传 null 表示新增模式
                FrmRoleEdit frmAdd = new FrmRoleEdit(null);
                frmAdd.FormClosed += (s, e) =>
                {
                    LoadData();  // 弹窗关闭后刷新列表
                };
                frmAdd.ShowDialog();
            };

            //编辑数据
            btnEdit.Click += (s, e) =>
            {
                // 获取选中行的 RoleId
                if (GetSelectedId() is string id)
                {
                    // 打开角色编辑弹窗，传 id 表示编辑模式
                    FrmRoleEdit frmEdit = new FrmRoleEdit(id);
                    frmEdit.FormClosed += (s, e) =>
                    {
                        LoadData();
                    };
                    frmEdit.ShowDialog();
                }
                else
                    Notification.warn(this, "提示", "请选择一条记录");
            };


            //分配权限
            btnAssignPermission.Click += (s, e) =>
            {
                // 1. 先获取当前选中的角色Id
                // 因为权限是分配给某一个角色的，所以必须先选中角色
                if (GetSelectedId() is string id)
                {
                    // 2. 打开角色权限分配窗口
                    // 把当前选中的角色Id传进去，FrmRolePermissionEdit里面就知道给哪个角色分配权限
                    FrmRolePermissionEdit frm = new FrmRolePermissionEdit(id);

                    // 3. 用 ShowDialog 打开弹窗
                    // 这样用户必须先保存或关闭分配权限窗口，才能回到角色管理页面
                    frm.ShowDialog();
                }
                else
                {
                    // 4. 如果用户没有选中角色，就给一个提示
                    Notification.warn(this, "提示", "请选择一条角色记录");
                }
            };

            //删除数据
            btnDelete.Click += (s, e) =>
            {
                if (GetSelectedId() is string id)
                {
                    // 调用角色服务删除角色
                    roleService.DeleteRoleById(id);
                    Notification.success(this, "成功", "删除角色成功");
                    LoadData();
                }
                else
                    Notification.warn(this, "提示", "请选择一条记录");
            };

            btnExport.Click += (s, e) => _ = ExportAsync();
            btnImport.Click += (s, e) => ImportAsync();
            btnRefresh.Click += (s, e) => LoadData(); //刷新角色列表
            //上一页
            btnPrev.Click += (s, e) => { if (pageModel.Page > 1) { pageModel.Page--; LoadData(); } };
            //下一页
            btnNext.Click += (s, e) => { if (pageModel.Page * pageModel.PageSize < pageModel.Total) { pageModel.Page++; LoadData(); } };
        }

        #endregion




        #region 数据加载

        private void LoadData()
        {
            // 当前表格统一使用 Rows.Add 手动显示数据。
            // 如果之前某处设置过 DataSource，这里先解除绑定。
            grdUsers.DataSource = null;

            //1.清空表格旧数据
            grdUsers.Rows.Clear();

            //2.取得全部角色
            var list = roleService.GetAllRoles(); //通过角色服务拿到所有角色信息

            var r = QueryRole(list, txtSearchName.Text.Trim(), txtSearchCode.Text.Trim(), cmbStatus.SelectedItem?.ToString(), pageModel.Page, pageModel.PageSize);

            if (r == null)
            {
                grdUsers.Rows.Clear(); //清空数据
                return;
            }

            pageModel.Total = r.Total;

            r.Rows = r.Rows.Distinct().ToList();
            // 3.逐个显示到表格
            foreach (var role in r.Rows)
            {
                grdUsers.Rows.Add(role.RoleId, role.RoleName, role.RoleCode, role.RoleDesc, role.IsEnable ? "启用" : "禁用", role.CreateTime.ToString("yyyy-MM-dd HH:mm:ss"), role.UpdateTime.ToString("yyyy-MM-dd HH:mm:ss"));
                //cmbStatus.SelectedItem = role.IsEnable ? "启用" : "禁用";

            }
            lblPageInfo.Text = $"共 {pageModel.Total} 条，第 {pageModel.Page}/{Math.Max(1, (pageModel.Total + pageModel.PageSize - 1) / pageModel.PageSize)} 页";
        }

        /// <summary>
        /// 查询角色信息
        /// </summary>
        /// <param name="listRole">所有角色信息</param>
        /// <param name="name">按角色名称搜索</param>
        /// <param name="code">按角色编码搜索</param>
        /// <param name="IsEnable">按启用状态筛选（"启用"/"禁用"）</param>
        /// <param name="page">当前是多少页</param>
        /// <param name="pageSize">每页显示多少条</param>
        PageResult<Role> QueryRole(List<Role> listRole, string? name, string? code, string? IsEnable, int page, int pageSize)
        {
            var q = listRole.AsEnumerable();

            if (!string.IsNullOrWhiteSpace(name))
                q = q.Where(r => r.RoleName.Contains(name));

            if (!string.IsNullOrWhiteSpace(code))
                q = q.Where(r => r.RoleCode.Contains(code));

            if (!string.IsNullOrWhiteSpace(IsEnable))
            {
                bool IsEnable1 = true;
                if (IsEnable == "启用")
                    IsEnable1 = true;    // "启用" → true
                else
                    IsEnable1 = false;   // "禁用" → false
                q = q.Where(r => r.IsEnable == IsEnable1);
            }

            var list = q.ToList();

            //理解 Rows = list.Skip((page - 1) * pageSize).Take(pageSize).ToList()
            //Skip：跳过几条数据
            // (page - 1) * pageSize)
            //Take:获取几条数据

            if (list.Count <= 0)
            {
                return null;
            }

            return new PageResult<Role>
            {
                Rows = list.Skip((page - 1) * pageSize).Take(pageSize).ToList(),
                Total = list.Count
            };
        }

        //获取选中行的id
        private string? GetSelectedId()
        {
            if (grdUsers.SelectedRows.Count > 0)
                return (string)grdUsers.SelectedRows[0].Cells["col_RoleId"].Value;  // 改成 col_RoleId
            return null;
        }

        #endregion



        #region 导入导出

        //导出方向：角色服务 → List<Role> → Excel
        private async Task ExportAsync()
        {
            try
            {
                // 1. 获取角色数据
                List<Role> roles = roleService.GetAllRoles();

                if (roles == null || roles.Count == 0)
                {
                    Notification.warn(this, "提示", "暂无角色数据可导出");
                    return;
                }


                // 3. 选择保存位置
                using SaveFileDialog dialog = new SaveFileDialog
                {
                    Title = "导出角色数据",
                    Filter = "Excel 工作簿 (*.xlsx)|*.xlsx",
                    DefaultExt = "xlsx",
                    AddExtension = true,
                    RestoreDirectory = true,
                    FileName = $"角色数据_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx"
                };

                if (dialog.ShowDialog() != DialogResult.OK)
                {
                    return;
                }

                // 4. 调用你已经写好的 MiniExcel 服务
                await Task.Run(() =>
                {
                    MiniExcelHelper.ExportToFile(dialog.FileName, roles);
                });

                Notification.success(
                    this,
                    "导出成功",
                    $"文件已保存到：{dialog.FileName}");
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "导出失败",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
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
                CheckFileExists = true,
                Filter = "Excel工作簿 (*.xlsx;*.xls)|*.xlsx;*.xls"
            };


            // 必须先显示窗口，让用户选择文件
            if (dlg.ShowDialog() != DialogResult.OK)
            {
                return;
            }

            try
            {
                //IEnumerable<UserExcelDto> userExcelDtos;
                // 这里导入的是“角色表”，所以必须指定 Excel 里的 Role 工作表。
                // 如果不指定 sheetName，MiniExcel 默认会读取第一张表 User，导致 Role 字段匹配不上。
                List<Role> roleList = MiniExcelHelper.BatchUploadImport<Role>(dlg.FileName, ExcelSheetNames.ROLE);

                //grdUsers.DataSource = roleList;
                // 导入后也用手动添加行，避免 DataSource 和 Rows.Add 混用。
                grdUsers.DataSource = null;
                grdUsers.Rows.Clear();

                foreach (var role in roleList)
                {
                    grdUsers.Rows.Add(
                        role.RoleId,
                        role.RoleName,
                        role.RoleCode,
                        role.RoleDesc,
                        role.IsEnable ? "启用" : "禁用",
                        role.CreateTime.ToString("yyyy-MM-dd HH:mm:ss"),
                        role.UpdateTime.ToString("yyyy-MM-dd HH:mm:ss")
                    );
                }

                Notification.success(
                    this,
                    "成功",
                    $"成功导入 {roleList.Count()} 条数据");
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.ToString(),
                    "导入失败",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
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

            ////加载角色信息
            //var list = roleService.GetAllRoles(); //通过角色服务拿到所有角色信息

            //var r = QueryRole(list, txtSearchName.Text.Trim(), txtSearchCode.Text.Trim(), cmbStatus.SelectedItem.ToString(), pageModel.Page, pageModel.PageSize);

            //if (r == null)
            //{
            //    //原先的所有数据都清空了
            //    grdUsers.Rows.Clear();
            //    return;
            //}

            //pageModel.Total = r.Total;
            ////原先的所有数据都清空了
            //grdUsers.Rows.Clear();
            //foreach (var role in r.Rows)
            //{
            //    grdUsers.Rows.Add(role.RoleId, role.RoleName, role.RoleCode, role.RoleDesc, role.IsEnable ? "启用" : "禁用", role.CreateTime.ToString("yyyy-MM-dd HH:mm:ss"), role.UpdateTime.ToString("yyyy-MM-dd HH:mm:ss"));
            //    //cmbStatus.SelectedItem = role.IsEnable ? "启用" : "禁用";
            //}
            //lblPageInfo.Text = $"共 {pageModel.Total} 条，第 {pageModel.Page}/{Math.Max(1, (pageModel.Total + pageModel.PageSize - 1) / pageModel.PageSize)} 页";


            pageModel.Page = 1;
            LoadData();
        }

        
    }

}
