using AntdUI;
using day07_3_WMS系统_Antd_UI.Attributes;
using day07_3_WMS系统_Antd_UI.Constants;
using day07_3_WMS系统_Antd_UI.Model;
using day07_3_WMS系统_Antd_UI.Model.GlobalInfo;
using day07_3_WMS系统_Antd_UI.Service;
using day07_3_WMS系统_Antd_UI.ServiceImpl;
using day07_3_WMS系统_Antd_UI.ThreadLocalDb;
using day07_3_WMS系统_Antd_UI.Utils;
using System.Drawing.Drawing2D;

namespace day07_3_WMS系统_Antd_UI.Ui.Main
{
    /*
     * FrmHome 是 WMS 仓库管理系统的首页/数据看板窗体。
     *
     * 当前页面做三件事：
     * 1. 顶部展示当前管理员的基础资料区域，风格参考你给的截图。
     * 2. 中间展示库存、入库、出库、预警这几个核心指标。
     * 3. 底部用 Panel 自绘几个简单图表：月度入出库柱状图、物料分类饼图、7 日趋势折线图、库存预警排行。
     *
     * 注意：
     * - 这里只修改 FrmHome.cs 和 FrmHome.Designer.cs。
     * - 没有引入新的图表库，图表是通过 Panel.Paint 事件画出来的，方便当前学习阶段理解。
     * - 具体控件的位置和大小放在 FrmHome.Designer.cs，绘图逻辑放在当前文件。
     */

    [Menu("首页", Icon = "🏠", Order = 1)]
    public partial class FrmHome : AntdUI.Window
    {
        // 记录资料编辑区当前是否展开；默认收起，让首页先保持干净。
        private bool _profileEditorVisible;  //为true展开，为false收起来

        public IImageFileLoadService imageFileLoadService { get; set; } //注入图片服务

        public ILocalUserSystemService localUserSystemService { get; set; }  //注入本地用户服务

        User user = new User(); //创建一个新的user对象

        public FrmHome()
        {
            InitializeComponent();
            // 旧版首页图表是通过 Panel.Paint 手绘出来的；准备改用 LiveCharts 后，先停用旧刷新入口。
            // LoadDashboardData();
            SetProfileEditorVisible(false);
        }

        // 加载首页图表数据。
        // 当前图表数据来自 Digher 里的模拟数据方法；这里不改其它文件，只刷新图表面板。
        private void LoadDashboardData()
        {
            // 主动刷新图表区域，让 Paint 事件重新绘制。
            // 旧版手绘图表刷新逻辑已停用，后续这里可以改成初始化 LiveCharts 的入口。
            // pnlMonthlyChart.Invalidate();
            // pnlCategoryChart.Invalidate();
            // pnlTrendChart.Invalidate();
            // pnlAlertChart.Invalidate();
        }

        // 保存资料按钮：当前页面只做首页展示，先给用户一个明确提示。
        private void btnSaveProfile_Click(object sender, EventArgs e)
        {
            User user1 = new User();//创建一个临时对象user1
            user1.UserName = txt_UserName.Text.Trim();
            user1.NickName = txt_NickName.Text.Trim();
            //user1.PassWord = MD5Util.GetMD5(txt_PassWord.Text.Trim()); //密码是加密后的密码
            user1.Phone = txt_Phone.Text.Trim();
            user1.Email = txt_Email.Text.Trim();

            if (localUserSystemService.UpDateUserById(GlobalUser.Id, user1)) //
            {
                AntdUI.Notification.success(this, "保存成功", "管理员资料已保存到当前页面。", AntdUI.TAlignFrom.TR);
                SetProfileEditorVisible(false);
            }
            else
            {
                AntdUI.Notification.error(this, "保存失败", "手机号或者邮箱重复。", AntdUI.TAlignFrom.TR);
            }






            //进入首页保持用户的信息
        }

        // 点击“编辑资料”时展开或隐藏手机号、邮箱、部门输入区。
        private void lblEditTip_Click(object sender, EventArgs e)
        {
            SetProfileEditorVisible(!_profileEditorVisible);
        }

