# DailyApp · 我的日常

DailyApp 是一个基于 **WPF (.NET 6) + ASP.NET Core Web API + EF Core + SQL Server** 的个人日常事务桌面应用，使用 **Prism MVVM** 组织客户端代码，使用 **MaterialDesignInXAML** 构建界面。应用提供账号登录与注册、待办事项、备忘录、首页数据看板以及主题配色个性化功能。

项目采用前后端分离结构：`DailyApp` 是桌面客户端，`DailyApp.WebApi` 是 REST 接口服务，两者通过 HTTP + JSON 通信，数据持久化到 SQL Server。

## 界面截图

以下截图均来自实际运行的客户端（演示数据）。

| 登录窗口 | 首页看板 |
| --- | --- |
| <img src="docs/screenshots/login.png" width="420" alt="登录窗口"> | <img src="docs/screenshots/home.png" width="420" alt="首页看板"> |

| 待办事项 | 添加待办 |
| --- | --- |
| <img src="docs/screenshots/wait.png" width="420" alt="待办事项列表"> | <img src="docs/screenshots/add-wait.png" width="420" alt="右侧抽屉添加待办"> |

| 备忘录 | 添加备忘录 |
| --- | --- |
| <img src="docs/screenshots/memo.png" width="420" alt="备忘录列表"> | <img src="docs/screenshots/add-memo.png" width="420" alt="右侧抽屉添加备忘录"> |

| 设置 | 个性化主题与配色 |
| --- | --- |
| <img src="docs/screenshots/settings.png" width="420" alt="设置页面"> | <img src="docs/screenshots/personal.png" width="420" alt="个性化主题和配色"> |

> 截图使用演示账号 `demo@dailyapp.local`（演示用户），对应数据为 6 条待办（2 条已完成、4 条待办中）和 4 条备忘录。项目没有内置数据库种子脚本；该账号与示例数据仅存在于生成截图时的本地数据库中，新环境请通过注册页创建账号后自行录入数据。

## 功能特性

### 1. 登录与注册

- 使用邮箱账号 + 密码登录，登录成功后进入主界面并显示用户名。
- 注册时校验用户名、邮箱、密码及确认密码，密码不一致或字段为空时在界面提示。
- 登录失败（账号不存在、密码错误、账号已删除）时提示“账号或密码错误!”。
- “忘记密码”入口仅展示“该功能暂未开放!”占位页面。
- 登录状态保存在客户端内存中，未实现注销与“记住密码”。

### 2. 首页数据看板

- 顶部显示当前用户问候语和当天日期（含星期）。
- 四个统计卡片：待办汇总数、已完成数、完成比例、备忘录数量；“汇总”“已完成”“备忘录”卡片可跳转到对应列表页（“完成比例”卡片仅展示）。
- “待办事项”列表只展示当前用户未完成的待办，支持：
  - 点击右上角 `+` 快速添加待办；
  - 双击列表项打开编辑对话框；
  - 使用右侧开关切换完成状态，完成后刷新列表与统计；
- “备忘录”列表展示当前用户全部备忘录，支持快速添加和双击编辑。
- 统计卡片和列表数据通过接口加载；列表页添加、删除后会发布事件（`MessageEvent4` / `MessageEvent5`）刷新首页数据。

### 3. 待办事项

- 卡片式展示所有待办事项，蓝色表示待办中，绿色表示已完成。
- 支持按标题关键字搜索，按状态筛选（全部 / 待办 / 已完成），按回车触发查询。
- 右上角“添加待办事项”打开右侧抽屉，可设置状态、标题和内容后添加。
- 卡片右上角菜单提供删除操作，删除前有确认提示。
- 列表为空时显示空状态图片。

### 4. 备忘录

- 卡片式展示当前用户的备忘录，支持按标题关键字搜索（按回车触发）。
- 右上角“添加备忘录”打开右侧抽屉，填写标题和内容后添加。
- 卡片右上角菜单提供删除操作，删除前有确认提示。
- 列表为空时显示空状态图片。

### 5. 设置

- **个性化**：切换浅色/深色主题，并从 Material Design 色板中选择主色；使用 `PaletteHelper` 即时应用主题。
- **系统设置**：当前为空白占位页面。
- **关于更多**：展示简单的作者信息占位内容。
- 主题和配色只在当前运行期间生效，重启客户端后会恢复默认深色主题。

### 6. 其他交互

- 主窗口支持左侧抽屉菜单、顶部后退/前进导航，以及区域导航记录。
- 首页的添加/编辑使用自定义 `DialogHostService` 弹框；待办/备忘录列表页的添加使用 `MaterialDesign` 的右侧抽屉。
- 登录窗口和“添加待办”弹框使用 MaterialDesign `Snackbar` 展示校验/提示信息。

