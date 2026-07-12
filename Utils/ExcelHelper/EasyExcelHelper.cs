using Rong.EasyExcel;
using Rong.EasyExcel.Npoi;
using Rong.EasyExcel.Npoi.Export;
using Rong.EasyExcel.Npoi.Import;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using Rong.EasyExcel.Models;

namespace day07_3_WMS系统_Antd_UI.Utils.ExcelHelper
{
    /// <summary>
    /// EasyExcel 工具类，底层复用项目已有 NpoiImport/ExportProvider，无任何不存在类型
    /// 上层方法名完全保留，窗体导入导出代码无需修改
    /// </summary>
    public static class EasyExcelHelper
    {
        // 内部创建和EasyServiceImpl完全一致的管理器
        //NpoiExcelExportProvider和NpoiExcelImportProvider 是nuget包里面的类，这里直接使用根据要求来创建
        private static IExcelExportManager GetExportManager()
        {
            var provider = new NpoiExcelExportProvider(new NpoiCellStyleHandle(), new NpoiExcelHandle());
            return provider;
        }

        private static IExcelImportManager GetImportManager()
        {
            var provider = new NpoiExcelImportProvider(new NpoiExcelHandle());
            return provider;
        }

        #region 读取Excel QueryAll（原方法名不变）
        //这是"把整个 Excel 读成对象列表"，是 LoadMyData 用的那个。
        //文件→流→导入机→对象列表
        public static List<T> QueryAll<T>(string filePath)where T : class, new()
        {
            //——防御性编程，文件不存在直接抛异常，免得后面读流时报一堆奇怪错误。
            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException(
                    "Excel文件不存在",
                    filePath);
            }
            //——调用 EasyExcel 的导入管理器来读取 Excel 文件
            var importManager = GetImportManager();

            //打开文件流，注意 FileShare.Read 允许其他进程读取同一个文件
            using var fs = new FileStream(filePath,FileMode.Open,FileAccess.Read,FileShare.Read);

            //真正导入 + 配置表头位置
            /*
             *  Import<T> 就是把流读出来、按类型一行行映射成对象
                第二个参数是个 lambda，用来"告诉引擎这个 Excel 长什么样"：
                SheetIndex = 1 —— 第几个 sheet（注意：这里是从 1 开始，容易踩坑，下面会说）
                HeaderRowIndex = 1 —— 第 1 行是表头（就是列名那行）
                DataRowStartIndex = 2 —— 第 2 行开始才是数据
                CheckError() —— 配置完检查一下配置对不对
             */
            var resultOutput = importManager.Import<T>(fs, options =>
            {
                options.SheetIndex = 1;
                options.HeaderRowIndex = 1;
                options.DataRowStartIndex = 2;
                options.CheckError();
            });
            //读出来的结果对象再校验一次，如果有行列对不上的错误会抛异常。
            resultOutput.CheckError();

            //GetAllData() 拿到所有行，.ToList() 转成强类型列表返回
            return resultOutput.GetAllData().ToList();
        }
        #endregion

        #region 批量追加 Insert / BatchInsert
        public static void Insert<T>(string filePath, T model) where T : class, new()
        {
            BatchInsert(filePath, new List<T>() { model });
        }

        public static void BatchInsert<T>(string filePath, List<T> addList) where T : class, new()
        {
            List<T> allData = new List<T>();
            if (File.Exists(filePath))
                allData = QueryAll<T>(filePath);
            allData.AddRange(addList);
            ExportToFile(filePath, allData);
        }
        #endregion

        #region 更新数据 Update
        public static void Update<T>(string filePath, T updateModel, string primaryKey) where T : class, new()
        {
            List<T> dataList = QueryAll<T>(filePath);
            PropertyInfo keyProp = typeof(T).GetProperty(primaryKey);
            if (keyProp == null) throw new Exception($"主键 {primaryKey} 不存在");

            object targetKey = keyProp.GetValue(updateModel);
            bool find = false;
            for (int i = 0; i < dataList.Count; i++)
            {
                if (Equals(keyProp.GetValue(dataList[i]), targetKey))
                {
                    dataList[i] = updateModel;
                    find = true;
                    break;
                }
            }
            if (!find)
                throw new Exception($"未找到主键值：{targetKey}");
            ExportToFile(filePath, dataList);
        }
        #endregion

        #region 删除数据 Delete
        public static void Delete<T>(string filePath, string primaryKey, object delKeyValue) where T : class, new()
        {
            List<T> allData = QueryAll<T>(filePath);
            PropertyInfo keyProp = typeof(T).GetProperty(primaryKey);
            var newList = allData.Where(m => !Equals(keyProp.GetValue(m), delKeyValue)).ToList();
            ExportToFile(filePath, newList);
        }
        #endregion

        #region 导入入口 BatchUploadImport
        public static List<T> BatchUploadImport<T>(string selectFilePath) where T : class, new()
        {
            return QueryAll<T>(selectFilePath);
        }
        #endregion

        #region 导出核心 ExportToFile（复用NpoiExcelExportProvider）
        public static void ExportToFile<T>(string savePath, List<T> dataList) where T : class, new()
        {
            var exportManager = GetExportManager();
            // 调用你EasyServiceImpl里一模一样的Export逻辑
            byte[] buffer = exportManager.Export(dataList);
            File.WriteAllBytes(savePath, buffer);
        }
        #endregion

        #region 对接你自带反射工具
        public static DataTable ListToDt<T>(List<T> list) where T : new()
        {
            return ModelReflectHelper.ListToDataTable(list);
        }

        public static List<T> DtToList<T>(DataTable dt) where T : new()
        {
            return ModelReflectHelper.DataTableToList<T>(dt);
        }
        #endregion
    }

}
