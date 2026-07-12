using day07_3_WMS系统_Antd_UI.Model.ExcelModel;
using day07_3_WMS系统_Antd_UI.Service;
using OfficeOpenXml.FormulaParsing.Excel.Functions.Math;
using Rong.EasyExcel;
using Rong.EasyExcel.Models;
using Rong.EasyExcel.Npoi;
using Rong.EasyExcel.Npoi.Export;
using Rong.EasyExcel.Npoi.Import;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace day07_3_WMS系统_Antd_UI.ServiceImpl
{
    public class EasyExcelImpl: IExcelService
    {
        /// <summary>
        /// 导入管理器
        /// </summary>
        private readonly IExcelImportManager excelImportManager;

        /// <summary>
        /// 导出管理器
        /// </summary>
        private readonly IExcelExportManager excelExportManager;


        public EasyExcelImpl()
        {

            NpoiExcelExportProvider mpoi = new NpoiExcelExportProvider(new NpoiCellStyleHandle(), new NpoiExcelHandle());
            excelExportManager = mpoi;


            NpoiExcelImportProvider nim = new NpoiExcelImportProvider(new NpoiExcelHandle());
            excelImportManager = nim;
        }

        /// <summary>
        /// 导出
        /// </summary>
        /// <param name="list"></param>
        /// <param name="path"></param>
        public void Export(List<UserExcelDto> list, string path)
        {
           byte[] buffer = excelExportManager.Export(list);
            File.WriteAllBytes(path, buffer);
        }


        /// <summary>
        /// 导入
        /// </summary>
        /// <param name="stream"></param>
        /// <returns></returns>
        public IEnumerable<UserExcelDto> Import(FileStream stream)
        {
            var dataOutputs = excelImportManager.Import<UserExcelDto>(stream, options =>
            {
                options.SheetIndex = 1;          // 第一个工作表，不是0
                options.HeaderRowIndex = 1;      // 第一行是表头
                options.DataRowStartIndex = 2;   // 第二行开始是数据

                options.CheckError();            // 配置完成后再检查
            });

            return dataOutputs.GetAllData();


            // // 2. 定义变量存储解析结果（ExcelSheetDataOutput<Product> 包含单 sheet 的数据）
            // List<ExcelSheetDataOutput<UserExcelDto>> data = new();

            //var dataOutputs =  excelImportManager.Import<UserExcelDto>(stream, a =>
            // {
            //     a.CheckError(); // 校验解析过程中的错误（如表头不匹配、数据类型错误）
            //     a.SheetIndex = 0; // 指定解析第 1 个 sheet（索引从 0 开始）
            // });

            //return dataOutputs.GetAllData();


        }
    }
}
