using System.Data;
using System.Text.RegularExpressions;
using AntdUI;
using day07_3_WMS系统_Antd_UI.NewFrm;
using day07_3_WMS系统_Antd_UI.Ui.Main;
using day07_3_WMS系统_Antd_UI.Utils;

namespace day07_3_WMS系统_Antd_UI
{
    // ═══════════════════════════════════════════════════════
    //  Data Models
    // ═══════════════════════════════════════════════════════

    public class UserModel
    {
        public int Id { get; set; }
        public string Username { get; set; } = "";
        public string Phone { get; set; } = "";
        public string Email { get; set; } = "";
        public string Role { get; set; } = "";
        public string Dept { get; set; } = "";
        public string Status { get; set; } = "启用";
        public DateTime CreateTime { get; set; } = DateTime.Now;
    }

    public class PermissionModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string Code { get; set; } = "";
        public string Path { get; set; } = "";
        public string Icon { get; set; } = "";
        public int Sort { get; set; }
        public int ParentId { get; set; }
        public string Status { get; set; } = "启用";
    }

    public class RoleModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string Description { get; set; } = "";
        public string Status { get; set; } = "启用";
        public DateTime CreateTime { get; set; } = DateTime.Now;
        public List<int> PermissionIds { get; set; } = new();
    }

    public class InboundModel
    {
        public int Id { get; set; }
        public string OrderNo { get; set; } = "";
        public string Supplier { get; set; } = "";
        public string Warehouse { get; set; } = "";
        public int ItemCount { get; set; }
        public decimal TotalAmount { get; set; }
        public string Creator { get; set; } = "";
        public string Status { get; set; } = "待审核";
        public DateTime CreateTime { get; set; } = DateTime.Now;
    }

    public class ReceiveModel
    {
        public int Id { get; set; }
        public string OrderNo { get; set; } = "";
        public string Supplier { get; set; } = "";
        public string Material { get; set; } = "";
        public int Quantity { get; set; }
        public string CheckStatus { get; set; } = "未验收";
        public string ShelfStatus { get; set; } = "未上架";
        public DateTime CreateTime { get; set; } = DateTime.Now;
    }

    public class OutboundModel
    {
        public int Id { get; set; }
        public string OrderNo { get; set; } = "";
        public string Dept { get; set; } = "";
        public string Material { get; set; } = "";
        public int Quantity { get; set; }
        public decimal TotalAmount { get; set; }
        public string Status { get; set; } = "待拣货";
        public string Creator { get; set; } = "";
        public DateTime CreateTime { get; set; } = DateTime.Now;
    }

    public class InventoryCheckModel
    {
        public int Id { get; set; }
        public string OrderNo { get; set; } = "";
        public string Warehouse { get; set; } = "";
        public string Material { get; set; } = "";
        public int BookQty { get; set; }
        public int ActualQty { get; set; }
        public int DiffQty => ActualQty - BookQty;
        public string Status { get; set; } = "待盘点";
        public DateTime CreateTime { get; set; } = DateTime.Now;
    }

    /// <summary>
    /// 分页对象
    /// </summary>
    /// <typeparam name = "T" ></ typeparam >
    public class PageResult<T>
    {
        public List<T> Rows { get; set; } = new();
        public int Total { get; set; }
    }

    // ═══════════════════════════════════════════════════════
    //  Digher — 业务逻辑
    // ═══════════════════════════════════════════════════════

    public static partial class Digher
    {
        private static readonly string RememberFilePath =
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "remember.dat");

        #region Login

        public static (bool Valid, string Message) ValidateLoginForm(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username)) return (false, "请输入用户名");
            if (string.IsNullOrWhiteSpace(password)) return (false, "请输入密码");
            return (true, "");
        }

        public static async Task<(bool Success, string Message)> LoginAsync(string username, string password)
        {
            await Task.Delay(800);
            if (username == "admin" && password == "123456")
                return (true, "欢迎使用WMS仓库管理系统！");
            return (false, "用户名或密码错误");
        }

        #endregion

        #region RememberMe

        public static void SaveRememberMe(string u, string p)
        {
            try { File.WriteAllText(RememberFilePath, Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes($"{u}|{p}"))); }
            catch { }
        }
        public static (string, string) LoadRememberMe()
        {
            try
            {
                if (!File.Exists(RememberFilePath)) return ("", "");
                var t = System.Text.Encoding.UTF8.GetString(Convert.FromBase64String(File.ReadAllText(RememberFilePath)));
                var parts = t.Split('|', 2);
                return parts.Length == 2 ? (parts[0], parts[1]) : ("", "");
            }
            catch { return ("", ""); }
        }
        public static void ClearRememberMe() { try { File.Delete(RememberFilePath); } catch { } }

        #endregion

        #region Register

        public static (bool Valid, string Message) ValidateRegisterForm(string username, string phone, string pwd, string pwd2, string code, string email)
        {
            if (string.IsNullOrWhiteSpace(username)) return (false, "请输入用户名");
            if (string.IsNullOrWhiteSpace(phone)) return (false, "请输入手机号");
            if (!PhoneRegex().IsMatch(phone)) return (false, "手机号格式不正确");
            if (string.IsNullOrWhiteSpace(pwd)) return (false, "请输入密码");
            if (pwd.Length < 6) return (false, "密码长度不能少于6位");
            if (string.IsNullOrWhiteSpace(pwd2)) return (false, "请确认密码");
            if (pwd != pwd2) return (false, "两次输入的密码不一致");
            if (string.IsNullOrWhiteSpace(code)) return (false, "请输入验证码");
            if(!CheckUtil.IsEmail(email)) return(false, "请输入邮箱地址");

            return (true, "");
        }

        public static async Task<(bool, string)> RegisterAsync(string username, string phone, string password)
        {
            await Task.Delay(1500);
            return (true, "注册成功！即将返回登录");
        }

        public static (bool, string) SendVerificationCode(string phone)
        {
            if (string.IsNullOrWhiteSpace(phone)) return (false, "请先输入手机号");
            if (!PhoneRegex().IsMatch(phone)) return (false, "手机号格式不正确");
            return (true, $"验证码已发送至 {phone}");
        }

        public static System.Windows.Forms.Timer CreateCountdownTimer(int seconds, AntdUI.Button btn)
        {
            int cd = seconds;
            //button原来的文本
            var orig = btn.Text;
            //禁用按钮，并显示倒计时
            btn.Enabled = false;
            //文本变成剩余多少秒
            btn.Text = $"剩余{cd}s";
            //注册计时器对象
            var t = new System.Windows.Forms.Timer { Interval = 1000 };
            //
            t.Tick += (s, e) =>
            {
                cd--;
                if (cd <= 0) 
                {   t.Stop(); 
                    t.Dispose(); 
                    btn.Enabled = true; 
                    btn.Text = orig; }
                else btn.Text = $"{cd}s";
            };
            t.Start();
            return t;
        }

        #endregion

        #region User Management

        private static readonly List<UserModel> _mockUsers = new()
    {
        new(){ Id=1, Username="admin", Phone="13800000001", Email="admin@wms.com", Role="超级管理员", Dept="技术部", Status="启用", CreateTime=DateTime.Now.AddDays(-30) },
        new(){ Id=2, Username="zhangsan", Phone="13800000002", Email="zs@wms.com", Role="仓库管理员", Dept="仓储部", Status="启用", CreateTime=DateTime.Now.AddDays(-20) },
        new(){ Id=3, Username="lisi", Phone="13800000003", Email="ls@wms.com", Role="操作员", Dept="物流部", Status="启用", CreateTime=DateTime.Now.AddDays(-10) },
        new(){ Id=4, Username="wangwu", Phone="13800000004", Email="ww@wms.com", Role="操作员", Dept="仓储部", Status="禁用", CreateTime=DateTime.Now.AddDays(-5) },
    };

        public static PageResult<UserModel> QueryUsers(string? name, string? phone, string? status, int page, int pageSize)
        {
            var q = _mockUsers.AsEnumerable();
            if (!string.IsNullOrWhiteSpace(name)) q = q.Where(u => u.Username.Contains(name));
            if (!string.IsNullOrWhiteSpace(phone)) q = q.Where(u => u.Phone.Contains(phone));
            if (!string.IsNullOrWhiteSpace(status)) q = q.Where(u => u.Status == status);
            var list = q.ToList();
            return new PageResult<UserModel> { Rows = list.Skip((page - 1) * pageSize).Take(pageSize).ToList(), Total = list.Count };
        }

        public static (bool, string) SaveUser(UserModel user, bool isNew)
        {
            if (isNew) { user.Id = _mockUsers.Count + 1; _mockUsers.Add(user); return (true, "新增用户成功"); }
            var exist = _mockUsers.FirstOrDefault(u => u.Id == user.Id);
            if (exist == null) return (false, "用户不存在");
            exist.Username = user.Username; exist.Phone = user.Phone; exist.Email = user.Email;
            exist.Role = user.Role; exist.Dept = user.Dept; exist.Status = user.Status;
            return (true, "编辑用户成功");
        }

        public static (bool, string) DeleteUser(int id) { _mockUsers.RemoveAll(u => u.Id == id); return (true, "删除成功"); }

        public static async Task<(bool, string, DataTable?)> ImportUsers(string filePath)
        {
            await Task.Delay(500);
            var dt = new DataTable();
            dt.Columns.Add("用户名"); dt.Columns.Add("手机号"); dt.Columns.Add("邮箱");
            dt.Rows.Add("import_user1", "13900000001", "iu1@wms.com");
            dt.Rows.Add("import_user2", "13900000002", "iu2@wms.com");
            return (true, "导入成功，共 2 条", dt);
        }

        public static async Task<(bool, string, byte[]?)> ExportUsers(List<int>? ids)
        {
            await Task.Delay(300);
            var csv = "ID,用户名,手机号,邮箱,角色,部门,状态\n" + string.Join("\n", _mockUsers.Select(u => $"{u.Id},{u.Username},{u.Phone},{u.Email},{u.Role},{u.Dept},{u.Status}"));
            return (true, "导出成功", System.Text.Encoding.UTF8.GetBytes(csv));
        }

        #endregion

        #region Permission Management

        private static readonly List<PermissionModel> _mockPerms = new()
    {
        new(){ Id=1, Name="系统管理", Code="system", Path="/system", Sort=1, ParentId=0 },
        new(){ Id=2, Name="用户管理", Code="system:user", Path="/system/user", Sort=1, ParentId=1 },
        new(){ Id=3, Name="权限管理", Code="system:perm", Path="/system/perm", Sort=2, ParentId=1 },
        new(){ Id=4, Name="角色管理", Code="system:role", Path="/system/role", Sort=3, ParentId=1 },
        new(){ Id=5, Name="WMS管理", Code="wms", Path="/wms", Sort=2, ParentId=0 },
    };

        public static List<PermissionModel> GetPermissionTree() => _mockPerms;

        public static (bool, string) SavePermission(PermissionModel perm, bool isNew)
        {
            if (isNew) { perm.Id = _mockPerms.Count + 1; _mockPerms.Add(perm); }
            else { var e = _mockPerms.FirstOrDefault(p => p.Id == perm.Id); if (e != null) { e.Name = perm.Name; e.Code = perm.Code; e.Path = perm.Path; e.Sort = perm.Sort; e.ParentId = perm.ParentId; } }
            return (true, isNew ? "新增权限成功" : "编辑权限成功");
        }

        public static (bool, string) DeletePermission(int id) { _mockPerms.RemoveAll(p => p.Id == id); return (true, "删除成功"); }

        #endregion

        #region Role Management

        private static readonly List<RoleModel> _mockRoles = new()
    {
        new(){ Id=1, Name="超级管理员", Description="拥有所有权限", Status="启用", CreateTime=DateTime.Now.AddDays(-30), PermissionIds= new(){1,2,3,4,5} },
        new(){ Id=2, Name="仓库管理员", Description="仓库模块全部权限", Status="启用", CreateTime=DateTime.Now.AddDays(-20), PermissionIds= new(){5} },
    };

        public static PageResult<RoleModel> QueryRoles(string? name, string? status, int page, int pageSize)
        {
            var q = _mockRoles.AsEnumerable();
            if (!string.IsNullOrWhiteSpace(name)) q = q.Where(r => r.Name.Contains(name));
            if (!string.IsNullOrWhiteSpace(status)) q = q.Where(r => r.Status == status);
            var list = q.ToList();
            return new PageResult<RoleModel> { Rows = list.Skip((page - 1) * pageSize).Take(pageSize).ToList(), Total = list.Count };
        }

        public static (bool, string) SaveRole(RoleModel role, bool isNew)
        {
            if (isNew) { role.Id = _mockRoles.Count + 1; role.CreateTime = DateTime.Now; _mockRoles.Add(role); return (true, "新增角色成功"); }
            var e = _mockRoles.FirstOrDefault(r => r.Id == role.Id);
            if (e == null) return (false, "角色不存在");
            e.Name = role.Name; e.Description = role.Description; e.Status = role.Status; e.PermissionIds = role.PermissionIds;
            return (true, "编辑角色成功");
        }

        public static (bool, string) DeleteRole(int id) { _mockRoles.RemoveAll(r => r.Id == id); return (true, "删除成功"); }

        #endregion

        #region Inbound Management

        private static readonly List<InboundModel> _mockInbounds = new()
    {
        new(){ Id=1, OrderNo="IN202401001", Supplier="供应商A", Warehouse="1号仓库", ItemCount=5, TotalAmount=12800, Creator="admin", Status="已审核", CreateTime=DateTime.Now.AddDays(-5) },
        new(){ Id=2, OrderNo="IN202401002", Supplier="供应商B", Warehouse="2号仓库", ItemCount=3, TotalAmount=5600, Creator="zhangsan", Status="待审核", CreateTime=DateTime.Now.AddDays(-2) },
    };

        public static PageResult<InboundModel> QueryInbounds(string? no, string? supplier, string? status, int page, int pageSize)
        {
            var q = _mockInbounds.AsEnumerable();
            if (!string.IsNullOrWhiteSpace(no)) q = q.Where(o => o.OrderNo.Contains(no));
            if (!string.IsNullOrWhiteSpace(supplier)) q = q.Where(o => o.Supplier.Contains(supplier));
            if (!string.IsNullOrWhiteSpace(status)) q = q.Where(o => o.Status == status);
            var list = q.ToList();
            return new PageResult<InboundModel> { Rows = list.Skip((page - 1) * pageSize).Take(pageSize).ToList(), Total = list.Count };
        }

        public static (bool, string) SaveInbound(InboundModel o, bool isNew)
        {
            o.OrderNo = $"IN{DateTime.Now:yyyyMMdd}{_mockInbounds.Count + 1:D03}";
            o.CreateTime = DateTime.Now;
            if (isNew) { o.Id = _mockInbounds.Count + 1; _mockInbounds.Add(o); }
            return (true, isNew ? "入库单创建成功" : "入库单更新成功");
        }

        public static (bool, string) DeleteInbound(int id) { _mockInbounds.RemoveAll(o => o.Id == id); return (true, "删除成功"); }

        #endregion

        #region Receive Management

        private static readonly List<ReceiveModel> _mockReceives = new()
    {
        new(){ Id=1, OrderNo="RC202401001", Supplier="供应商A", Material="物料A-001", Quantity=100, CheckStatus="已验收", ShelfStatus="已上架", CreateTime=DateTime.Now.AddDays(-3) },
        new(){ Id=2, OrderNo="RC202401002", Supplier="供应商B", Material="物料B-002", Quantity=50, CheckStatus="未验收", ShelfStatus="未上架", CreateTime=DateTime.Now.AddDays(-1) },
    };

        public static PageResult<ReceiveModel> QueryReceives(string? no, string? supplier, string? status, int page, int pageSize)
        {
            var q = _mockReceives.AsEnumerable();
            if (!string.IsNullOrWhiteSpace(no)) q = q.Where(o => o.OrderNo.Contains(no));
            if (!string.IsNullOrWhiteSpace(supplier)) q = q.Where(o => o.Supplier.Contains(supplier));
            if (!string.IsNullOrWhiteSpace(status)) q = q.Where(o => o.CheckStatus == status);
            var list = q.ToList();
            return new PageResult<ReceiveModel> { Rows = list.Skip((page - 1) * pageSize).Take(pageSize).ToList(), Total = list.Count };
        }

        public static (bool, string) CheckReceive(int id, bool pass)
        {
            var r = _mockReceives.FirstOrDefault(o => o.Id == id);
            if (r == null) return (false, "收货单不存在");
            r.CheckStatus = pass ? "已验收" : "不合格";
            return (true, pass ? "验收通过" : "已标记为不合格");
        }

        #endregion

        #region Outbound Management

        private static readonly List<OutboundModel> _mockOutbounds = new()
    {
        new(){ Id=1, OrderNo="OUT202401001", Dept="生产部", Material="物料A-001", Quantity=20, TotalAmount=5000, Status="已发货", Creator="admin", CreateTime=DateTime.Now.AddDays(-4) },
        new(){ Id=2, OrderNo="OUT202401002", Dept="研发部", Material="物料C-003", Quantity=5, TotalAmount=1200, Status="待拣货", Creator="zhangsan", CreateTime=DateTime.Now.AddDays(-2) },
    };

        public static PageResult<OutboundModel> QueryOutbounds(string? no, string? dept, string? status, int page, int pageSize)
        {
            var q = _mockOutbounds.AsEnumerable();
            if (!string.IsNullOrWhiteSpace(no)) q = q.Where(o => o.OrderNo.Contains(no));
            if (!string.IsNullOrWhiteSpace(dept)) q = q.Where(o => o.Dept.Contains(dept));
            if (!string.IsNullOrWhiteSpace(status)) q = q.Where(o => o.Status == status);
            var list = q.ToList();
            return new PageResult<OutboundModel> { Rows = list.Skip((page - 1) * pageSize).Take(pageSize).ToList(), Total = list.Count };
        }

        public static (bool, string) UpdateOutboundStatus(int id, string newStatus)
        {
            var o = _mockOutbounds.FirstOrDefault(x => x.Id == id);
            if (o == null) return (false, "出库单不存在");
            o.Status = newStatus;
            return (true, $"状态已更新为「{newStatus}」");
        }

        #endregion

        #region Inventory Check

        private static readonly List<InventoryCheckModel> _mockChecks = new()
    {
        new(){ Id=1, OrderNo="CHK202401001", Warehouse="1号仓库", Material="物料A-001", BookQty=100, ActualQty=98, Status="已确认", CreateTime=DateTime.Now.AddDays(-7) },
        new(){ Id=2, OrderNo="CHK202401002", Warehouse="2号仓库", Material="物料B-002", BookQty=200, ActualQty=0, Status="待盘点", CreateTime=DateTime.Now.AddDays(-1) },
    };

        public static PageResult<InventoryCheckModel> QueryChecks(string? no, string? warehouse, string? status, int page, int pageSize)
        {
            var q = _mockChecks.AsEnumerable();
            if (!string.IsNullOrWhiteSpace(no)) q = q.Where(o => o.OrderNo.Contains(no));
            if (!string.IsNullOrWhiteSpace(warehouse)) q = q.Where(o => o.Warehouse.Contains(warehouse));
            if (!string.IsNullOrWhiteSpace(status)) q = q.Where(o => o.Status == status);
            var list = q.ToList();
            return new PageResult<InventoryCheckModel> { Rows = list.Skip((page - 1) * pageSize).Take(pageSize).ToList(), Total = list.Count };
        }

        public static (bool, string) SaveCheck(InventoryCheckModel o) { return (true, "盘点结果已保存"); }
        public static (bool, string) ConfirmCheck(int id) { return (true, "盘点盈亏已确认，库存已更新"); }

        #endregion

        #region Print

        public static async Task<(bool, string, byte[]?)> PrintDocument(string docType, string docNo)
        {
            await Task.Delay(600);
            var html = $"<html><body><h2>{docType} - {docNo}</h2><p>单号: {docNo}</p><p>打印时间: {DateTime.Now:yyyy-MM-dd HH:mm:ss}</p></body></html>";
            return (true, "渲染成功", System.Text.Encoding.UTF8.GetBytes(html));
        }

        public static async Task<(bool, string, byte[]?)> ExportPdf(string docType, string docNo)
        {
            await Task.Delay(800);
            return (true, "PDF导出成功", new byte[1024]);
        }

        #endregion

        #region Dify Chat

        public static async IAsyncEnumerable<string> AskDify(string question, string conversationId)
        {
            await Task.Delay(500);
            var responses = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["库存"] = "当前总库存为 12,846 件，其中 1号仓库 5,230 件，2号仓库 4,810 件，3号仓库 2,806 件。",
                ["入库"] = "入库流程：1. 创建入库单 → 2. 供应商送货 → 3. 质检验收 → 4. 上架入库 → 5. 审核确认。",
                ["出库"] = "出库流程：1. 创建出库单 → 2. 拣货下架 → 3. 复核确认 → 4. 发货出库 → 5. 审核完成。",
                ["盘点"] = "盘点流程：1. 创建盘点单 → 2. 开始盘点 → 3. 录入实际数量 → 4. 计算盈亏 → 5. 确认更新库存。",
            };
            string answer = "您好，我是 WMS 智能助手，有什么可以帮您的？";
            foreach (var kv in responses)
                if (question.Contains(kv.Key)) { answer = kv.Value; break; }
            // Simulate streaming
            var words = answer.ToCharArray();
            for (int i = 0; i < words.Length; i += 2)
            {
                yield return new string(words, i, Math.Min(2, words.Length - i));
                await Task.Delay(30);
            }
        }

        #endregion

        #region Dashboard Charts

        public static (int total, int inbound, int outbound, int alert) GetDashboardStats()
            => (12846, 358, 267, 45);

        public static List<(string Month, int Inbound, int Outbound)> GetChartMonthlyComparison()
            => new() { ("1月", 320, 280), ("2月", 280, 250), ("3月", 350, 300), ("4月", 400, 350), ("5月", 380, 320), ("6月", 420, 380) };

        public static List<(string Category, int Value)> GetChartCategoryPie()
            => new() { ("电子元件", 45), ("机械零件", 30), ("包装材料", 15), ("化工原料", 10) };

        public static List<(string Day, int In, int Out)> GetChart7DayTrend()
            => new() { ("周一", 52, 38), ("周二", 48, 42), ("周三", 55, 35), ("周四", 60, 40), ("周五", 45, 50), ("周六", 30, 20), ("周日", 25, 15) };

        #endregion

        #region Module Factory

        public static Form CreateModuleForm(string menuKey) => menuKey switch
        {
            "首页" => new FrmHome(),
            "用户管理" => new FrmUserManager1(),
            //"权限管理" => new FrmPermissionManage(),
            //"角色管理" => new FrmRoleManage(),
            //"数据可视化" => new FrmHome(), // 复用首页
            //"入库管理" => new FrmInbound(),
            //"收货管理" => new FrmReceive(),
            //"出库管理" => new FrmOutbound(),
            //"月底盘点" => new FrmInventoryCheck(),
            //"打印功能" => new FrmPrint(),
            //"Dify问答" => new FrmDifyChat(),
            _ => new FrmHome()
        };

        #endregion

        #region UI Helpers

        public static async Task ShakeControl(Control c)
        {
            var orig = c.Location;
            for (int i = 0; i < 5; i++) { c.Location = new Point(orig.X + 5, orig.Y); await Task.Delay(20); c.Location = new Point(orig.X - 5, orig.Y); await Task.Delay(20); }
            c.Location = orig;
        }

        public static void SetupInputFocusEffect(Input input)
        {
            input.Enter += (s, e) => input.BorderColor = Color.FromArgb(24, 144, 255);
            input.Leave += (s, e) => input.BorderColor = Color.FromArgb(217, 217, 217);
        }

        public static void SetupFloatButton(Form form)
        {
            var btns = new FloatButton.ConfigBtn[]
            {
            new("帮助文档") { IconSvg = Icon_Help, Type = TTypeMini.Default },
            new("联系管理员") { IconSvg = Icon_Contact, Type = TTypeMini.Default },
            new("关于系统") { IconSvg = Icon_About, Type = TTypeMini.Default },
            };
            FloatButton.open(form, btns, btn =>
            {
                var msgs = new Dictionary<string, (string, string)>
                {
                    ["帮助文档"] = ("WMS仓库管理系统", "使用手册请访问 help.wms.com"),
                    ["联系管理员"] = ("联系管理员", "邮箱：admin@wms.com"),
                    ["关于系统"] = ("关于系统", "WMS v1.0 — 仓库管理系统"),
                };
                if (btn.Text != null && msgs.TryGetValue(btn.Text, out var m)) Notification.info(form, m.Item1, m.Item2, TAlignFrom.TR);
            });
        }

        public static DataGridView CreateStyledGrid()
        {
            var grid = new DataGridView
            {
                Dock = DockStyle.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,
                RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                EnableHeadersVisualStyles = false,
                AutoGenerateColumns = false,
            };
            grid.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.FromArgb(250, 250, 250),
                ForeColor = Color.FromArgb(38, 38, 38),
                Font = new Font("微软雅黑", 10F, FontStyle.Bold),
                Alignment = DataGridViewContentAlignment.MiddleCenter,
            };
            grid.DefaultCellStyle = new DataGridViewCellStyle
            {
                ForeColor = Color.FromArgb(89, 89, 89),
                Font = new Font("微软雅黑", 9.5F),
                SelectionBackColor = Color.FromArgb(230, 247, 255),
                SelectionForeColor = Color.FromArgb(24, 144, 255),
            };
            grid.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.FromArgb(250, 250, 252),
                ForeColor = Color.FromArgb(89, 89, 89),
                Font = new Font("微软雅黑", 9.5F),
            };
            grid.ColumnHeadersHeight = 40;
            grid.RowTemplate.Height = 36;
            return grid;
        }

        public static AntdUI.Button CreateAntButton(string text, TTypeMini type = TTypeMini.Primary, bool ghost = false)
        {
            return new AntdUI.Button
            {
                Text = text,
                Font = new Font("微软雅黑", 10F, FontStyle.Bold),
                Size = new Size(100, 36),
                Type = type,
                Ghost = ghost,
                Radius = 6,
            };
        }

        public static AntdUI.Input CreateAntInput(string placeholder, string? prefixSvg = null)
        {
            var inp = new AntdUI.Input
            {
                Font = new Font("微软雅黑", 11F),
                Size = new Size(200, 40),
                PlaceholderText = placeholder,
                Radius = 6,
            };
            if (prefixSvg != null) inp.PrefixSvg = prefixSvg;
            SetupInputFocusEffect(inp);
            return inp;
        }

        public static TableLayoutPanel CreateSearchPanel(int cols = 4)
        {
            return new TableLayoutPanel
            {
                ColumnCount = cols * 2,
                RowCount = 1,
                Dock = DockStyle.Top,
                AutoSize = true,
                Padding = new Padding(0, 0, 0, 12),
                BackColor = Color.White,
            };
        }

        public static FlowLayoutPanel CreateButtonBar()
        {
            return new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                FlowDirection = FlowDirection.LeftToRight,
                Padding = new Padding(0, 0, 0, 12),
                BackColor = Color.White,
            };
        }

        #endregion

        #region SVG Icons

        private const string Icon_Help = "<svg viewBox=\"0 0 24 24\"><path d=\"M12 2C6.48 2 2 6.48 2 12s4.48 10 10 10 10-4.48 10-10S17.52 2 12 2zm1 17h-2v-2h2v2zm2.07-7.75l-.9.92C13.45 12.9 13 13.5 13 15h-2v-.5c0-1.1.45-2.1 1.17-2.83l1.24-1.26c.37-.36.59-.86.59-1.41 0-1.1-.9-2-2-2s-2 .9-2 2H8c0-2.21 1.79-4 4-4s4 1.79 4 4c0 .88-.36 1.68-.93 2.25z\"/></svg>";
        private const string Icon_Contact = "<svg viewBox=\"0 0 24 24\"><path d=\"M20 2H4c-1.1 0-2 .9-2 2v12c0 1.1.9 2 2 2h14l4 4V4c0-1.1-.9-2-2-2zm-2 12H6v-2h12v2zm0-3H6V9h12v2zm0-3H6V6h12v2z\"/></svg>";
        private const string Icon_About = "<svg viewBox=\"0 0 24 24\"><path d=\"M12 2C6.48 2 2 6.48 2 12s4.48 10 10 10 10-4.48 10-10S17.52 2 12 2zm1 15h-2v-6h2v6zm0-8h-2V7h2v2z\"/></svg>";

        #endregion

        [GeneratedRegex(@"^1[3-9]\d{9}$")]
        private static partial Regex PhoneRegex();
    }

}