        // 控制资料编辑区显示/隐藏。
        // 收起时只保留头像、Admin、角色和“编辑资料”；展开时显示输入框和保存按钮。
        private void SetProfileEditorVisible(bool visible)
        {
            _profileEditorVisible = visible;

            lbl_Phone.Visible = visible;
            txt_Phone.Visible = visible;
            lbl_Email.Visible = visible;
            txt_Email.Visible = visible;
            lbl_NickName.Visible = visible;
            txt_NickName.Visible = visible;
            btnSaveProfile.Visible = visible;

            pnlProfile.Height = visible ? 174 : 106;
            lblEditTip.Text = visible ? "收起资料" : "编辑资料";
        }

        /// <summary>
        /// FrmHome 加载时的事件处理器
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void FrmHome_Load(object sender, EventArgs e)
        {
            lblLastLoginTime.Text = DateTime.Now.AddHours(-2).ToString("yyyy-MM-dd HH:mm:ss"); //上次登录时间
            //进入首页加载用户的信息和图表数据
            //怎么拿到这些用户数据呢？？登录成功时个人信息展示在这个页面，怎么拿到这些信息
            //方案1：GlobalUser.cs里面可以拿到Id和Password,通过id拿到用户的其他信息
            //注入服务
            localUserSystemService = new LocalUserSystemServiceImpl(); //实例化本地用户系统服务

            imageFileLoadService = new ImageFileLoadServiceImpl(); //注入图片服务

            //2.获取用户信息
            //if (string.IsNullOrEmpty(GlobalUser.Id))
            //{
            //    AntdUI.Notification.error(this, "用户未登录正在退出", "无法获取当前用户信息，请重新登录。", AntdUI.TAlignFrom.TR);
            //    this.Close();
            //}

            //user = localUserSystemService.GetUserById(GlobalUser.Id); //通过id拿到用户的其他信息
            if (UserDbContext.GetUser() == null)
            {
                AntdUI.Notification.error(this, "用户未登录正在退出", "无法获取当前用户信息，请重新登录。", AntdUI.TAlignFrom.TR);
                return;
            }
            user = UserDbContext.GetUser();


            if (user.AvatarPath != null)
            {
                lblAvatar.Text = null;
                //根据地址获取图片
                lblAvatar.Image = Image.FromFile(imageFileLoadService.GetUserAvatarImagePath(user));
            }


            txt_NickName.Text = user?.NickName ?? "slbbcpp";
            txt_Phone.Text = user?.Phone ?? "13528041510";
            txt_Email.Text = user?.Email ?? "1084057133@qq.com";
            txt_UserName.Text = user?.UserName ?? "admin";
            txt_PassWord.Text = user?.PassWord ?? "123456";


            btnSaveProfile.Enabled = false; //保存修改按钮一开始是false的，只有资料进行了修改才能动。需要监视更新

        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void lblAvatar_Click(object sender, EventArgs e)
        {
            //errorMsg = string.Empty;

            // 1. 弹出系统文件选择框，只允许选图片文件
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Title = "选择头像图片";
                dialog.Filter = "图片文件|*.jpg;*.jpeg;*.png;*.bmp;*.gif";

                // 用户取消选择，直接返回
                if (dialog.ShowDialog() != DialogResult.OK)
                    return;

                //文件路径
                string sourcePath = dialog.FileName;

                // 2. 校验文件后缀（防止非图片文件混入）
                string ext = Path.GetExtension(sourcePath).ToLower();
                if (Array.IndexOf(ImageConstant.ALLOWED_EXTENSIONS, ext) < 0)
                {
                    Notification.error(this, "", "图片格式不正确",  TAlignFrom.TR);
                    return;
                }

                // 3. 校验文件大小（防止上传超大文件卡程序）
                var fileInfo = new FileInfo(sourcePath);
                if (fileInfo.Length > ImageConstant.MAX_FILE_SIZE_BYTES)
                {
                    Notification.error(this, "", $"图片大小 {fileInfo.Length / 1024}KB，超过 2MB 限制，请压缩后重试", TAlignFrom.TR);
                    return;
                }



                imageFileLoadService.UpdateUserAvatarImage(sourcePath);

                if (user.AvatarPath != null)
                {
                    lblAvatar.Text = null;
                    //根据地址获取图片
                    lblAvatar.Image = Image.FromFile(imageFileLoadService.GetUserAvatarImagePath(user));
                }


                Notification.success(this, "上传成功", "图片上传成功", TAlignFrom.TR);

                //// 4. 生成全局唯一文件名：GUID + 原后缀，彻底避免重名覆盖
                //string newFileName = Guid.NewGuid().ToString("N") + ext;

                ////5.构建目标绝对路径
                //string targetPath = Path.Combine(GetAvatarDirPath(), newFileName);

                //try
                //{
                //    // 6. File.Copy：操作系统底层完成二进制文件拷贝（本质就是复制字节流）
                //    File.Copy(sourcePath, targetPath, overwrite: true);

                //    // 7. 返回相对路径（只存 avatars/xxx.jpg，不存绝对路径）
                //    return Path.Combine(AvatarFolder, newFileName);
                //}
                //catch (Exception ex)
                //{
                //    errorMsg = $"文件保存失败：{ex.Message}";
                //    return null;
                //}

            }
        }


