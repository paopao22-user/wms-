using day07_3_WMS系统_Antd_UI.NewFrm;
using day07_3_WMS系统_Antd_UI.Ui.Main;

namespace day07_3_WMS系统_Antd_UI
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            //Application.Run(new FrmHome());  //运行FrmHome窗体


            //模态窗体：在当前窗体未关闭之前，用户无法操作其他窗体
            //ShowDialog()：以模态形式打开窗体，阻塞当前线程，父窗体不可操作
            //Show()：非模态打开，窗口互不锁定

            //打开登录窗体
            FrmLogin frmLogin = new FrmLogin();

            DialogResult result = frmLogin.ShowDialog();

            //处理2个窗体让其不要同时打开的方法
            //1.修改透明度
            //2.Hide()：隐藏窗体，Show()：显示窗体
            //3.使用模态窗体，ShowDialog()：以模态形式打开窗体，阻塞当前线程，父窗体不可操作

            //如果登录成功，才打开主窗体，否则退出应用程序
            if (result == DialogResult.OK) //表示登录成功，前面有this.DialogResult = DialogResult.OK;  result表示返回的当前状态，
                                           //前面设置过只有登录成功才会设置为OK，所以这里就表示登录成功了
            {
                Application.Run(new FrmNewMain()); //TODO :这里要把FrmHome嵌入到FrmMain里面去
            }

        }
    }
}