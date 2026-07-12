using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace day07_3_WMS系统_Antd_UI.Utils.ExcelHelper
{
    /// <summary>
    /// 通用实体反射工具，支持任意Model映射Excel，无需固定Student实体
    /// </summary>
    public static class ModelReflectHelper
    {
        /// <summary>
        /// 获取实体所有公开属性
        /// </summary>
        /// <typeparam name="T">任意实体类</typeparam>
        /// <returns>属性信息数组</returns>
        public static PropertyInfo[] GetModelProperties<T>()
        {
            // 获取当前类型所有公共实例属性
            return typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance);
        }

        /// <summary>
        /// 获取属性显示名称（优先取Description/DisplayName注解，无注解则取属性名）
        /// </summary>
        /// <param name="prop">属性对象</param>
        /// <returns>表头显示文字</returns>
        public static string GetPropertyHeaderName(PropertyInfo prop)
        {
            // 读取DisplayName特性
            var displayAttr = prop.GetCustomAttributes(typeof(DisplayNameAttribute), false)
                                  .FirstOrDefault() as DisplayNameAttribute;
            if (displayAttr != null && !string.IsNullOrEmpty(displayAttr.DisplayName))
            {
                return displayAttr.DisplayName;
            }
            // 读取Description特性
            var descAttr = prop.GetCustomAttributes(typeof(DescriptionAttribute), false)
                               .FirstOrDefault() as DescriptionAttribute;
            if (descAttr != null && !string.IsNullOrEmpty(descAttr.Description))
            {
                return descAttr.Description;
            }
            // 无注解返回属性原名
            return prop.Name;
        }

        /// <summary>
        /// List<T> 转 DataTable
        /// </summary>
        /// <typeparam name="T">任意实体</typeparam>
        /// <param name="list">实体集合</param>
        /// <returns>数据表</returns>
        public static DataTable ListToDataTable<T>(List<T> list) where T : new()
        {
            DataTable dt = new DataTable();
            // 获取实体属性
            PropertyInfo[] props = GetModelProperties<T>();
            // 循环创建表头列
            foreach (var p in props)
            {
                string header = GetPropertyHeaderName(p);
                dt.Columns.Add(header);
            }
            // 填充每一行数据
            foreach (var model in list)
            {
                DataRow dr = dt.NewRow();
                for (int i = 0; i < props.Length; i++)
                {
                    var val = props[i].GetValue(model);
                    dr[i] = val ?? "";
                }
                dt.Rows.Add(dr);
            }
            return dt;
        }

        /// <summary>
        /// DataTable 转 List<T> 任意实体
        /// </summary>
        /// <typeparam name="T">实体类型</typeparam>
        /// <param name="dt">数据表</param>
        /// <returns>实体集合</returns>
        public static List<T> DataTableToList<T>(DataTable dt) where T : new()
        {
            List<T> result = new List<T>();
            PropertyInfo[] props = GetModelProperties<T>();
            // 遍历数据表每一行
            foreach (DataRow row in dt.Rows)
            {
                T model = new T();
                // 遍历所有属性赋值
                foreach (var prop in props)
                {
                    string headerName = GetPropertyHeaderName(prop);
                    // 列不存在直接跳过
                    if (!dt.Columns.Contains(headerName)) continue;
                    // 获取单元格原始值
                    object cellValue = row[headerName];
                    if (cellValue == DBNull.Value) cellValue = null;
                    // 类型转换赋值
                    try
                    {
                        object convertVal = Convert.ChangeType(cellValue, prop.PropertyType);
                        prop.SetValue(model, convertVal);
                    }
                    catch
                    {
                        // 转换失败不报错，保持默认值
                    }
                }
                result.Add(model);
            }
            return result;
        }
    }
}