        /// <summary>
        /// 监听用户信息是否可以改变
        /// </summary>
        /// <returns></returns>
        private bool WatchUpdate()
        {
            User user1 = new User();//创建一个临时对象user1
            user1.UserName = txt_UserName.Text.Trim();
            user1.NickName = txt_NickName.Text.Trim();
            user1.PassWord = txt_PassWord.Text.Trim();
            user1.Phone = txt_Phone.Text.Trim();
            user1.Email = txt_Email.Text.Trim();

            //if (object.ReferenceEquals(user1, user)) //判断资料有没有进行修改过
            //{
            //    return false;
            //}
            if (!CheckUtil.CompareObject(user1, user)) //判断两个对象的值是否相等
            {
                return true;
            }

            return false;
        }

        private void txt_NickName_TextChanged(object sender, EventArgs e)
        {
            if (WatchUpdate())
            {
                btnSaveProfile.Enabled = true;
            }
            else
            {
                btnSaveProfile.Enabled = false;
            }
        }

        private void txt_PassWord_TextChanged(object sender, EventArgs e)
        {
            if (WatchUpdate())
            {
                btnSaveProfile.Enabled = true;
            }
            else
            {
                btnSaveProfile.Enabled = false;
            }
        }

        private void txt_Phone_TextChanged(object sender, EventArgs e)
        {
            if (WatchUpdate())
            {
                btnSaveProfile.Enabled = true;
            }
            else
            {
                btnSaveProfile.Enabled = false;
            }
        }

        private void txt_Email_TextChanged(object sender, EventArgs e)
        {
            if (WatchUpdate())
            {
                btnSaveProfile.Enabled = true;
            }
            else
            {
                btnSaveProfile.Enabled = false;
            }
        }

        



        // 绘制“月度入库/出库对比”柱状图。
        // 旧版 Panel.Paint 手绘图表代码已停用，保留源码方便后续对照迁移到 LiveCharts。
#if false
        private void pnlMonthlyChart_Paint(object sender, PaintEventArgs e)
        {
            var data = Digher.GetChartMonthlyComparison();
            DrawChartTitle(e.Graphics, pnlMonthlyChart.ClientRectangle, "月度入库 / 出库对比");

            Rectangle area = GetChartArea(pnlMonthlyChart.ClientRectangle);
            DrawAxis(e.Graphics, area);

            int max = Math.Max(1, data.Max(item => Math.Max(item.Inbound, item.Outbound)));
            int groupWidth = area.Width / data.Count;
            int barWidth = Math.Max(10, groupWidth / 5);

            using Brush inboundBrush = new SolidBrush(Color.FromArgb(24, 144, 255));
            using Brush outboundBrush = new SolidBrush(Color.FromArgb(82, 196, 26));
            using Brush textBrush = new SolidBrush(Color.FromArgb(89, 89, 89));

            for (int i = 0; i < data.Count; i++)
            {
                int centerX = area.Left + groupWidth * i + groupWidth / 2;
                int inboundHeight = data[i].Inbound * area.Height / max;
                int outboundHeight = data[i].Outbound * area.Height / max;

                e.Graphics.FillRectangle(inboundBrush, centerX - barWidth - 2, area.Bottom - inboundHeight, barWidth, inboundHeight);
                e.Graphics.FillRectangle(outboundBrush, centerX + 2, area.Bottom - outboundHeight, barWidth, outboundHeight);
                e.Graphics.DrawString(data[i].Month, Font, textBrush, centerX - 14, area.Bottom + 6);
            }

            DrawLegend(e.Graphics, area.Right - 130, area.Top - 24, "入库", Color.FromArgb(24, 144, 255), "出库", Color.FromArgb(82, 196, 26));
        }

