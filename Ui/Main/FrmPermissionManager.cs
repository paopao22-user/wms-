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

    [Menu("权限管理MiniExcel", Icon = "👤", Order = 7, PermissionCode = "permission:manager")]
    public partial class FrmPermissionManager : Window
    {
        private PageResult pageModel { get; set; }

        /// <summary>
        /// 权限服务：页面只通过它操作 Permission sheet，
        /// 不直接读写 Excel。
        /// </summary>
        private IPermissionService permissionService { get; set; }



        public FrmPermissionManager()
        {
            InitializeComponent();
            if (IsDesignMode) return;
            pageModel = new PageResult();
            permissionService = new PermissionServiceImpl();  //注入权限服务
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

            // 权限 ID
            grdUsers.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "col_PermissionId",
                HeaderText = "权限编号",
                DataPropertyName = "PermissionId",
                Width = 160
            });

            // 权限名称
            grdUsers.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "col_PermissionName",
                HeaderText = "权限名称",
                DataPropertyName = "PermissionName",
                Width = 150
            });

            // 权限编码
            grdUsers.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "col_PermissionCode",
                HeaderText = "权限编码",
                DataPropertyName = "PermissionCode",
                Width = 140
            });

            // 权限类型
            grdUsers.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "col_PermissionType",
                HeaderText = "权限类型",
                DataPropertyName = "PermissionType",
                Width = 100
            });

            // 权限描述
            grdUsers.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "col_PermissionDesc",
                HeaderText = "权限描述",
                DataPropertyName = "PermissionDesc",
                Width = 200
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
                // 打开权限编辑弹窗，传 null 表示新增模式
                FrmPermissionEdit frmAdd = new FrmPermissionEdit(null);
                frmAdd.FormClosed += (s, e) =>
                {
                    LoadData();  // 弹窗关闭后刷新权限列表
                };
                frmAdd.ShowDialog();
            };

            //编辑数据
            btnEdit.Click += (s, e) =>
            {
                // 获取选中行的 PermissionId
                if (GetSelectedId() is string id)
                {
                    // 打开权限编辑弹窗，传 id 表示编辑模式
                    FrmPermissionEdit frmEdit = new FrmPermissionEdit(id);
                    frmEdit.FormClosed += (s, e) =>
                    {
                        LoadData();
                    };
                    frmEdit.ShowDialog();
                }
            };

                //删除数据
                btnDelete.Click += (s, e) =>
                {
                    if (GetSelectedId() is string id)
                    {
                        // 调用权限服务，按权限 ID 软删除权限
                        permissionService.DeletePermissionById(id);
                        Notification.success(this, "成功", "删除权限成功");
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

            // 2. 通过权限服务拿到所有未删除权限
            List<Permission> list = permissionService.GetAllPermissions();

            // 3. 根据搜索条件分页查询
            var r = QueryPermission(list, txtSearchName.Text.Trim(), txtSearchCode.Text.Trim(), cmbStatus.SelectedItem?.ToString(), pageModel.Page, pageModel.PageSize);

            if (r == null)
            {
                pageModel.Total = 0;
                lblPageInfo.Text = "共 0 条，第 1/1 页";
                return;
            }

            pageModel.Total = r.Total;

            r.Rows = r.Rows.Distinct().ToList();
            // 3.逐个显示到表格
            foreach (var permission in r.Rows)
            {
                grdUsers.Rows.Add(permission.PermissionId, permission.PermissionName, permission.PermissionCode, permission.PermissionType, 
                permission.PermissionDesc, permission.IsEnable ? "启用" : "禁用", permission.CreateTime.ToString("yyyy-MM-dd HH:mm:ss"), 
                permission.UpdateTime.ToString("yyyy-MM-dd HH:mm:ss"));
                //cmbStatus.SelectedItem = role.IsEnable ? "启用" : "禁用";

            }
            lblPageInfo.Text = $"共 {pageModel.Total} 条，第 {pageModel.Page}/{Math.Max(1, (pageModel.Total + pageModel.PageSize - 1) / pageModel.PageSize)} 页";
        }

        /// <summary>
        /// 查询权限信息
        /// </summary>
        /// <param name="listPermission">所有权限信息</param>
        /// <param name="name">按权限名称搜索</param>
        /// <param name="code">按权限编码搜索</param>
        /// <param name="isEnable">按启用状态筛选："启用" / "禁用"</param>
        PageResult<Permission> QueryPermission(List<Permission> listPermission, string? name, string? code, string? isEnable, int page, int pageSize)
        {
            var q = listPermission.AsEnumerable();

            if (!string.IsNullOrWhiteSpace(name))
                q = q.Where(p => p.PermissionName.Contains(name));

            if (!string.IsNullOrWhiteSpace(code))
                q = q.Where(p => p.PermissionCode.Contains(code));

            if (!string.IsNullOrWhiteSpace(isEnable))
            {
                bool enableValue = isEnable == "启用";
                q = q.Where(p => p.IsEnable == enableValue);
            }

            var list = q.ToList();

            if (list.Count <= 0)
            {
                return null;
            }

            return new PageResult<Permission>
            {
                Rows = list.Skip((page - 1) * pageSize).Take(pageSize).ToList(),
                Total = list.Count
            };
        }

        //获取选中行的id
        private string? GetSelectedId()
        {
            if (grdUsers.SelectedRows.Count > 0)
            {
                return (string)grdUsers.SelectedRows[0].Cells["col_PermissionId"].Value;
            }

            return null;
        }

        #endregion



        #region 导入导出

        //导出方向：权限服务 → List<Permission> → Excel
        private async Task ExportAsync()
        {
            try
            {
                // 1. 获取权限数据
                List<Permission> permissions = permissionService.GetAllPermissions();

                if (permissions == null || permissions.Count == 0)
                {
                    Notification.warn(this, "提示", "暂无权限数据可导出");
                    return;
                }


                // 3. 选择保存位置
                using SaveFileDialog dialog = new SaveFileDialog
                {
                    Title = "导出权限数据",
                    Filter = "Excel 工作簿 (*.xlsx)|*.xlsx",
                    DefaultExt = "xlsx",
                    AddExtension = true,
                    RestoreDirectory = true,
                    FileName = $"权限数据_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx"
                };

                if (dialog.ShowDialog() != DialogResult.OK)
                {
                    return;
                }

                // 4. 调用你已经写好的 MiniExcel 服务
                await Task.Run(() =>
                {
                    MiniExcelHelper.ExportToFile(dialog.FileName, permissions);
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
                /// 这里导入的是“权限表”，所以必须指定 Excel 里的 Permission 工作表。
                List<Permission> permissionList = MiniExcelHelper.BatchUploadImport<Permission>(
                    dlg.FileName,ExcelSheetNames.PERMISSION);

                //grdUsers.DataSource = roleList;
                // 导入后也用手动添加行，避免 DataSource 和 Rows.Add 混用。
                grdUsers.DataSource = null;
                grdUsers.Rows.Clear();

                foreach (var permission in permissionList)
                {
                    grdUsers.Rows.Add(
                        permission.PermissionId,
                        permission.PermissionName,
                        permission.PermissionCode,
                        permission.PermissionType,
                        permission.PermissionDesc,
                        permission.IsEnable ? "启用" : "禁用",
                        permission.CreateTime.ToString("yyyy-MM-dd HH:mm:ss"),
                        permission.UpdateTime.ToString("yyyy-MM-dd HH:mm:ss")
                    );
                }

                Notification.success(
                    this,
                    "成功",
                    $"成功导入 {permissionList.Count()} 条数据");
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
