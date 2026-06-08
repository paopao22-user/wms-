using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace day07_3_WMS系统_Antd_UI.ThreadLocalDb
{
    public class CodeThreadLocal
    {
        private static ThreadLocal<int> CodeDB {  get; set; } = new ThreadLocal<int>();

        public static int GetCodeDB()
        {
            return CodeDB.Value;
        }

        public static void SetCodeDB(int code)
        {
            CodeDB.Value = code;
        }

    }
}