        // 绘制“物料分类占比”饼图。
        private void pnlCategoryChart_Paint(object sender, PaintEventArgs e)
        {
            var data = Digher.GetChartCategoryPie();
            DrawChartTitle(e.Graphics, pnlCategoryChart.ClientRectangle, "物料分类占比");

            Rectangle area = GetChartArea(pnlCategoryChart.ClientRectangle);
            int pieSize = Math.Min(area.Width, area.Height) - 16;
            Rectangle pieRect = new(area.Left + 20, area.Top + 6, pieSize, pieSize);
            int total = Math.Max(1, data.Sum(item => item.Value));
            float startAngle = 0;
            Color[] colors =
            [
                Color.FromArgb(24, 144, 255),
                Color.FromArgb(82, 196, 26),
                Color.FromArgb(250, 173, 20),
                Color.FromArgb(245, 34, 45),
            ];

            for (int i = 0; i < data.Count; i++)
            {
                float sweep = data[i].Value * 360f / total;
                using Brush brush = new SolidBrush(colors[i % colors.Length]);
                e.Graphics.FillPie(brush, pieRect, startAngle, sweep);
                startAngle += sweep;
            }

            using Brush textBrush = new SolidBrush(Color.FromArgb(89, 89, 89));
            int legendX = pieRect.Right + 28;
            int legendY = area.Top + 16;
            for (int i = 0; i < data.Count; i++)
            {
                using Brush brush = new SolidBrush(colors[i % colors.Length]);
                e.Graphics.FillRectangle(brush, legendX, legendY + i * 28, 12, 12);
                e.Graphics.DrawString($"{data[i].Category} {data[i].Value}%", Font, textBrush, legendX + 20, legendY + i * 28 - 3);
            }
        }

        // 绘制“最近 7 天入出库趋势”折线图。
        private void pnlTrendChart_Paint(object sender, PaintEventArgs e)
        {
            var data = Digher.GetChart7DayTrend();
            DrawChartTitle(e.Graphics, pnlTrendChart.ClientRectangle, "最近 7 天入出库趋势");

            Rectangle area = GetChartArea(pnlTrendChart.ClientRectangle);
            DrawAxis(e.Graphics, area);

            int max = Math.Max(1, data.Max(item => Math.Max(item.In, item.Out)));
            Point[] inPoints = BuildLinePoints(data.Select(item => item.In).ToList(), area, max);
            Point[] outPoints = BuildLinePoints(data.Select(item => item.Out).ToList(), area, max);

            using Pen inPen = new(Color.FromArgb(24, 144, 255), 3);
            using Pen outPen = new(Color.FromArgb(250, 173, 20), 3);
            e.Graphics.DrawLines(inPen, inPoints);
            e.Graphics.DrawLines(outPen, outPoints);

            using Brush textBrush = new SolidBrush(Color.FromArgb(89, 89, 89));
            for (int i = 0; i < data.Count; i++)
            {
                e.Graphics.DrawString(data[i].Day, Font, textBrush, inPoints[i].X - 12, area.Bottom + 6);
            }

            DrawLegend(e.Graphics, area.Right - 130, area.Top - 24, "入库", Color.FromArgb(24, 144, 255), "出库", Color.FromArgb(250, 173, 20));
        }

