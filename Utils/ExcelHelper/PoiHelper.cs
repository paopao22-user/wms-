using NPOI.SS.UserModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace day07_3_WMS系统_Antd_UI.Utils.ExcelHelper
{
    public class PoiHelper
    {

        //public static DateTime? GetCellDateTimeValue(NPOI.SS.UserModel.ICell cell)
        //{
        //    if (cell == null || cell.CellType == CellType.Blank)
        //        return null;

        //    // Excel 日期通常以数字形式保存
        //    if (cell.CellType == CellType.Numeric &&
        //        DateUtil.IsCellDateFormatted(cell))
        //    {
        //        return cell.DateCellValue;
        //    }

        //    // 兼容文本形式的日期
        //    string text = cell.ToString()?.Trim() ?? "";

        //    return DateTime.TryParse(text, out DateTime dateTime)
        //        ? dateTime
        //        : null;
        //}
    }
}
