using day07_3_WMS系统_Antd_UI.Constants;
using day07_3_WMS系统_Antd_UI.Model;
using day07_3_WMS系统_Antd_UI.Service;
using day07_3_WMS系统_Antd_UI.Utils;
using day07_3_WMS系统_Antd_UI.Utils.ExcelHelper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using day07_3_WMS系统_Antd_UI.Model.ExcelModel;



namespace day07_3_WMS系统_Antd_UI.ServiceImpl
{
    public class RoleServiceImpl : IRoleService
    {

        //excal文件路径
        private readonly string _excelPath = ExcelConstant.EXCEL_DB_PATH;


        /// <summary>
        /// 读取 Role sheet 的全部原始数据。
        /// 
        /// 注意：这里不要只读未删除的数据。
        /// 因为软删除的数据也要保留在 Excel 里，只是页面不显示。
        /// </summary>
        private List<Role> GetAllRoleRows()
        {
            return MiniExcelHelper.QuerySheet<Role>(_excelPath, ExcelSheetNames.ROLE);
        }

        /// <summary>
        /// 安全保存 Role sheet。
        /// 
        /// 当前 SystemData.xlsx 实际有 User 和 Role 两张 sheet。
        /// 修改 Role 时，必须把 User 原样读出来再一起保存回去，
        /// 否则只保存 List<Role> 会导致工作簿变成单 Sheet，User 表可能丢失。
        /// 
        /// 后面如果加了 Permission / UserRole / RolePermission，
        /// 这里也要继续把那些 sheet 读出来并一起放进 Dictionary。
        /// </summary>
        private void SaveUserAndRoleSheets(List<Role> roles)
        {
            // 1. 读取 User sheet，保持用户数据不变
            List<MiniExcelDto> users = MiniExcelHelper.QuerySheet<MiniExcelDto>(_excelPath, ExcelSheetNames.USER);

            // 2. 读取 Permission sheet，保持权限数据不变
            // Permission sheet 第一次可能还不存在，所以这里用 QuerySheetOrEmpty
            List<Permission> permissions = MiniExcelHelper.QuerySheetOrEmpty<Permission>(_excelPath, ExcelSheetNames.PERMISSION);

            // 3. 读取 RolePermission sheet，保持角色权限关系不变
            // RolePermission sheet 第一次可能还不存在，所以这里用 QuerySheetOrEmpty
            List<RolePermission> rolePermissions =
                MiniExcelHelper.QuerySheetOrEmpty<RolePermission>(_excelPath, ExcelSheetNames.ROLE_PERMISSION);

            // 4. 读取 UserRole sheet，保持用户角色关系不变
            // UserRole sheet 第一次可能还不存在，所以这里用 QuerySheetOrEmpty
            List<UserRole> userRoles =
                MiniExcelHelper.QuerySheetOrEmpty<UserRole>(_excelPath, ExcelSheetNames.USER_ROLE);

            // 5. 组装多 Sheet 数据
            Dictionary<string, object> sheets = new Dictionary<string, object>
            {
                [ExcelSheetNames.USER] = users,
                [ExcelSheetNames.ROLE] = roles,
                [ExcelSheetNames.PERMISSION] = permissions,
                [ExcelSheetNames.USER_ROLE] = userRoles,
                [ExcelSheetNames.ROLE_PERMISSION] = rolePermissions
            };

            // 6. 一次性保存整个工作簿
            MiniExcelHelper.SaveSheets(_excelPath, sheets);
        }

        /// <summary>
        /// 获取所有角色
        /// </summary>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public List<Role> GetAllRoles()
        {
            //从miniexcel里面获取所有角色
            List<Role> allroles = MiniExcelHelper.QuerySheet<Role>(_excelPath, ExcelSheetNames.ROLE);
            //只返回未删除的角色
            return allroles.Where(r => r.IsDetected == false).ToList();
        }

        /// <summary>
        /// 通过角色id获取角色
        /// </summary>
        /// <param name="roleId"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public Role GetRoleById(string roleId)
        {
            // 1. 从 Excel 读取所有角色
            List<Role> allRoles = MiniExcelHelper.QuerySheet<Role>(_excelPath, ExcelSheetNames.ROLE);
            //.FirstOrDefault(...):从列表里找第一个满足条件的元素。 找到就返回那个元素，找不到返回null
            // 2. 从列表中找到第一个满足以下两个条件的角色：
            //    条件 A：RoleId 等于传入的 roleId（找到指定的那个角色）
            //    条件 B：IsDetected == false（这个角色没有被删除）
            //    如果找不到，返回 null
            return allRoles.FirstOrDefault(r => r.RoleId == roleId && r.IsDetected == false);

        }

