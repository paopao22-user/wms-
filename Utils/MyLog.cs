using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace day07_3_WMS系统_Antd_UI.Utils
{
    //T 泛型类型参数  类名上的 <T> 本质就是在说：这个类接受一个类型参数，我先占个位，等你用的时候再告诉我 T 具体是什么。
    //这里是"声明T"，告诉编译器：T 是一个类型占位符，并且 T 必须是引用类型
    // 泛型约束
    //<T> where T : 约束参数
    //class必须是引用类型
    //new() 泛型约束，T 必须有默认构造函数
    public class MyLog<T> where T : class, new()
    {

        /// <summary>
        /// _logger：最后用于打日志的字段
        /// </summary>
        private static ILogger<T> _logger;

        public static LogLevel _GlogLevel;

        public static int _DeldateTime; //设置几天删除一次
                                        // public MyLog()
                                        // {
                                        // }
                                        //
                                        // public MyLog(Type type)
                                        // {
                                        // }

        /// <summary>
        /// 获取日志对象
        /// </summary>
        public static void GetLogger(LogLevel _logLevel)
        {
            if (_logger == null)
            {
                ILoggerFactory loggerFactory = LoggerFactory.Create(loggerbuilder =>
                {
                    //输出到控制台
                    loggerbuilder.AddConsole();
                    //用户有没有设置最低日志级别
                    if (_GlogLevel == null)
                    {
                        loggerbuilder.SetMinimumLevel(_logLevel);//默认的
                    }
                    else
                    {
                        loggerbuilder.SetMinimumLevel(_GlogLevel);//使用用户设置的
                    }

                });
                ILogger<T> logger = loggerFactory.CreateLogger<T>();
                _logger = logger;
            }

        }


        /// <summary>
        /// 配置日志输出到控制台
        /// </summary>
        /// <param name="loggerbuilder"></param>
        // static void Configure(ILoggingBuilder loggerbuilder)
        // {
        //     //配置了 最低的日志级别LogInformation，低于LogInformation的日志不会打印
        //     loggerbuilder.AddConsole(); //添加控制台日志
        // }

        public static void LogError(string logger)
        {
            GetLogger(LogLevel.Error);//获取日志对象
            _logger.LogError(logger);//打印日志
                                     //TODO 打印到文件
            LogFile("Error", logger);

        }

        /// <summary>
        /// 打印Debug日志
        /// </summary>
        /// <param name="logger">日志信息</param>
        public static void LogDebug(string logger)
        {
            //初始化日志对象
            GetLogger(LogLevel.Debug);
            _logger.LogDebug(logger);
            //  logs.SetMinimumLevel(LogLevel.Debug);
            //TODO 打印到文件
            LogFile("Debug", logger);
        }



        /// <summary>
        /// 打印Warn日志
        /// </summary>
        /// <param name="logger">日志信息</param>
        public static void LogWarn(string logger)
        {
            //初始化日志对象
            GetLogger(LogLevel.Warning);
            _logger.LogWarning(logger);
            //TODO 打印到文件
            LogFile("Warn", logger);
        }

        /// <summary>
        /// 打印Critical日志
        /// </summary>
        /// <param name="logger">日志信息</param>
        public static void LogCritical(string logger)
        {
            //初始化日志对象
            GetLogger(LogLevel.Critical);
            _logger.LogCritical(logger);
            //TODO 打印到文件
            LogFile("Critical", logger);
        }


        /// <summary>
        /// 打印Information日志
        /// </summary>
        /// <param name="logger">日志信息</param>
        public static void LogInformation(string logger)
        {
            //初始化日志对象
            GetLogger(LogLevel.Information);
            _logger.LogInformation(logger);
            //TODO 打印到文件
            LogFile("Information", logger);
        }

        /// <summary>
        /// 打印到文件
        /// </summary>
        private static void LogFile(string level, string msg)
        {
            //1.判断文件夹是否存在
            if (!Directory.Exists("Logger"))
            {
                //输出日志
                _logger.LogDebug("创建文件夹Logger");
            }

            //创建文件夹   会自动进行判断文件是否存在
            Directory.CreateDirectory("Logger");

            if (_DeldateTime <= 0)
            {
                _DeldateTime = 7;
            }

            //2025年2月12日.txt
            string FileName = $"{DateTime.Now.Year}年{DateTime.Now.Month}月{DateTime.Now.Day}日_{_DeldateTime}.txt";

            if (!File.Exists("Logger/" + FileName))
            {
                //创建文件
                using (File.Create("Logger/" + FileName)) ;
                //输出日志
                _logger.LogDebug($"创建文件日志文件:" + "Logger/" + FileName);
            }


            //typeof :类型
            msg = $"{level}  {DateTime.Now}   {typeof(T).Name}  {msg} \r\n";
            byte[] buffer = Encoding.UTF8.GetBytes(msg);

            using (FileStream fs = new FileStream("Logger/" + FileName, FileMode.Append, FileAccess.Write))
            {
                fs.Write(buffer, 0, buffer.Length);
                _logger.LogDebug("写入成功");
            }

            //每7天定时删除日志
            //DeleteFile();

            DirectoryInfo di = new DirectoryInfo("Logger");
            FileInfo[] fileInfos = di.GetFiles();
            foreach (FileInfo item in fileInfos)
            {
                if (item.Name.Contains(".txt"))
                {
                    DeleteFile(item);
                }
            }


        }

        /// <summary>
        /// 定时删除文件
        /// </summary>
        /// <param name="fileInfo"></param>
        public static void DeleteFile(FileInfo fileInfo)
        {
            //1.拿到文件的创建时间
            string infoName = fileInfo.Name;
            //2025年5月14日.txt
            //2025   5   14
            string[] sp = infoName.Split(new char[] { '年', '月', '日', '.', 't', 'x', '_' }, StringSplitOptions.RemoveEmptyEntries);
            DateTime fileDateTime = new DateTime(int.Parse(sp[0]), int.Parse(sp[1]), int.Parse(sp[2]));
            int delDateTime = int.Parse(sp[3]);
            if (fileDateTime.AddDays(_DeldateTime) <= DateTime.Now)
            {
                File.Delete(fileInfo.FullName);
                _logger.LogDebug("删除文件:" + fileInfo.Name);
            }

            // DateTime createTime = fileInfo.CreationTime;
            // //2.判断文件的创建时间是否在7天内
            // if (createTime.AddDays(_DeldateTime) <= DateTime.Now)
            // {
            //     //3.删除文件
            //     fileInfo.Delete();
            //     _logger.LogDebug("删除文件:" + fileInfo.Name);
            // }
        }
    }
}