## 技术栈

| 层次 | 技术 |
| --- | --- |
| 桌面客户端 | WPF、.NET 6（`net6.0-windows`）、XAML |
| 客户端框架 | Prism.DryIoc 9.0.537、Prism.Mvvm、Prism.Regions、EventAggregator |
| 客户端 UI | MaterialDesignInXAML（`MaterialDesignThemes` 4.9.0） |
| 客户端网络 | RestSharp 106.15.0、Newtonsoft.Json 13.0.4 |
| 客户端配置 | Microsoft.Extensions.Configuration.Json 6.0.1 |
| 服务端 | ASP.NET Core Web API、.NET 6 |
| 数据访问 | Entity Framework Core 6.0.35（SqlServer / Relational / Tools / Design） |
| 数据库 | SQL Server（本机默认实例、Windows 身份验证） |
| 接口文档 | Swagger / Swashbuckle.AspNetCore 6.5.0 |
| 数据迁移 | EF Core Migrations |

## 项目结构

```text
DailyApp/
├─ DailyApp/                              # WPF 客户端
│  ├─ Views/                              # 主窗口、首页、待办、备忘录、设置、对话框
│  │  ├─ Dialogs/                         # 添加/编辑待办与备忘录的用户控件
│  │  ├─ MainWin.xaml                     # 应用主窗口
│  │  ├─ HomeUC.xaml                      # 首页看板
│  │  ├─ WaitUC.xaml                      # 待办列表
│  │  ├─ MemoUC.xaml                      # 备忘录列表
│  │  ├─ SettingsUC.xaml                  # 设置容器
│  │  ├─ PersonalUC.xaml                  # 个性化页面
│  │  ├─ SysSetUC.xaml                    # 系统设置（占位）
│  │  └─ AboutUsUC.xaml                   # 关于更多（占位）
│  ├─ ViewModels/                         # MVVM 视图模型
│  │  └─ Dialogs/                         # 添加/编辑弹框视图模型
│  ├─ Models/                             # 菜单、统计面板、事件消息等模型
│  ├─ DTO/                                # 客户端使用的接口数据模型
│  ├─ HttpClients/                        # ApiRequest / ApiResponse / HttpRestClient
│  ├─ Service/                            # DialogHostService、IDialogHostAware
│  ├─ Converters/                         # Color → Brush 转换器
│  ├─ StyleDic/                           # 操作按钮样式资源
│  ├─ Images/                             # 登录背景图与空状态图
│  ├─ Resource/Fonts/                     # 图标字体
│  ├─ App.xaml / App.xaml.cs              # Prism 启动、依赖注入、导航与对话框注册
│  ├─ AppConfig.cs                        # 读取 appsettings.json 中的 API 地址
│  └─ appsettings.json                    # 客户端 API 基地址配置
├─ DailyApp.WebApi/                       # ASP.NET Core Web API 服务
│  ├─ Controllers/                        # AuthController、WaitInfoController、MemoInfoController
│  ├─ DataModel/                          # User、WaitInfo、MemoInfo 实体
│  ├─ Configurations/                     # 实体到表/字段的 Fluent 映射
│  ├─ DTO/                                # 请求、响应、统计等 DTO
│  ├─ Migrations/                         # EF Core 迁移文件
│  ├─ MyDbContext.cs                      # DbContext
│  ├─ MyDesignTimeDbContextFactory.cs     # 设计时（迁移命令）连接串
│  ├─ Program.cs                          # 服务启动、Swagger、EF Core 注册
│  └─ appsettings.json                    # 数据库连接串
├─ DailyApp.sln                           # 解决方案
├─ docs/screenshots/                      # README 演示截图
└─ README.md
```

> 注意：当前 `DailyApp.sln` 中的 WebApi 项目引用路径是 `..\DailyApp.WebApi\DailyApp.WebApi\DailyApp.WebApi.csproj`，即位于项目根目录之外的一个副本。如果只拷贝本目录后打开解决方案，需要把该引用改到本目录下的 `DailyApp.WebApi\DailyApp.WebApi.csproj`；也可以不通过解决方案，按下面的命令分别运行客户端和服务端。

## 运行说明

### 环境要求

- Windows 10 / 11
- .NET 6 SDK（WPF 项目目标框架为 `net6.0-windows`，WebApi 为 `net6.0`）
- SQL Server（本机默认实例，使用 Windows 身份验证）
- 可选：Visual Studio 2022，安装“.NET 桌面开发”工作负载
- 可选：EF Core 工具（`dotnet-ef` 6.0.x）或 Visual Studio 包管理器控制台