        /// <summary>
        /// 新增角色
        /// </summary>
        /// <param name="role"></param>
        /// <exception cref="NotImplementedException"></exception>
        public void AddRole(Role role)
        {
            //生成雪花id
            role.RoleId = SnowflakeIdGenerator.Instance.NextId().ToString();
            //设置创建时间
            role.CreateTime = DateTime.Now;
            //设置更新时间
            role.UpdateTime = DateTime.Now;
            //设置未删除
            role.IsDetected = false;

            //追加到excel
            //MiniExcelHelper.Insert(_excelPath, role);

            // 读取 Role sheet 的全部数据
            List<Role> allRoles = GetAllRoleRows();

            // 把新角色加入 Role 列表
            allRoles.Add(role);

            // 多 Sheet 安全保存：保存 Role 的同时保留 User
            SaveUserAndRoleSheets(allRoles);
        }

        /// <summary>
        /// 修改角色
        /// </summary>
        /// <param name="role"></param>
        /// <exception cref="NotImplementedException"></exception>
        public void UpdateRole(Role role)
        {
            ////设置更新时间
            //role.UpdateTime = DateTime.Now;
            ////用roleid作为主键跟新
            //MiniExcelHelper.Update(_excelPath,role, nameof(Role.RoleId));


            // 读取 Role sheet 的全部数据
            List<Role> allRoles = GetAllRoleRows();

            // 找到要修改的那一行
            Role oldRole = allRoles.FirstOrDefault(r => r.RoleId == role.RoleId);

            if (oldRole == null)
            {
                return;
            }

            // 只修改页面允许编辑的字段
            oldRole.RoleName = role.RoleName;
            oldRole.RoleCode = role.RoleCode;
            oldRole.RoleDesc = role.RoleDesc;
            oldRole.IsEnable = role.IsEnable;

            // 修改更新时间
            oldRole.UpdateTime = DateTime.Now;

            // 不要改 RoleId / CreateTime / IsDetected
            // 多 Sheet 安全保存：保存 Role 的同时保留 User
            SaveUserAndRoleSheets(allRoles);
        }

        /// <summary>
        /// 删除角色
        /// </summary>
        /// <param name="roleId"></param>
        /// <exception cref="NotImplementedException"></exception>
        public void DeleteRoleById(string roleId)
        {
            ////查出这个角色
            //Role role =  GetRoleById(roleId);
            //if(role != null)
            //{
            //    //标记为已删除
            //    role.IsDetected = true;
            //    role.UpdateTime = DateTime.Now; //修改更新时间
            //    //更新回excel
            //    MiniExcelHelper.Update(_excelPath, role, nameof(Role.RoleId));
            //}


            // 读取 Role sheet 的全部数据
            List<Role> allRoles = GetAllRoleRows();

            // 找到未删除的目标角色
            Role role = allRoles.FirstOrDefault(r => r.RoleId == roleId && r.IsDetected == false);

            if (role == null)
            {
                return;
            }

            // 标记为已删除
            role.IsDetected = true;
            role.UpdateTime = DateTime.Now;

            // 多 Sheet 安全保存：保存 Role 的同时保留 User
            SaveUserAndRoleSheets(allRoles);
        }

        /// <summary>
        /// 检查角色编码是否存在
        /// </summary>
        /// <param name="roleCode"></param>
        /// <param name="excludeId"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public bool CheckRoleCodeExist(string roleCode, string excludeId = null)
        {
            List<Role> allRoles = GetAllRoles();
            return allRoles.Any(r =>
                r.RoleCode == roleCode.Trim() &&
                (excludeId == null || r.RoleId != excludeId)
            );
        }

        /// <summary>
        /// 检查角色名称是否存在
        /// </summary>
        /// <param name="roleName"></param>
        /// <param name="excludeId"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public bool CheckRoleNameExist(string roleName, string excludeId = null)
        {
            //1.获取所有角色
            List<Role> allRoles = GetAllRoles();
            //.Any(条件) = "有没有任何一个元素满足这个条件？"  有就返回true,没有返回false
            // 2. 用 Any 判断：有没有任何一个角色满足以下两个条件？
            //    条件 A：角色名称 == 我要检查的名称（去掉首尾空格）
            //    条件 B：如果是新增（excludeId 为 null），不排除任何角色
            //            如果是编辑（excludeId 有值），排除自己（不检查自己）
            //
            //    两个条件同时满足 → 说明名称已被别人使用 → 返回 true
            //excludeId 的作用就是：新增时检查所有人，编辑时检查除自己以外的人。防止编辑时把自己的名字当成"重复"。
            return allRoles.Any(r =>
                r.RoleName == roleName.Trim() &&
                (excludeId == null || r.RoleId != excludeId)
            );
        }

    
      
    }
}
