# WMS 温湿度管理系统

一个基于 **.NET 8 WinForms** 和 **AntdUI** 开发的 WMS 温湿度管理系统练习项目。项目主要用于学习 WinForms 桌面应用开发、登录注册流程、验证码校验、本地用户数据管理和日志记录等基础业务模块。

## 项目简介

本项目以 WMS 系统为练习场景，目前重点实现了用户登录、注册、邮箱验证码、用户账号生成、本地用户数据服务和日志记录等功能。项目结构按界面层、服务层、模型层、工具层进行拆分，适合作为 C# WinForms 入门到小型业务项目练习。

## 技术栈

- C# / .NET 8
- WinForms
- AntdUI
- Microsoft.Extensions.Logging
- Karambolo.Extensions.Logging.File
- Gitee / Git

## 已实现功能

- 登录窗口
  - 账号、密码输入校验
  - 登录按钮状态控制
  - 登录成功后进入主窗口
  - 登录失败提示与密码框清空

- 注册窗口
  - 昵称、手机号、邮箱、密码、确认密码、验证码输入
  - 表单合法性校验
  - 邮箱验证码发送
  - 验证码正确性校验
  - 验证码过期校验
  - 注册成功后生成系统账号
  - 注册成功后提示账号并返回登录页

- 用户服务
  - 本地用户列表管理
  - 用户登录校验
  - 手机号重复检测
  - 用户注册保存

- 验证码服务
  - 随机验证码生成
  - 邮件验证码发送
  - 验证码有效期判断

- 日志工具
  - Debug / Error / Warning / Critical / Information 日志入口
  - 控制台日志输出
  - 本地文件日志追加写入
  - 按日期生成日志文件

## 项目结构

```text
day07-3-WMS系统-Antd_UI
├── Constants          # 常量配置
├── Enum               # 枚举定义
├── Model              # 数据模型
│   └── DB             # 本地数据仓库模型
├── MyException        # 自定义异常
├── Service            # 服务接口
├── ServiceImpl        # 服务实现
├── ThreadLocalDb      # 线程本地数据练习
├── Ui
│   └── Main           # 登录、注册、主窗口
├── Utils              # 工具类
├── Resources          # 图片等资源
├── Program.cs         # 程序入口
└── day07-3-WMS系统-Antd_UI.csproj
```

## 运行环境

需要安装：

- Windows
- .NET 8 SDK 或支持 .NET 8 的 Visual Studio
- Visual Studio 2022

推荐使用 Visual Studio 打开项目，然后直接运行。

## 如何运行

### 使用 Visual Studio

1. 克隆仓库到本地。
2. 使用 Visual Studio 打开项目文件：

```text
day07-3-WMS系统-Antd_UI.csproj
```

3. 等待 NuGet 包自动还原。
4. 选择 Debug 配置运行项目。

### 使用命令行

```powershell
dotnet restore
dotnet build
dotnet run
```

## 默认测试账号

项目初始化了一个管理员账号，便于测试登录流程：

```text
账号：admin
密码：123456
```

## 学习重点

这个项目适合练习以下内容：

- WinForms 窗体跳转
- `ShowDialog()` 模态窗口
- 事件绑定与按钮点击事件
- 文本框输入校验
- 面向接口编程
- Service / ServiceImpl 分层
- 本地内存数据模拟
- 邮箱验证码业务流程
- 随机账号生成
- 自定义日志工具
- Git 和 Gitee 基础上传流程

## 注意事项

- 邮件验证码功能需要正确配置邮箱 SMTP 信息。
- 授权码、Token、密码等敏感信息不要提交到公开仓库。
- `bin/`、`obj/`、`.vs/` 等构建输出目录不建议提交到仓库。
- 当前项目仍是学习项目，部分功能还在完善中。

## 后续计划

- 完善用户数据持久化，例如保存到 txt、json 或数据库。
- 优化验证码倒计时逻辑。
- 完善随机账号防重复逻辑。
- 增加单元测试项目。
- 清理构建产物并补充 `.gitignore`。
- 优化界面交互和异常处理。

