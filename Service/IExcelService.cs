using day07_3_WMS系统_Antd_UI.Model.ExcelModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace day07_3_WMS系统_Antd_UI.Service
{
    /// <summary>
    /// excel服务接口，提供Excel导入导出功能
    /// </summary>
    public interface IExcelService
    {

        public void Export(List<UserExcelDto> list, string path);


        public IEnumerable<UserExcelDto> Import(FileStream stream);

    }
}