### 1. 准备数据库

默认连接串位于 `DailyApp.WebApi/appsettings.json`：

```json
"ConnectionStrings": {
  "Default": "Server=.;Database=WpfDailyApp;Trusted_Connection=True;"
}
```

确保 SQL Server 已启动，然后应用迁移：

```powershell
cd DailyApp.WebApi
dotnet restore
dotnet ef database update
```

如果 `dotnet ef` 命令不可用，可先安装工具：

```powershell
dotnet tool install --global dotnet-ef --version 6.0.35
```

也可以在 Visual Studio 的“程序包管理器控制台”中选择 `DailyApp.WebApi` 后执行：

```powershell
Update-Database
```

> 注意：`MyDesignTimeDbContextFactory.cs` 中为迁移命令硬编码了另一个同内容的连接串。如果修改了数据库实例名、库名或改用 SQL Server 身份验证，请同时修改 `appsettings.json` 和 `MyDesignTimeDbContextFactory.cs` 两处，否则数据库迁移会连接到错误的实例。

服务端启动时只调用 `CanConnectAsync()` 验证连接，并不会自动执行迁移，所以第一次运行前必须先执行上面的 `database update`（或手工创建 `WpfDailyApp` 数据库后更新）。

### 2. 启动后端

```powershell
cd DailyApp.WebApi
dotnet run
```

- 默认监听地址（见 `Properties/launchSettings.json`）：`https://localhost:7281` 和 `http://localhost:5217`
- Swagger 页面：<https://localhost:7281/swagger>
- 健康检查：<https://localhost:7281/api/Auth/health>

首次执行 HTTPS 接口时，如浏览器/客户端提示证书不受信任，可执行：

```powershell
dotnet dev-certs https --trust
```

### 3. 启动客户端

```powershell
cd DailyApp
dotnet run
```

客户端 API 地址在 `DailyApp/appsettings.json` 中配置：

```json
{
  "ApiSettings": {
    "BaseUrl": "https://localhost:7281/api/"
  }
}
```

该文件会复制到生成目录，由 `AppConfig` 在启动时读取。请保证后端已先启动，且端口与 `BaseUrl` 一致。

### 使用 Visual Studio 运行

1. 打开 `DailyApp.sln`；
2. 确认 `DailyApp.WebApi` 连接串可用，并已在包管理器控制台执行 `Update-Database`；
3. 将 `DailyApp` 与 `DailyApp.WebApi` 设置为多启动项目（或先单独启动 WebApi）；
4. 启动调试后，在登录窗口注册一个新账号或使用已有账号登录。

### 演示账号

截图所用的本机演示账号为：

- 账号：`demo@dailyapp.local`
- 密码：`Demo@123456`

该账号由注册接口创建，未写入项目初始化脚本；新数据库环境中需要自行注册。

## 接口概览

所有接口统一返回以下结构（属性名为小写形式）：

```json
{
  "code": 200,
  "message": "操作成功",
  "data": {}
}
```

其中 `code = 200` 表示业务成功；`code = 400` 等表示业务失败。详细请求/响应模型可在 Swagger 中查看。

### Auth 认证

| 方法 | 路由 | 说明 |
| --- | --- | --- |
| POST | `api/Auth/register` | 注册账号。请求体：`UserName`、`UserEmail`、`UserPassword` |
| POST | `api/Auth/login` | 登录。请求体：`UserEmail`、`UserPassword`；返回 `UserId`、`UserName`、`UserEmail` |
| GET | `api/Auth/health` | 健康检查，返回 `"ok"` |

### WaitInfo 待办事项

| 方法 | 路由 | 说明 |
| --- | --- | --- |
| GET | `api/WaitInfo/statwait?userEmail={email}` | 当前用户待办汇总与已完成数量、完成比例 |
| GET | `api/WaitInfo/querywaitlist?keyword={kw}&status={0\|1}&userEmail={email}` | 按标题关键字、状态查询待办列表；`status` 可省略 |
| GET | `api/WaitInfo/incompletedwait?userEmail={email}` | 当前用户所有未完成待办 |
| POST | `api/WaitInfo/addwaititem` | 添加待办。请求体：`Title`、`Content`、`Status`、`UserEmail` |
| PUT | `api/WaitInfo/updatewaitstatus` | 更新状态。请求体：`WaitId`、`Status` |
| PUT | `api/WaitInfo/updatewaititem` | 更新标题、内容、状态。请求体：`WaitId`、`Title`、`Content`、`Status` |
| DELETE | `api/WaitInfo/deletewait?waitId={id}&userEmail={email}` | 删除待办，并校验邮箱是否与记录一致 |