        // 绘制“库存预警排行”横向条形图。
        private void pnlAlertChart_Paint(object sender, PaintEventArgs e)
        {
            DrawChartTitle(e.Graphics, pnlAlertChart.ClientRectangle, "库存预警排行");

            var data = new List<(string Name, int Value)>
            {
                ("电子元件", 45),
                ("机械零件", 31),
                ("包装材料", 18),
                ("化工原料", 12),
            };

            Rectangle area = GetChartArea(pnlAlertChart.ClientRectangle);
            int max = Math.Max(1, data.Max(item => item.Value));
            using Brush textBrush = new SolidBrush(Color.FromArgb(89, 89, 89));
            using Brush barBrush = new SolidBrush(Color.FromArgb(245, 34, 45));

            for (int i = 0; i < data.Count; i++)
            {
                int y = area.Top + i * 34 + 8;
                int width = data[i].Value * (area.Width - 110) / max;
                e.Graphics.DrawString(data[i].Name, Font, textBrush, area.Left, y - 2);
                e.Graphics.FillRectangle(barBrush, area.Left + 82, y, width, 14);
                e.Graphics.DrawString(data[i].Value.ToString(), Font, textBrush, area.Left + 90 + width, y - 3);
            }
        }

        // 统一绘制图表标题，保证多个图表看起来像一个系统里的组件。
        private void DrawChartTitle(Graphics graphics, Rectangle bounds, string title)
        {
            graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using Brush titleBrush = new SolidBrush(Color.FromArgb(31, 41, 55));
            using Font titleFont = new("Microsoft YaHei UI", 10.5F, FontStyle.Bold);
            graphics.DrawString(title, titleFont, titleBrush, bounds.Left + 16, bounds.Top + 12);
        }

        // 给图表留出标题、坐标轴和文字空间。
        private Rectangle GetChartArea(Rectangle bounds)
        {
            return new Rectangle(bounds.Left + 34, bounds.Top + 52, Math.Max(10, bounds.Width - 58), Math.Max(10, bounds.Height - 86));
        }

        // 绘制简单坐标轴和横向网格线。
        private void DrawAxis(Graphics graphics, Rectangle area)
        {
            using Pen axisPen = new(Color.FromArgb(220, 225, 232));
            using Pen gridPen = new(Color.FromArgb(240, 242, 245));

            for (int i = 0; i <= 3; i++)
            {
                int y = area.Top + area.Height * i / 3;
                graphics.DrawLine(gridPen, area.Left, y, area.Right, y);
            }

            graphics.DrawLine(axisPen, area.Left, area.Top, area.Left, area.Bottom);
            graphics.DrawLine(axisPen, area.Left, area.Bottom, area.Right, area.Bottom);
        }

        // 把一组数字转换成折线图上的点。
        private Point[] BuildLinePoints(List<int> values, Rectangle area, int max)
        {
            Point[] points = new Point[values.Count];
            int step = values.Count <= 1 ? area.Width : area.Width / (values.Count - 1);

            for (int i = 0; i < values.Count; i++)
            {
                int x = area.Left + i * step;
                int y = area.Bottom - values[i] * area.Height / max;
                points[i] = new Point(x, y);
            }

            return points;
        }

        // 绘制两个图例项。
        private void DrawLegend(Graphics graphics, int x, int y, string firstText, Color firstColor, string secondText, Color secondColor)
        {
            using Brush textBrush = new SolidBrush(Color.FromArgb(89, 89, 89));
            using Brush firstBrush = new SolidBrush(firstColor);
            using Brush secondBrush = new SolidBrush(secondColor);

            graphics.FillRectangle(firstBrush, x, y + 4, 10, 10);
            graphics.DrawString(firstText, Font, textBrush, x + 14, y);
            graphics.FillRectangle(secondBrush, x + 58, y + 4, 10, 10);
            graphics.DrawString(secondText, Font, textBrush, x + 72, y);
        }
#endif
    }
}
