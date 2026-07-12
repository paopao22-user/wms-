using day07_3_WMS系统_Antd_UI.Constants;
using day07_3_WMS系统_Antd_UI.Model;
using day07_3_WMS系统_Antd_UI.Model.ExcelModel;
using MiniExcelLibs;
using System.Reflection;

namespace day07_3_WMS系统_Antd_UI.Utils.ExcelHelper
{
    public static class MiniExcelHelper
    {
        private const string UserIdPropertyName = nameof(MiniExcelDto.UserId);

        #region 通用查询
        /// <summary>
        /// 查询Excel全部数据。
        /// </summary>
        public static List<T> QueryAll<T>(string filePath) where T : class, new()
        {
            if (!File.Exists(filePath))
            {
                return new List<T>();
            }

            return MiniExcel.Query<T>(filePath).ToList();
        }

        /// <summary>
        /// 查询 重载，这个主要是查表的
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="filePath"></param>
        /// <param name="sheetName"></param>
        /// <returns></returns>
        public static List<T> QuerySheet<T>(string filePath, string sheetName) where T : class, new()
        {
            if (!File.Exists(filePath))
            {
                return new List<T>();
            }

            return MiniExcel.Query<T>(filePath, sheetName: sheetName).ToList();
        }


        /// <summary>
        /// 安全读取某个 sheet。
        /// 
        /// 使用场景：
        /// 比如 Permission sheet 第一次还没有创建，
        /// 直接 QuerySheet 会因为找不到 sheet 报错。
        /// 
        /// 这个方法读不到 sheet 时返回空集合，
        /// 这样新增第一条权限时，就可以从空列表开始添加。
        /// </summary>
        public static List<T> QuerySheetOrEmpty<T>(string filePath, string sheetName) where T : class, new()
        {
            if (!File.Exists(filePath))
            {
                return new List<T>();
            }

            try
            {
                return QuerySheet<T>(filePath, sheetName);
            }
            catch
            {
                // 当前项目里主要用于“新 sheet 第一次不存在”的情况。
                // 比如 Permission / UserRole / RolePermission 第一次还没生成。
                return new List<T>();
            }
        }

        /// <summary>
        /// 根据主键字段和值查询一行数据。
        /// </summary>
        public static T? GetById<T>(string filePath, string id, string primaryKeyPropName) where T : class, new()
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                throw new ArgumentException("Id不能为空", nameof(id));
            }

