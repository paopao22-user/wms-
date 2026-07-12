# WMS 仓库管理系统

这是一个基于 **.NET 8 WinForms** 和 **AntdUI** 开发的 WMS 仓库管理系统练习项目。项目以本地 Excel 文件作为数据存储，主要用于练习 WinForms 窗体开发、用户管理、角色管理、权限管理、Excel 多 Sheet 读写以及基础 RBAC 授权流程。

## 项目简介

项目当前重点是用户、角色、权限三类基础数据，以及它们之间的授权关系。

目前数据主要保存在：

```text
bin\Debug\net8.0-windows\Users\SystemData.xlsx
```

当前核心 Sheet：

```text
User
Role
Permission
UserRole
RolePermission
```

其中：

- `User`：用户基础信息
- `Role`：角色基础信息
- `Permission`：权限基础信息
- `UserRole`：用户和角色的关系
- `RolePermission`：角色和权限的关系

## 技术栈

- C# / .NET 8
- WinForms
- AntdUI
- MiniExcel
- NPOI
- Rong.EasyExcel
- Microsoft.Extensions.Logging
- Karambolo.Extensions.Logging.File
- Gitee / Git

## 已实现功能

### 登录与注册

- 登录窗口
- 注册窗口
- 验证码校验
- 记住用户信息
- 登录成功后进入主窗体
- 当前登录用户通过 `UserDbContext` 保存

### 用户管理

- 用户列表展示
- 用户查询
- 新增用户
- 编辑用户
- 删除用户
- 导入 Excel
- 导出 Excel
- 分页显示
- 分配角色

当前主要练习了多种 Excel 方案：

- 普通用户管理
- NPOI / POI 版本
- EasyExcel 版本
- MiniExcel 版本

### 角色管理

- 角色列表展示
- 按角色名称、角色编码、状态查询
- 新增角色
- 编辑角色
- 软删除角色
- 导入角色 Excel
- 导出角色 Excel
- 分配权限

角色数据读取和保存使用 `Role` Sheet。

### 权限管理

- 权限列表展示
- 按权限名称、权限编码、状态查询
- 新增权限
- 编辑权限
- 软删除权限
- 导入权限 Excel
- 导出权限 Excel

权限数据读取和保存使用 `Permission` Sheet。

### 角色分配权限

通过 `FrmRolePermissionEdit` 给角色分配权限。

处理流程：

```text
选中角色
-> 打开分配权限窗口
-> 读取所有启用权限
-> 读取当前角色已有权限
-> 默认勾选已有权限
-> 保存到 RolePermission Sheet
```

### 用户分配角色

通过 `FrmUserRoleEdit` 给用户分配角色。

处理流程：

```text
选中用户
-> 打开分配角色窗口
-> 读取所有启用角色
-> 读取当前用户已有角色
-> 默认勾选已有角色
-> 保存到 UserRole Sheet
```

### 用户权限判断

通过 `IUserPermissionService` / `UserPermissionServiceImpl` 查询用户最终拥有的权限编码。

授权链路：

```text
UserId
-> UserRole
-> RoleId
-> RolePermission
-> PermissionId
-> PermissionCode
```

示例：

```text
用户 kk
-> 拥有角色 操作员01
-> 角色拥有权限 角色管理
-> 最终权限编码 role:manager
```

### 动态菜单

项目通过 `[Menu]` 特性和反射扫描窗体，动态生成左侧菜单。

相关文件：

```text
Attributes\MenuAttribute.cs
Model\Menu\MenuInfo.cs
Utils\ReflectionMenuHelper.cs
Ui\Main\FrmNewMain.cs
```

当前已经为菜单预留了 `PermissionCode` 字段，后续可以根据当前用户权限编码控制菜单显示。

## Excel 多 Sheet 保存

项目中的角色、权限、角色权限、用户角色等模块使用多 Sheet 安全保存方式。

核心思路：

```text
1. 读取当前工作簿中已有 Sheet
2. 只修改当前业务对应的数据列表
3. 其他 Sheet 保持原数据
4. 使用 Dictionary<string, object> 一次性保存整个工作簿
```

这样可以避免只保存某一个列表时覆盖整个 `SystemData.xlsx`，导致其他 Sheet 数据丢失。

核心工具：

```text
Utils\ExcelHelper\MiniExcelHelper.cs
```

