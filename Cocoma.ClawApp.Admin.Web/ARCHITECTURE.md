# Cocoma.ClawApp.Admin.Web 架構說明

> 適用對象：接手或維護本專案的工程師
> 分析日期：2026-12-10
> 整體方案架構：[Binodata.Claw.IoT 整體架構說明](../ARCHITECTURE.md)

## 目錄

1. [專案概覽](#1-專案概覽)
2. [程式進入點](#2-程式進入點)
3. [路由組織](#3-路由組織)
4. [資料庫連線](#4-資料庫連線)
5. [驗證與授權](#5-驗證與授權)
6. [資料流向](#6-資料流向)
7. [已知問題與建議](#7-已知問題與建議)

---

## 1. 專案概覽

本專案是夾娃娃機 App 的**後台管理網站**，用來管理吉祥物、獎品、店家、會員、訂單、活動等資料。

| 項目 | 內容 |
|---|---|
| 框架 | ASP.NET MVC 5 + Web API 2（同一個專案內） |
| 執行環境 | .NET Framework 4.5.2，部署於 IIS |
| ORM | Entity Framework 6（Database-First，`.edmx`） |
| DI 容器 | Autofac |
| 日誌 | NLog（Error 以上寫入資料庫 `dbo.Log`） |
| 前端 | Razor View + jQuery + Bootstrap（INSPINIA 樣板） |
| 所屬方案 | `Binodata.Claw.IoT.sln` |

### 目錄結構

```
Cocoma.ClawApp.Admin.Web/
├── Global.asax.cs          # IIS 啟動進入點
├── Startup.cs              # OWIN 啟動進入點
├── App_Start/              # 路由、DI、Filter、Bundle、驗證設定
├── Attribute/              # 自訂 Filter（登入、授權、例外處理）
├── Controllers/            # MVC Controller（約 58 個，回傳頁面）
│   └── Api/                # Web API Controller（14 個，回傳 JSON）
├── Services/               # 本專案內的小工具服務（UserInfo、Storage）
├── Models/ ViewModels/     # 頁面用的 Model
├── Views/                  # Razor 頁面，每個 Controller 一個資料夾
└── Web.config              # 連線字串、AppSettings、NLog 設定
```

### 相依的方案內專案

| 專案 | 角色 |
|---|---|
| `Cocoma.ClawApp.Business` | 主要商業邏輯（`XxxServant` 類別），MVC Controller 大量使用 |
| `Cocoma.ClawApp.Services` | 新版服務層（`IXxxService` / `XxxService`），由 Autofac 注入，供 Web API 使用 |
| `Cocoma.Member.Entities` | EF 模型：`COCOMA_MEMBER_DBEntities` |
| `Binodata.IoT.Cocoma.Entities` | EF 模型：`BINODATA_IOT_COCOMAEntities` |
| `Binodata.Web.Common` | 共用元件：加密 Cookie、`AccountService`、`AuthenticationService`、設定讀取 |

---

## 2. 程式進入點

ASP.NET（.NET Framework）沒有 `Main()`，由 IIS 載入後依序觸發以下兩個進入點：

### ① `Global.asax.cs` → `Application_Start()`

位置：[Global.asax.cs](Global.asax.cs)

```csharp
AreaRegistration.RegisterAllAreas();
GlobalConfiguration.Configure(WebApiConfig.Register);   // Web API 路由
FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters); // MVC 全域 Filter
RouteConfig.RegisterRoutes(RouteTable.Routes);          // MVC 路由
BundleConfig.RegisterBundles(BundleTable.Bundles);      // JS/CSS 打包
GlobalConfiguration.Configure(LoggerConfig.Register);   // NLog
```

同一個檔案中的 `Application_Error()` 會攔截所有未處理的例外，一律導向 `~/Error/Error404`。

### ② `Startup.cs` → `Configuration()`（OWIN）

位置：[Startup.cs](Startup.cs)、[App_Start/AutofacConfig.cs](App_Start/AutofacConfig.cs)、[App_Start/Startup.Auth.cs](App_Start/Startup.Auth.cs)

```csharp
AutofacConfig.Bootstrapper(app, config); // 建立 DI 容器，設定 MVC 與 Web API 的 DependencyResolver
ConfigureAuth(app);                      // OWIN Cookie 驗證（實際上未被使用，見第 5 節）
```

---

## 3. 路由組織

專案內有兩套各自獨立的路由系統。

### 3.1 MVC 頁面路由

設定位置：[App_Start/RouteConfig.cs](App_Start/RouteConfig.cs)

```
{controller}/{action}/{id}      預設：Home/Index
```

- Controller 位置：`Controllers/*.cs`
- 每個 Controller 對應 `Views/<Controller 名稱>/` 資料夾
- 回傳 Razor 頁面（`.cshtml`）；部分 Action 也會回傳 `JsonResult`

### 3.2 Web API 路由

設定位置：[App_Start/WebApiConfig.cs](App_Start/WebApiConfig.cs)

```
Api/{controller}/{action}/{id}  例：GET /Api/Mascot/List?keyWord=xx
```

- Controller 位置：`Controllers/Api/*.cs`
- 這個路由樣板包含 `{action}`，所以是以**方法名稱**作為路徑，不是 RESTful 風格
- 輸出一律為 JSON（XML Formatter 已移除），屬性名稱轉成 camelCase，時間用 UTC
- 也啟用了 Attribute Routing，目前只有一處使用：

| 路徑 | 用途 |
|---|---|
| `POST api/SpGateway/OrderResult` | 智付通（SpGateway）付款結果回呼，用來更新訂單狀態 |

### 3.3 MVC 與 API 的分工方式

以「吉祥物」功能為例：

| 層 | 檔案 | 職責 |
|---|---|---|
| 頁面 | [Controllers/MascotController.cs](Controllers/MascotController.cs) | 只回傳 `Index` / `Detail` 的空頁面殼 |
| 資料 | [Controllers/Api/MascotController.cs](Controllers/Api/MascotController.cs) | 提供 `List`、`Detail`、`CreateSave`、`EditSave` 等 JSON 端點 |
| 邏輯 | `Cocoma.ClawApp.Services/AdminWeb/MascotService.cs` | 查詢與寫入資料庫 |

頁面載入後由前端 JS 以 AJAX 呼叫 `/Api/Mascot/*` 取得或儲存資料。

較舊的功能（佔大多數）則不走 API，直接由 MVC Controller 呼叫 `Business` 層的 Servant，並以 Model 渲染頁面。

---

## 4. 資料庫連線

### 4.1 資料庫與 DbContext

使用 EF6 Database-First，連線到 SQL Server。連線字串設定在 [Web.config](Web.config) 的 `<connectionStrings>`。

| DbContext | 資料庫 | 主要內容 |
|---|---|---|
| `COCOMA_MEMBER_DBEntities` | `COCOMA_MEMBER_DB` | 會員、吉祥物、獎品、訂單、Log |
| `BINODATA_IOT_COCOMAEntities` | `BINODATA_IOT_COCOMA` | 店家、IoT 機台 |

`Web.config` 裡有「本機」、「測試環境」、「正式環境（AWS RDS）」三組連線字串，以**註解方式手動切換**。目前啟用的是「測試環境」。

### 4.2 兩種取得 DbContext 的方式

專案正處於新舊兩種寫法並存的狀態：

**新寫法：Autofac DI**（用於 `Controllers/Api`）

```csharp
// App_Start/AutofacConfig.cs
builder.RegisterType<COCOMA_MEMBER_DBEntities>().AsSelf().InstancePerRequest();
builder.RegisterType<BINODATA_IOT_COCOMAEntities>().AsSelf().InstancePerRequest();
builder.RegisterAssemblyTypes(Assembly.Load("Cocoma.ClawApp.Services")).AsImplementedInterfaces();
```

- DbContext 的生命週期是每個 HTTP 請求一個實體
- Service 從建構子取得 DbContext，並繼承 `BaseService<T>`
- ApiController 從建構子取得 `IXxxService`

**舊寫法：Servant 自行建立**（用於大多數 MVC Controller，約 350 處呼叫）

```csharp
using (var servant = new ClientServant())   // Servant 內部自行 new COCOMA_MEMBER_DBEntities()
{
    var result = servant.GetAllCategoryType();
}
```

- 不經過 DI，每個 Servant 各自管理 DbContext 的生命週期
- 也有靜態 Servant（例如 `ClientStaticServant`、`ManagerServant`）

> 新功能建議採用 DI 寫法（`Cocoma.ClawApp.Services`）。

### 4.3 其他外部資源

| 資源 | 設定鍵（AppSettings） | 用途 |
|---|---|---|
| Redis | `AwsRedis`、`ProxyRedis` | 快取／狀態（例：`BallServant`） |
| FTP | `FTPpath`、`FTPaccount`、`FTPpassword` | 上傳圖片（`StorageService`） |
| Auth Server | `AuthServerDomainName` | 後台帳號登入驗證 |
| 智付通 | `MerchantId`、`Key`、`Vi`、`SpGateway*URL` | 線上付款 |
| Google Maps | `GoogleMapApiKey` | 地址轉經緯度 |
| NLog | `<nlog>` 區段 | Error 以上的 log 寫入 `COCOMA_MEMBER_DB.dbo.Log` |

---

## 5. 驗證與授權

### 5.1 登入流程

位置：[Controllers/AccountController.cs](Controllers/AccountController.cs) 的 `Login(LoginViewModel)`

1. 呼叫 `AuthenticationService.Login(account, password)` 驗證帳號密碼
2. 驗證 Google reCAPTCHA v2
3. 把 `UserInfo`（Account、NickName、Roles、UserId、Layer、ClientId）序列化為 JSON，經 `AccountService.Update()` **加密後寫入 Cookie**
4. 由 `PageDirectService.GetDirectPageByRole()` 依角色決定登入後的首頁

`Startup.Auth.cs` 雖然設定了 OWIN Identity 的 Cookie 驗證，但專案實際**沒有使用**，登入狀態完全靠上述的加密 Cookie。

### 5.2 請求時的權限檢查

Controller 上會掛三個自訂 Attribute：

| Attribute | 位置 | 作用 |
|---|---|---|
| `[Account]` | [Attribute/AccountAttribute.cs](Attribute/AccountAttribute.cs) | 解密 Cookie，建立 `GenericPrincipal`（帳號＋角色） |
| `[CocomaAuthorize(Roles = "...")]` | [Attribute/CocomaAuthorize.cs](Attribute/CocomaAuthorize.cs) | 檢查角色；未通過時導向 `/Account/Login` |
| `[ExceptionHandle]` | [Attribute/ExceptionHandleAttribute.cs](Attribute/ExceptionHandleAttribute.cs) | 攔截例外，把加密過的錯誤訊息顯示在 Error 頁面 |

> ⚠️ 這三個 Attribute 都繼承自 `System.Web.Mvc`，**只對 MVC Controller 有效**，對 Web API 無效。詳見第 7 節。

---

## 6. 資料流向

```
 瀏覽器（後台管理員）
   │
   │  ① GET /Mascot/Index                     ② AJAX GET/POST /Api/Mascot/List
   ▼                                           ▼
┌───────────────────────── IIS / ASP.NET pipeline ─────────────────────────┐
│ OWIN: Autofac middleware → Cookie Auth                                    │
│                                                                           │
│  MVC Route {controller}/{action}        Web API Route Api/{controller}/.. │
│        │                                       │                          │
│  [Account] 解密 cookie → Principal              │ (MVC filters 不會執行)    │
│  [CocomaAuthorize] 檢查角色                      │                          │
│        ▼                                       ▼                          │
│  MVC Controller ──────┐               ApiController (DI 注入 IXxxService)  │
│   │ 回傳 .cshtml       │                       │                          │
│   │                   ▼                       ▼                          │
│   │     Cocoma.ClawApp.Business        Cocoma.ClawApp.Services            │
│   │     (XxxServant, 自己 new DbContext) (XxxService : BaseService)        │
│   │                   │                       │ (per-request DbContext)   │
└───┼───────────────────┼───────────────────────┼──────────────────────────┘
    │                   ▼                       ▼
    │        ┌──────────────────────── EF6 ────────────────────────┐
    │        │ COCOMA_MEMBER_DB          BINODATA_IOT_COCOMA        │  SQL Server
    │        └──────────────────────────────────────────────────────┘
    │                   │
    │                   ├──► Redis（快取/狀態）
    │                   └──► FTP（圖片）
    ▼
  HTML 頁面 ◄──── JSON（camelCase）回到頁面 JS 渲染

 外部回呼： 智付通 SpGateway ──POST──► /api/SpGateway/OrderResult ──► OrderServant 更新訂單
```

### 典型請求的步驟

**頁面請求**（例：`GET /Mascot/Index`）

1. MVC 路由比對到 `MascotController.Index`
2. `[Account]` 解密 Cookie，建立使用者身分
3. `[CocomaAuthorize]` 檢查角色是否為「管理者」或「TypeD」，不符合就導向登入頁
4. 回傳 Razor 頁面

**資料請求**（例：`GET /Api/Mascot/List`）

1. Web API 路由比對到 `Api.MascotController.List`
2. Autofac 建立本次請求的 DbContext 與 `MascotService`，注入到 Controller
3. `MascotService.GetList()` 先查 `COCOMA_MEMBER_DB` 的 Mascot 資料，再查 `BINODATA_IOT_COCOMA` 的店家名稱，在記憶體中 Join 後分頁
4. 以 `PageResult<MascotListVm>` 序列化成 JSON 回傳

---

## 7. 已知問題與建議

### 🔴 7.1 Web API 端點沒有權限保護

**現象：** `Controllers/Api/` 下的 13 個 Controller 都掛了 `[Account]`、`[CocomaAuthorize]`、`[ExceptionHandle]`，但這三個都是 MVC 的 Filter（`System.Web.Mvc`）。Web API 只會執行 `System.Web.Http.Filters` 的 Filter，所以這些 Attribute 在 API 上完全不會被執行。

**影響：** 未登入的人也能直接呼叫 `GET /Api/Mascot/List`、`/Api/Client/*`、`/Api/StoreLocation/*` 等端點讀取資料。寫入類端點（`CreateSave`、`EditSave`）因為要讀取 Cookie 中的使用者，未登入時多半會在取得 `UserInfo` 時出錯，但也沒有經過正式的授權檢查。

**建議：** 另外實作 Web API 版本的 Filter（繼承 `System.Web.Http.AuthorizeAttribute` 或實作 `System.Web.Http.Filters.IAuthenticationFilter`），套用在所有 ApiController 上，或在 `WebApiConfig` 註冊為全域 Filter。

### 🔴 7.2 機密資訊以明文寫在設定檔與程式碼中

**現象：** `Web.config` 中有資料庫帳號密碼（包含 `sa`）、FTP 密碼、智付通金鑰、Google API Key，正式與測試環境的都有（包含被註解掉的部分）。`AccountController` 中也直接寫死了 reCAPTCHA secret。

**影響：** 任何能讀取原始碼或版控紀錄的人都能取得正式環境的存取權限。

**建議：**
1. 更換所有已外洩的帳密與金鑰
2. 改用 `Web.Release.config` 轉換、環境變數，或獨立且不進版控的設定檔（`<appSettings file="...">` / `configSource`）
3. 資料庫改用權限最小化的帳號，不要用 `sa`

### 🟡 7.3 連線字串格式錯誤，逾時設定沒有生效

**現象：** `COCOMA_MEMBER_DBEntities` 的連線字串中寫成 `App=EntityFrameworkConnection Timeout=90`，中間少了分號。

**影響：** `Connection Timeout=90` 被當成應用程式名稱的一部分，實際逾時仍是預設的 15 秒。

**建議：** 改為 `App=EntityFramework;Connection Timeout=90`。

### 🟡 7.4 環境切換靠手動註解

**現象：** 正式、測試、本機的設定都以註解方式並存在 `Web.config`。

**影響：** 部署時容易切錯環境，也會讓機密外洩（見 7.2）。

**建議：** 改用 `Web.Debug.config` / `Web.Release.config` 的 XDT 轉換來切換環境。

### ⚪ 7.5 其他小問題

| 位置 | 說明 |
|---|---|
| `Startup.cs` / `AutofacConfig.cs` | 建立了新的 `HttpConfiguration` 並呼叫 `app.UseWebApi(config)`，但路由是註冊在 `GlobalConfiguration` 上，這個 `config` 沒有任何路由，實際上沒有作用 |
| `Startup.Auth.cs` 的 `IsApiRequest()` | 判斷的路徑是 `/admin/`，與實際的 API 前綴 `/Api/` 不一致；不過 OWIN Cookie 驗證本身也沒在使用 |
| `Global.asax.cs` 的 `Application_Error()` | 所有例外（包含 500）都導向 404 頁面，而且 log 被註解掉，會增加排查問題的難度 |
| 新舊寫法並存 | MVC 用 Servant 直接 `new DbContext`，Web API 用 DI。建議新功能統一走 `Cocoma.ClawApp.Services` + DI |