            PropertyInfo keyProp = GetKeyProperty<T>(primaryKeyPropName);
            return QueryAll<T>(filePath)
                .FirstOrDefault(item => IsSameKey(keyProp.GetValue(item), id));
        }
        #endregion

        #region 通用新增
        /// <summary>
        /// 新增单行数据到Excel末尾。
        /// </summary>
        public static void Insert<T>(string filePath, T model) where T : class, new()
        {
            if (model == null)
            {
                throw new ArgumentNullException(nameof(model));
            }

            BatchInsert(filePath, new List<T> { model });
        }

        /// <summary>
        /// 批量新增多行数据到Excel末尾。
        /// </summary>
        public static void BatchInsert<T>(string filePath, List<T> addList) where T : class, new()
        {
            if (addList == null)
            {
                throw new ArgumentNullException(nameof(addList));
            }

            List<T> allData = QueryAll<T>(filePath);
            allData.AddRange(addList);
            ExportToFile(filePath, allData);
        }
        #endregion

        #region 通用修改
        /// <summary>
        /// 根据主键字段更新一行数据。
        /// </summary>
        public static bool Update<T>(string filePath, T updateModel, string primaryKeyPropName) where T : class, new()
        {
            if (updateModel == null)
            {
                throw new ArgumentNullException(nameof(updateModel));
            }

            List<T> allData = QueryAll<T>(filePath);
            PropertyInfo keyProp = GetKeyProperty<T>(primaryKeyPropName);
            object? targetKey = keyProp.GetValue(updateModel);

            for (int i = 0; i < allData.Count; i++)
            {
                if (IsSameKey(keyProp.GetValue(allData[i]), targetKey))
                {
                    allData[i] = updateModel;
                    ExportToFile(filePath, allData);
                    return true;
                }
            }

            return false;
        }
        #endregion

        #region 通用删除
        /// <summary>
        /// 根据主键字段和值删除一行数据。
        /// </summary>
        public static bool Delete<T>(string filePath, string primaryKeyPropName, object id) where T : class, new()
        {
            if (id == null)
            {
                throw new ArgumentNullException(nameof(id));
            }

            List<T> allData = QueryAll<T>(filePath);
            PropertyInfo keyProp = GetKeyProperty<T>(primaryKeyPropName);
            int oldCount = allData.Count;

            List<T> newData = allData
                .Where(item => !IsSameKey(keyProp.GetValue(item), id))
                .ToList();

            if (newData.Count == oldCount)
            {
                return false;
            }

            ExportToFile(filePath, newData);
            return true;
        }
        #endregion

        #region MiniExcelDto专用API
        public static MiniExcelDto? GetByUserId(string filePath, string userId)
        {
            return GetById<MiniExcelDto>(filePath, userId, UserIdPropertyName);
        }

        public static void InsertUser(string filePath, MiniExcelDto user)
        {
            Insert(filePath, user);
        }

        public static bool UpdateUserById(string filePath, MiniExcelDto user)
        {
            return Update(filePath, user, UserIdPropertyName);
        }

        public static bool DeleteUserById(string filePath, string userId)
        {
            return Delete<MiniExcelDto>(filePath, UserIdPropertyName, userId);
        }
        #endregion

        #region 导入导出
        /// <summary>
        /// 从用户选择的Excel文件导入数据。
        /// </summary>
        public static List<T> BatchUploadImport<T>(string selectFilePath) where T : class, new()
        {
            return QueryAll<T>(selectFilePath);
        }

        /// <summary>
        /// 导入重载
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="selectFilePath"></param>
        /// <param name="sheetName"></param>
        /// <returns></returns>
        public static List<T> BatchUploadImport<T>(string selectFilePath, string sheetName) where T : class, new()
        {
            return QuerySheet<T>(selectFilePath, sheetName);
        }

        /// <summary>
        /// 将数据导出到Excel文件，存在则覆盖。
        /// </summary>
        public static void ExportToFile<T>(string savePath, List<T> dataList) where T : class, new()
        {
            if (dataList == null)
            {
                throw new ArgumentNullException(nameof(dataList));
            }

            string? directory = Path.GetDirectoryName(savePath);
            if (!string.IsNullOrWhiteSpace(directory))
            {
                Directory.CreateDirectory(directory);
            }

            if (File.Exists(savePath))
            {
                File.Delete(savePath);
            }

            MiniExcel.SaveAs(savePath, dataList);
        }


        /// <summary>
        /// 多 Sheet 保存。
        /// 
        /// 注意：
        /// 普通 MiniExcel.SaveAs(filePath, List<Role>) 只会保存一个表，
        /// 对 SystemData.xlsx 这种多 Sheet 文件来说，可能会把 User 表覆盖掉。
        /// 
        /// 所以多 Sheet 文件要用 Dictionary<string, object>，
        /// key 是 sheet 名称，value 是这个 sheet 对应的数据列表。
        /// </summary>
        public static void SaveSheets(string savePath, Dictionary<string, object> sheets)
        {
            if (sheets == null)
            {
                throw new ArgumentNullException(nameof(sheets));
            }

            if (sheets.Count == 0)
            {
                throw new ArgumentException("至少需要保存一个 sheet", nameof(sheets));
            }

            string? directory = Path.GetDirectoryName(savePath);
            if (!string.IsNullOrWhiteSpace(directory))
            {
                Directory.CreateDirectory(directory);
            }

            // 先写到临时文件，写成功后再替换原文件。
            // 这样比直接删除原文件再 SaveAs 安全一点。
            string tempPath = Path.Combine(
                string.IsNullOrWhiteSpace(directory) ? Directory.GetCurrentDirectory() : directory,
                $"{Path.GetFileNameWithoutExtension(savePath)}_{Guid.NewGuid():N}.tmp.xlsx");

            try
            {
                MiniExcel.SaveAs(tempPath, sheets);

                if (File.Exists(savePath))
                {
                    File.Delete(savePath);
                }

                File.Move(tempPath, savePath);
            }
            finally
            {
                // 如果中途失败，清理临时文件。
                if (File.Exists(tempPath))
                {
                    File.Delete(tempPath);
                }
            }
        }

        #endregion

        #region 私有工具
        private static PropertyInfo GetKeyProperty<T>(string primaryKeyPropName)
        {
            PropertyInfo? keyProp = typeof(T).GetProperty(primaryKeyPropName);
            if (keyProp == null)
            {
                throw new Exception($"实体不存在主键字段：{primaryKeyPropName}");
            }

            return keyProp;
        }

        private static bool IsSameKey(object? left, object? right)
        {
            return string.Equals(
                Convert.ToString(left),
                Convert.ToString(right),
                StringComparison.OrdinalIgnoreCase);
        }
        #endregion
    }
}