常用方法：

- `QuerySheet<T>(filePath, sheetName)`
- `QuerySheetOrEmpty<T>(filePath, sheetName)`
- `SaveSheets(savePath, sheets)`

Sheet 名统一维护在：

```text
Constants\ExcelSheetNames.cs
```

## 项目结构

```text
day07-3-WMS系统-Antd_UI
├── Attributes          # 自定义特性，例如 MenuAttribute
├── Constants           # 常量配置，例如 ExcelSheetNames
├── Enum                # 枚举定义
├── Model               # 数据模型
│   ├── DB              # 本地数据仓库模型
│   ├── ExcelModel      # Excel DTO
│   ├── GlobalInfo      # 全局用户信息
│   ├── Menu            # 菜单模型
│   └── Page            # 分页模型
├── MyException         # 自定义异常
├── Properties          # WinForms 资源配置
├── Resources           # 图片资源
├── Service             # 服务接口
├── ServiceImpl         # 服务实现
├── ThreadLocalDb       # 当前登录用户、验证码等上下文
├── Ui
│   └── Main            # 登录、注册、主窗体、管理页面、编辑弹窗
├── UserControls        # 自定义用户控件
├── Utils               # 工具类
│   └── ExcelHelper     # Excel 读写工具
├── Program.cs          # 程序入口
└── day07-3-WMS系统-Antd_UI.csproj
```

## 主要页面

```text
FrmLogin                 登录页
FrmRegister              注册页
FrmNewMain               主窗体
FrmHome                  首页
FrmUserManager4          用户管理 MiniExcel 版本
FrmOpenEdit              用户新增 / 编辑
FrmRoleManager           角色管理
FrmRoleEdit              角色新增 / 编辑
FrmPermissionManager     权限管理
FrmPermissionEdit        权限新增 / 编辑
FrmRolePermissionEdit    角色分配权限
FrmUserRoleEdit          用户分配角色
```

## 主要模型

```text
User             用户
Role             角色
Permission       权限
UserRole         用户角色关系
RolePermission   角色权限关系
BaseEntity       基础实体
```

## 运行环境

需要安装：

- Windows
- Visual Studio 2022
- .NET 8 SDK

推荐使用 Visual Studio 打开项目文件：

```text
day07-3-WMS系统-Antd_UI.csproj
```

## 如何运行

### 使用 Visual Studio

1. 克隆仓库到本地。
2. 使用 Visual Studio 打开项目。
3. 等待 NuGet 包自动还原。
4. 选择 Debug 配置。
5. 启动项目。

### 使用命令行

```powershell
dotnet restore
dotnet build
dotnet run
```

## 默认测试账号

项目中保留了学习阶段使用的本地测试账号，具体以 `SystemData.xlsx` 或本地用户数据文件为准。

常见测试账号：

```text
账号：admin
密码：123456
```

如果本地数据已被修改，请以当前 `Users` 目录下的数据文件为准。

## 学习重点

这个项目适合练习：

- WinForms 窗体跳转
- AntdUI 控件使用
- 事件绑定
- DataGridView 数据展示
- 查询、分页、导入、导出
- 面向接口编程
- Service / ServiceImpl 分层
- Excel 多 Sheet 读写
- 软删除
- 用户、角色、权限模型设计
- RBAC 授权流程
- Git / Gitee 提交和推送流程

## 注意事项

- `bin/`、`obj/` 是构建输出目录，正常项目不建议提交到仓库。
- `SystemData.xlsx` 是本地数据文件，如果里面有真实账号、手机号、邮箱等信息，公开仓库前需要先清理。
- 授权码、Token、密码、SMTP 配置等敏感信息不要提交到公开仓库。
- Excel 文件被 WPS、Excel 或程序占用时，保存可能失败，需要先关闭占用文件的软件。
- 菜单权限过滤目前属于可继续完善部分，当前核心 RBAC 数据链路已经具备。

## 后续计划

- 补充 `.gitignore`，排除 `bin/`、`obj/` 等构建产物。
- 完善菜单级授权过滤。
- 增加按钮级权限控制。
- 优化用户、角色、权限管理页面的重复代码。
- 抽取通用增删改查接口和基础服务。
- 增加更清晰的异常提示。
- 后续可考虑从 Excel 存储迁移到数据库。
