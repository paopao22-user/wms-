using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace day07_3_WMS系统_Antd_UI.Utils.ExcelHelper
{
    /// <summary>
    /// NPOI Excel通用操作工具类
    /// 支持任意实体泛型 增删改查、批量导入、文件导出、WinForm文件上传解析
    /// </summary>
    public static class NPOIExcelHelper
    {
        #region 底层私有方法
        /// <summary>
        /// 根据文件路径加载工作簿
        /// </summary>
        /// <param name="filePath">Excel完整路径</param>
        /// <returns>IWorkbook工作簿对象</returns>
        private static IWorkbook LoadWorkBook(string filePath)
        {
            // 判断文件是否存在
            if (!File.Exists(filePath))
                throw new FileNotFoundException("Excel文件不存在", filePath);
            // 打开文件只读流
            using FileStream fs = new FileStream(filePath, FileMode.Open, FileAccess.Read);
            // 获取文件后缀小写
            string ext = Path.GetExtension(filePath).ToLower();
            IWorkbook workbook;
            // 区分2003(xls)和高版本(xlsx)
            if (ext == ".xls")
                workbook = new HSSFWorkbook(fs);
            else if (ext == ".xlsx")
                workbook = new XSSFWorkbook(fs);
            else
                throw new Exception("仅支持 .xls / .xlsx 格式文件");
            fs.Close();
            return workbook;
        }

        /// <summary>
        /// 创建全新空白xlsx工作簿
        /// </summary>
        /// <returns>空白工作簿</returns>
        private static IWorkbook CreateEmptyWorkBook()
        {
            return new XSSFWorkbook();
        }

        /// <summary>
        /// 保存工作簿到磁盘文件
        /// </summary>
        /// <param name="workbook">待保存工作簿</param>
        /// <param name="savePath">输出文件路径</param>
        private static void SaveWorkBook(IWorkbook workbook, string savePath)
        {
            // 创建写入文件流
            using FileStream fs = new FileStream(savePath, FileMode.Create, FileAccess.Write);
            // 将内存表格写入流
            workbook.Write(fs);
            // 刷新缓冲区释放资源
            fs.Flush();
            fs.Close();
            workbook.Close();
        }

        /// <summary>
        /// 将DataTable写入指定Sheet
        /// </summary>
        /// <param name="sheet">工作表对象</param>
        /// <param name="dt">待写入数据表</param>
        private static void WriteDataTableToSheet(ISheet sheet, DataTable dt)
        {
            // 先写入表头（第0行）
            IRow headerRow = sheet.CreateRow(0);
            for (int col = 0; col < dt.Columns.Count; col++)
            {
                ICell cell = headerRow.CreateCell(col);
                cell.SetCellValue(dt.Columns[col].ColumnName);
            }
            // 循环写入数据行，从第1行开始
            for (int rowIndex = 0; rowIndex < dt.Rows.Count; rowIndex++)
            {
                DataRow dr = dt.Rows[rowIndex];
                IRow dataRow = sheet.CreateRow(rowIndex + 1);
                for (int colIndex = 0; colIndex < dt.Columns.Count; colIndex++)
                {
                    ICell cell = dataRow.CreateCell(colIndex);
                    cell.SetCellValue(dr[colIndex]?.ToString() ?? "");
                }
            }
        }

        /// <summary>
        /// 读取Sheet数据转为DataTable
        /// </summary>
        /// <param name="sheet">目标工作表</param>
        /// <returns>填充完成的数据表</returns>
        private static DataTable ReadSheetToDataTable(ISheet sheet)
        {
            DataTable dt = new DataTable();
            // 获取表头行
            IRow header = sheet.GetRow(0);
            if (header == null) return dt;
            // 构建DataTable列
            for (int c = 0; c < header.LastCellNum; c++)
            {
                string colName = header.GetCell(c)?.ToString() ?? $"列{c}";
                dt.Columns.Add(colName);
            }
            // 读取所有数据行
            for (int r = 1; r <= sheet.LastRowNum; r++)
            {
                IRow row = sheet.GetRow(r);
                if (row == null) continue;
                DataRow dr = dt.NewRow();
                for (int c = 0; c < header.LastCellNum; c++)
                {
                    ICell cell = row.GetCell(c);
                    dr[c] = cell?.ToString() ?? "";
                }
                dt.Rows.Add(dr);
            }
            return dt;
        }
        #endregion

        #region 查询：读取Excel任意实体集合
        /// <summary>
        /// 查询Excel全部数据，返回泛型集合（任意实体）
        /// </summary>
        /// <typeparam name="T">自定义实体类</typeparam>
        /// <param name="filePath">Excel文件路径</param>
        /// <param name="sheetIndex">工作表下标，默认0第一张</param>
        /// <returns>实体List</returns>
        public static List<T> QueryAll<T>(string filePath, int sheetIndex = 0) where T : new()
        {
            // 加载工作簿
            IWorkbook wb = LoadWorkBook(filePath);
            // 获取指定工作表
            ISheet sheet = wb.GetSheetAt(sheetIndex);
            // 读取为DataTable
            DataTable dt = ReadSheetToDataTable(sheet);
            wb.Close();
            // 通过反射转成实体集合返回
            return ModelReflectHelper.DataTableToList<T>(dt);
        }
        #endregion

        #region 新增：单行/批量插入数据
        /// <summary>
        /// 新增单行实体到Excel末尾
        /// </summary>
        /// <typeparam name="T">实体类型</typeparam>
        /// <param name="filePath">文件路径</param>
        /// <param name="model">待插入对象</param>
        public static void Insert<T>(string filePath, T model) where T : new()
        {
            List<T> list = new List<T>() { model };
            BatchInsert(filePath, list);
        }

        /// <summary>
        /// 批量追加多条实体到Excel末尾
        /// </summary>
        /// <typeparam name="T">实体</typeparam>
        /// <param name="filePath">Excel路径</param>
        /// <param name="dataList">批量数据集合</param>
        public static void BatchInsert<T>(string filePath, List<T> dataList) where T : new()
        {
            // 加载原有表格
            IWorkbook wb = LoadWorkBook(filePath);
            ISheet sheet = wb.GetSheetAt(0);
            // 读取原有全部数据
            DataTable oldDt = ReadSheetToDataTable(sheet);
            // 新数据转DT
            DataTable newDt = ModelReflectHelper.ListToDataTable(dataList);
            // 合并新旧数据表
            foreach (DataRow dr in newDt.Rows)
            {
                oldDt.ImportRow(dr);
            }
            // 清空原Sheet重新写入合并后数据
            wb.RemoveSheetAt(0);
            ISheet newSheet = wb.CreateSheet("Sheet1");
            WriteDataTableToSheet(newSheet, oldDt);
            // 保存覆盖原文件
            SaveWorkBook(wb, filePath);
        }
        #endregion

        #region 修改：根据主键字段更新整行
        /// <summary>
        /// 根据主键字段匹配更新实体
        /// </summary>
        /// <typeparam name="T">实体类型</typeparam>
        /// <param name="filePath">文件路径</param>
        /// <param name="updateModel">更新后的完整实体</param>
        /// <param name="primaryKeyPropName">主键属性名（如Id）</param>
        public static void Update<T>(string filePath, T updateModel, string primaryKeyPropName) where T : new()
        {
            // 读取全部数据
            List<T> allData = QueryAll<T>(filePath);
            // 获取主键属性反射对象
            PropertyInfo keyProp = typeof(T).GetProperty(primaryKeyPropName);
            if (keyProp == null)
                throw new Exception($"实体不存在主键字段：{primaryKeyPropName}");
            // 获取待更新主键值
            object targetKeyValue = keyProp.GetValue(updateModel);
            bool hasUpdate = false;
            // 遍历集合匹配主键替换对象
            for (int i = 0; i < allData.Count; i++)
            {
                object rowKeyValue = keyProp.GetValue(allData[i]);
                if (Equals(rowKeyValue, targetKeyValue))
                {
                    allData[i] = updateModel;
                    hasUpdate = true;
                    break;
                }
            }
            if (!hasUpdate)
                throw new Exception($"未匹配到主键={targetKeyValue}的数据，更新失败");
            // 重写Excel文件
            ExportToFile(filePath, allData);
        }
        #endregion

        #region 删除：按主键删除行
        /// <summary>
        /// 根据主键值删除对应行
        /// </summary>
        /// <typeparam name="T">实体</typeparam>
        /// <param name="filePath">文件路径</param>
        /// <param name="primaryKeyPropName">主键属性名称</param>
        /// <param name="deleteKeyValue">要删除的主键值</param>
        public static void Delete<T>(string filePath, string primaryKeyPropName, object deleteKeyValue) where T : new()
        {
            List<T> allData = QueryAll<T>(filePath);
            PropertyInfo keyProp = typeof(T).GetProperty(primaryKeyPropName);
            if (keyProp == null)
                throw new Exception($"主键字段{primaryKeyPropName}不存在");
            // 过滤移除匹配主键的数据
            var newList = allData.Where(m => !Equals(keyProp.GetValue(m), deleteKeyValue)).ToList();
            // 覆盖原Excel
            ExportToFile(filePath, newList);
        }
        #endregion

        #region 批量上传导入（WinForm文件选择器直接调用）
        /// <summary>
        /// WinForm批量导入上传，读取选中Excel文件返回实体集合
        /// </summary>
        /// <typeparam name="T">目标实体</typeparam>
        /// <param name="selectFilePath">OpenFileDialog.FileName选中的文件路径</param>
        /// <returns>解析完成的数据集合</returns>
        public static List<T> BatchUploadImport<T>(string selectFilePath) where T : new()
        {
            // 直接调用查询方法解析上传文件
            return QueryAll<T>(selectFilePath);
        }
        #endregion

        #region 导出数据到Excel文件
        /// <summary>
        /// 将泛型集合导出为Excel文件（新建/覆盖）
        /// </summary>
        /// <typeparam name="T">实体类型</typeparam>
        /// <param name="savePath">导出保存路径</param>
        /// <param name="dataList">待导出数据</param>
        public static void ExportToFile<T>(string savePath, List<T> dataList) where T : new()
        {
            // 创建空白工作簿
            IWorkbook wb = CreateEmptyWorkBook();
            ISheet sheet = wb.CreateSheet("数据");
            // 实体集合转DataTable写入表格
            DataTable dt = ModelReflectHelper.ListToDataTable(dataList);
            WriteDataTableToSheet(sheet, dt);
            // 保存文件
            SaveWorkBook(wb, savePath);
        }
        #endregion
    }
}
