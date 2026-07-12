using day07_3_WMS系统_Antd_UI.Attributes;
using day07_3_WMS系统_Antd_UI.Model.Menu;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace day07_3_WMS系统_Antd_UI.Utils
{
    /// <summary>
    /// 反射工具类：扫描所有菜单页面
    /// </summary>
    public static class ReflectionMenuHelper
    {

        /// <summary>
        /// 扫描所有带 [Menu] 特性的 UserControl
        /// </summary>
        public static List<MenuInfo> ScanMenuControls()
        {
            //创建菜单列表，用来存储菜单
            List<MenuInfo> menuList = new List<MenuInfo>();

            //获取当前程序集
            Assembly assembly = Assembly.GetExecutingAssembly();
            //获取所有的types
            var types = assembly.GetTypes();
            //循环所有的type
            foreach (var type in types)
            {
                // 筛选条件：
                // 1. 是 窗体Form
                // 2. 有 MenuAttribute
                // 3. 不是抽象类
                //typeof(Form).IsAssignableFrom(type) 判断类型是否是窗体类型  //这个.IsAssignableFrom 是代表窗体的实例
                {
                    if (typeof(Form).IsAssignableFrom(type)
                    && type.IsClass && !type.IsAbstract)
                    {
                        //获取特性   如果满足：获取这个类上面的 MenuAttribute 标签
                        MenuAttribute attr = type.GetCustomAttribute<MenuAttribute>();

                        //如果有 [Menu] 标签，就加入菜单集合
                        if (attr != null)
                        {

                            menuList.Add(new MenuInfo()
                            {
                                Title = attr.Title,
                                Icon = attr.Icon,
                                Order = attr.Order,

                                // 把 [Menu] 标签上的权限编码保存到菜单实体里，
                                // 后面主窗体加载菜单时，就能根据这个编码判断是否显示。
                                PermissionCode = attr.PermissionCode,

                                ControlType = type
                            });
                        }
                    }
                }

            }

            // 进行排序
            menuList.Sort((a, b) => a.Order.CompareTo(b.Order));
            return menuList;
        }

        /// <summary>
        /// 反射创建 Form 实例
        /// </summary>
        public static Form CreateControl(Type type)
        {
            return Activator.CreateInstance(type) as Form;
        }
    }
}