`Status` 约定：`0` = 待办中，`1` = 已完成。

### MemoInfo 备忘录

| 方法 | 路由 | 说明 |
| --- | --- | --- |
| GET | `api/MemoInfo/statmemo?userEmail={email}` | 当前用户备忘录数量 |
| GET | `api/MemoInfo/querymemolist?keyword={kw}&userEmail={email}` | 按标题关键字查询备忘录 |
| POST | `api/MemoInfo/addmemoitem` | 添加备忘录。请求体：`Title`、`Content`、`UserEmail` |
| PUT | `api/MemoInfo/updatememoitem` | 更新备忘录。请求体：`MemoId`、`Title`、`Content`、`UserEmail` |
| DELETE | `api/MemoInfo/deletememo?memoId={id}&userEmail={email}` | 删除备忘录，并校验邮箱是否与记录一致 |

> 接口目前没有携带登录令牌，查询、添加、更新等操作直接信任请求中传入的 `userEmail`。这一点仅适合本地学习使用，正式环境需要引入认证与授权。

## 数据库设计

数据库名为 `WpfDailyApp`，由 EF Core 迁移创建/维护。主要表结构：

| 表名 | 关键字段 | 说明 |
| --- | --- | --- |
| `T_Users` | `UserId`（主键）、`UserName`（必填，最大 20）、`UserPassword`、`UserEmail`、`RegisterTime`、`IsDeleted` | 用户表；配置了 `IsDeleted == false` 的全局查询过滤器，登录时也会排除已删除账号 |
| `T_WaitInfos` | `WaitId`（主键）、`Title`、`Content`（最大 400）、`Status`、`UserEmail`、`CreateTime` | 待办事项表；`Status` 为 0/1 |
| `T_MenmoInfos` | `MemoId`（主键）、`Title`（必填，最大 20）、`Content`（必填）、`UserEmail`、`CreateTime` | 备忘录表；表名保留了代码中的拼写 |

实体映射定义在 `DailyApp.WebApi/Configurations/` 下，迁移文件在 `DailyApp.WebApi/Migrations/` 下。当前迁移链包含：

- `InitialCreate`
- `ChangeUser`
- `AddWaitInfo`
- `AddMemoIn`
- `AddUserEmailSet`

## 实现要点

- **Prism 启动流程**：`App` 继承 `PrismApplication`，在 `CreateShell()` 中解析 `MainWin`；`RegisterTypes()` 注册登录对话框、页面导航、自定义对话框服务及 `HttpRestClient`。
- **登录到主界面的数据传递**：`LoginUCViewModel` 登录成功后通过 `DialogParameters` 传出 `LoginName`、`UserEmail`，`App.OnInitialized()` 把它赋给 `MainWinViewModel`，并默认导航到首页。
- **区域导航**：主界面左侧菜单通过 `IRegionManager.Regions["MainViewRegion"]` 导航；`MainWinViewModel` 维护 `IRegionNavigationJournal` 实现后退/前进，并使用事件在导航后同步菜单选中项。
- **消息与刷新**：使用 `IEventAggregator` 的 `MessageEvent` ~ `MessageEvent5` 分别传递提示信息、表单校验信息、菜单选中消息和列表刷新消息。
- **弹框服务**：`DialogHostService` 实现 `IDialogHostAware` 约定，配合 MaterialDesign 的 `DialogHost` 承载添加/编辑用户控件；登录窗口则使用 Prism 的 `IDialogService`。
- **HTTP 封装**：`HttpRestClient` 基于 RestSharp 封装 `Execute<T>`，使用 `ApiRequest` 描述方法、路由和参数；基地址由 `AppConfig` 从 `appsettings.json` 读取。
- **主题切换**：`PersonalUCViewModel` 调用 `PaletteHelper` 修改 MaterialDesign 主题的基础明暗和主色，色板数据来自 `SwatchHelper.Swatches`。

## 本地验证记录

- 使用当前环境的 .NET SDK 编译 `DailyApp`（`net6.0-windows`）与 `DailyApp.WebApi`（`net6.0`）通过。
- 在本地 SQL Server 数据库 `WpfDailyApp` 上启动 WebApi 与 WPF 客户端，检查了登录、首页看板、待办列表、备忘录列表、设置及个性化页面的实际效果，并查看了添加待办/备忘录抽屉的界面；本文中的 8 张截图均截取自实际运行窗口。
