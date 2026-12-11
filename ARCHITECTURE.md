# Binodata.Claw.IoT（Cocomen 雲端娃娃機）整體架構說明

> 適用對象：接手或維護本方案的工程師
> 分析日期：2026-12-10
> 子專案細節：[Cocoma.ClawApp.Admin.Web 架構說明](Cocoma.ClawApp.Admin.Web/ARCHITECTURE.md)
> 部署步驟請見 [README.md](README.md)（注意：README 為 Big5 編碼）

## 目錄

1. [方案概覽](#1-方案概覽)
2. [程式進入點](#2-程式進入點)
3. [API 路由組織](#3-api-路由組織)
4. [資料庫連線](#4-資料庫連線)
5. [驗證機制](#5-驗證機制)
6. [資料流向](#6-資料流向)
7. [已知問題與建議](#7-已知問題與建議)

---

## 1. 方案概覽

| 項目 | 內容 |
|---|---|
| 框架 | .NET Framework 4.5.2，ASP.NET MVC 5 / Web API 2 |
| 主機 | IIS（本地為 IIS Express，雲端為 AWS Elastic Beanstalk，Tokyo 區） |
| 資料存取 | Entity Framework 6 Database-First（`.edmx`），SQL Server |
| Schema 管理 | SQL Server Database Project（`.sqlproj`），以「發行」部署 |
| 驗證 | 自建 Identity Server（`Binodata.Web.Auth`），提供登入、JWT、OTP |
| DI | 僅 `Cocoma.ClawApp.Admin.Web` 使用 Autofac，其餘專案直接 `new` |
| 外部依賴 | `Binodata.IoT.Library`（**另一個 Bitbucket repo**，缺少時無法編譯） |

### 專案分層

方案檔資料夾（Solution Folder）的分類：

| 分類 | 專案 |
|---|---|
| **Web**（對外網站） | Cocoma.ClawApp.WebApi、Cocoma.ClawApp.Admin.Web、Binodata.ClawDevice.Management.Web、Cocoma.ClawApp.ShoppingMall.Web、Binodata.Common.WebApi |
| **Authentication** | Binodata.Web.Auth、Binodata.Web.AuthTest |
| **Core**（業務邏輯 / 共用） | Cocoma.ClawApp.Business、Cocoma.ClawApp.Services、Binodata.ClawDevice.Management.Business、Binodata.Web.Common、Binodata.Libary、Binodata.ActiveRecord |
| **DataAccess** | COCOMA_MEMBER_DB（sqlproj）、Binodata.IoT.Cocoma.Database（sqlproj）、Cocoma.Member.Entities、Binodata.IoT.Cocoma.Entities |
| **Helper**（主控台工具） | QRCodeGenerator、Secret、RandomHelper、ReservationTester、Cocoma.ClawApp.CheatMaster |
| **Test** | ClawAppBusiness.Integration.Test、DeviceManagementBusiness.Integration.Test、WebCommonServices.Integration.Test |

有資料夾但**不在 sln 中**：`Cocoma.ClawApp.ShoppingMall.Web1`（.NET Core 2.0 重寫版，未完成）、`Spec.Test`、`UnitTestProject1`。

---

## 2. 程式進入點

所有網站由 IIS 載入，進入點為 `Global.asax.cs` 的 `Application_Start`；部分網站另有 OWIN `Startup.cs`。

| 專案 | 角色 | 進入點 | 說明 |
|---|---|---|---|
| **Binodata.Web.Auth** | 驗證伺服器 | `Startup.cs` + `Global.asax.cs` | **必須最先啟動**。首次執行會以 Code First 建立資料庫、建立 `Roles` 設定中的角色與一個 sa 帳號 |
| **Cocoma.ClawApp.WebApi** | 手機 App 後端 API | `Global.asax.cs` | 只呼叫 `GlobalConfiguration.Configure(WebApiConfig.Register)`，無 MVC |
| **Cocoma.ClawApp.Admin.Web** | App 後台 | `Global.asax.cs` + `Startup.cs`（Autofac） | 見[子文件](Cocoma.ClawApp.Admin.Web/ARCHITECTURE.md) |
| **Binodata.ClawDevice.Management.Web** | 機台後台 | `Global.asax.cs` + `Startup.cs` | MVC Areas + Web API；`Application_Error` 以 NLog 記錄 |
| **Cocoma.ClawApp.ShoppingMall.Web** | 獎品商城 | `Global.asax.cs` | MVC |
| **Binodata.Common.WebApi** | 縣市/鄉鎮查詢 | `Global.asax.cs` | 只有 City、Town 兩個 controller |
| Helper 類工具 | 一次性工具 | `Program.cs` | CheatMaster 的 `Main` 為空 |

### 本地啟動順序

1. 發行兩個 `.sqlproj` 到 `COCOMA_MEMBER_DB`、`BINODATA_IOT_COCOMA`
2. 依要開的後台切換 `Binodata.Web.Auth` 的 Web.config（App 或 Device），啟動 Auth
3. 啟動目標網站（Admin.Web / Device.Management.Web / WebApi）

---

## 3. API 路由組織

### Cocoma.ClawApp.WebApi（約 40 個 controller）

**一個 controller 對應一個功能**，例如 `StartGameController`、`GetBallController`、`MemberProfileController`。

`App_Start/WebApiConfig.cs` 註冊：

| 路由名稱 | 樣板 | 範例 |
|---|---|---|
| （attribute） | `MapHttpAttributeRoutes()` | `[Route(...)]` |
| ControllerOnly | `api/{controller}` | `POST /api/StartGame` |
| ControllerAndId | `api/{controller}/{id}`（id 限數字） | `GET /api/News/3` |
| ControllerAndAction | `api/{controller}/{action}` | `GET /api/StartGame/Test` |

XML formatter 已移除，固定回傳 JSON；回應格式統一用 `Api.OK(...)` / `Api.Error(...)` 包裝。

每個 action 自行掛 Web API filter（`System.Web.Http.Filters`）：

| Filter | 作用 |
|---|---|
| `[Token]` | 讀 header `phone`、`token`，呼叫 Auth Server `/JWT/VerifyToken` 驗證 |
| `[CheckMember]` | 檢查會員狀態 |
| `[CheckCount]` | 檢查次數限制 |
| `[ApiException]` | 統一例外處理 |

### Binodata.ClawDevice.Management.Web

- **MVC 頁面**以 Areas 分模組：`ClientsManagement`、`DevicesManagement`、`LocationManagement`、`ManagersManagement`、`RentManagement`
- **API** 放在 `Controllers/Api/`（Device、Location、CocoMachine*），多數使用 attribute route，例如 `[Route("api/device/list/")]`
- 預設路由：`api/{controller}/{id}`
- 授權：`[CommAuthorize(Roles = "主機管理者")]`

### Cocoma.ClawApp.Admin.Web

`Api/{controller}/{action}/{id}` 加 MVC `{controller}/{action}/{id}`。詳見[子文件](Cocoma.ClawApp.Admin.Web/ARCHITECTURE.md#3-路由組織)。

### Binodata.Web.Auth

MVC 路由，提供給其他網站以 HTTP 呼叫：

| 路徑 | 用途 | 呼叫端 |
|---|---|---|
| `/Account/Login` | 帳密登入 | 後台（`AuthenticationService`） |
| `/ManageAccount/ResetPassword` | 重設密碼 | 後台 |
| `/Register/*` | 註冊 / 刪除帳號 | 後台 |
| `/JWT/RegisterOTP`、`/JWT/OTPLogin`、`/JWT/VerifyToken` | App 的 OTP 登入與 Token 驗證 | App API（`JwtWebService`） |
| `/OTP/SendToEmail` | 寄送 OTP | `OTPService` |

呼叫端統一由 `Binodata.Web.Common` 以 AppSetting `AuthServerDomainName` 組出網址。

---

## 4. 資料庫連線

### 資料庫一覽

| 資料庫 | Schema 來源 | EF Context / 連線名稱 | 使用者 |
|---|---|---|---|
| `COCOMA_MEMBER_DB` | `COCOMA_MEMBER_DB.sqlproj` | `COCOMA_MEMBER_DBEntities`（Cocoma.Member.Entities） | App API、App 後台、商城 |
| `BINODATA_IOT_COCOMA` | `Binodata.IoT.Cocoma.Database.sqlproj` | `BINODATA_IOT_COCOMAEntities`（Binodata.IoT.Cocoma.Entities） | 機台後台、App API、App 後台 |
| `ClawAppAuthentication` | Code First | `AuthConnection` | Auth（App 版） |
| `CocomaIoT_Admin_Authentication` | Code First | `AuthConnection` | Auth（Device 版） |

`Binodata.Web.Auth` 是**同一份程式部署兩次**：雲端靠 build configuration（`MemberRelease` / `DeviceManagement`）區分，本地靠手動切換 Web.config 中的註解。

### 各網站使用的連線

| 網站 | 連線字串 |
|---|---|
| Cocoma.ClawApp.WebApi | `COCOMA_MEMBER_DBEntities`、`BINODATA_IOT_COCOMAEntities` |
| Cocoma.ClawApp.Admin.Web | `COCOMA_MEMBER_DBEntities`、`BINODATA_IOT_COCOMAEntities` |
| Binodata.ClawDevice.Management.Web | `BINODATA_IOT_COCOMAEntities` |
| Cocoma.ClawApp.ShoppingMall.Web | `COCOMA_MEMBER_DBEntities` |
| Binodata.Web.Auth | `AuthConnection` |

### 三種資料存取寫法並存

| 寫法 | 位置 | 生命週期 |
|---|---|---|
| Servant 內 `new XxxEntities()` | `Cocoma.ClawApp.Business`、`Binodata.ClawDevice.Management.Business`（最常見） | 每次呼叫自建 |
| `UnitOfWorkFactory.GetUnitOfWork<TContext>()` → `EFUnitOfWork` | 兩個 Business 專案的 `DBBusiness/` | 每次呼叫自建，依賴 Binodata.IoT.Library |
| Autofac 注入 `IXxxService : BaseService<T>` | `Cocoma.ClawApp.Services`，僅 Admin.Web 使用 | Per request |

### 其他外部資源

| 資源 | 用途 | 設定鍵 / 位置 |
|---|---|---|
| Comm Server（不在本 repo） | 實際控制娃娃機 | AppSetting `CocomenCommServerHost`、`CommServerAuthValue` |
| Auth Server | 登入、JWT、OTP | AppSetting `AuthServerDomainName` |
| Redis（StackExchange） | 球號 / 快取 | `AwsRedis`、`ProxyRedis` |
| FTP | 圖片儲存 | `FTPpath` 等 |
| 智付通 SpGateway | 金流回呼 | Admin.Web `api/SpGateway/OrderResult` |
| Google Maps | 地址轉座標 | API key 設定於 Web.config |

---

## 5. 驗證機制

| 使用者 | 網站 | 方式 |
|---|---|---|
| 手機 App 玩家 | Cocoma.ClawApp.WebApi | OTP 登入取得 JWT；之後每個請求帶 `phone` + `token` header，由 `[Token]` 打 Auth Server 驗證 |
| App 後台管理者 | Admin.Web | 帳密交給 Auth Server 驗證，成功後寫入加密 cookie（`AccountService`） |
| 機台後台管理者 | Device.Management.Web | 同上，API 由 `[CommAuthorize]` 檢查角色 |

角色清單由 Auth 的 AppSetting `Roles` 定義：
- App 版：sa、管理者、經銷商、特約商、特約商手機帳號、TypeA～TypeD
- Device 版：sa、管理者、主機管理者、下層單位

---

## 6. 資料流向

### 整體

```
 ┌──────────┐  phone+token   ┌──────────────────────┐  HTTP   ┌──────────────────┐
 │ 手機 App  │ ─────────────▶ │ Cocoma.ClawApp.WebApi │ ──────▶ │ Comm Server(外部) │──▶ 實體娃娃機
 └──────────┘                └─────────┬────────────┘         └──────────────────┘
                                       │ VerifyToken (HTTP)
 ┌──────────┐  cookie        ┌─────────▼──────────┐
 │ 後台管理者 │──▶ Admin.Web ─▶│  Binodata.Web.Auth │──▶ Auth DB (Identity)
 │          │──▶ Device.Web ─▶│  登入 / JWT / OTP   │
 └──────────┘                └────────────────────┘
 ┌──────────┐
 │ 商城使用者 │──▶ ShoppingMall.Web
 └──────────┘
        │ 所有網站
        ▼
 ┌─────────────────────────────┐   ┌─────────────────────────────────────┐
 │ Cocoma.ClawApp.Business     │   │ Binodata.ClawDevice.Management.      │
 │ (XxxServant, App 核心邏輯)    │   │ Business (機台 / 地點 / 租賃邏輯)      │
 └──────┬──────────────────────┘   └──────────────┬──────────────────────┘
        │ EF6                                      │ EF6
        ▼                                          ▼
  COCOMA_MEMBER_DB  ◀──(App API 兩邊都讀寫)──▶  BINODATA_IOT_COCOMA

  另外：Redis（球號/快取）、FTP（圖片）、智付通（金流回呼）、Google Maps
```

### 範例：玩家掃 QR Code 開始遊戲

對應 `Cocoma.ClawApp.WebApi/Controllers/StartGameController.cs`：

1. App 送出 `POST /api/StartGame`，header 帶 `phone`、`token`，body 帶 `QRCode`
2. `[Token]` → Auth Server `/JWT/VerifyToken`；`[CheckMember]`、`[CheckCount]` 檢查會員與次數
3. `CommTaskServant.GameStartValidate(phone)` 驗證是否可以開局
4. 以 `SymmetricEncryption` 解密 QR Code，取得機台 `Guid`
5. 在 `TransactionScope` 內 `CommTaskServant.Create(...)` 寫入遊戲任務
6. `CommServerServant.StartGame(guid, taskId)` → `GET {CocomenCommServerHost}/commserver/play/{guid}/{taskId}`
7. Comm Server 回傳 `ResultCode`；非 0 時拋出 `CommException`，交易不提交

### 範例：後台管理者登入

1. 瀏覽器 `POST /Account/Login` 到 Admin.Web 或 Device.Web
2. 網站以 HTTP 呼叫 Auth Server `/Account/Login` 驗證帳密與角色
3. 成功後網站把使用者資訊加密寫入 cookie，依角色導向首頁
4. 之後的請求由網站自己解密 cookie 判斷身分，不再回 Auth Server

---

## 7. 已知問題與建議

### 🔴 高

**Admin.Web 的 `/Api/*` 沒有驗證保護**
- 現象：ApiController 上掛的是 MVC 的 filter，Web API 不會執行
- 影響：未登入即可讀取後台資料
- 建議：改用 `System.Web.Http` 版本的 filter，並在 `WebApiConfig` 全域註冊。詳見[子文件](Cocoma.ClawApp.Admin.Web/ARCHITECTURE.md)

**Auth Server 以寫死的弱密碼建立 sa 帳號**
- 現象：`Binodata.Web.Auth/Startup.cs` 首次啟動時用固定密碼建立 sa
- 影響：若正式環境從未修改，等於存在一組公開的最高權限帳號
- 建議：立即確認各環境的 sa 密碼已更改；改為從安全設定讀取初始密碼，或首次登入強制變更

### 🟡 中

**`[Token]` 在 DEBUG build 不驗證**
- 現象：`TokenAttribute` 的驗證包在 `#if !DEBUG` 內
- 影響：誤部署 Debug 版時，任意 phone / token 都能呼叫 App API
- 建議：改由設定值控制，或部署流程強制 Release 組態

**正式程式碼中留有測試端點**
- 現象：`StartGameController.Test()` 寫死手機號碼與機台 Guid
- 影響：被呼叫一次就會建立一筆遊戲任務
- 建議：移除，或以 `#if DEBUG` 包住

**Web.config 存放明文帳密與金鑰，環境靠註解切換**
- 影響：機密進入版控；容易把測試設定部署到正式環境
- 建議：改用 Web.config Transform（`Web.Release.config`）搭配環境變數或 AWS Secrets Manager，並輪換已外洩的密碼與金鑰

### ⚪ 低

- `Cocoma.ClawApp.WebApi` 以專案參考引用 `Cocoma.ClawApp.ShoppingMall.Web`（網站參考網站），應把共用程式抽到類別庫
- 三種資料存取寫法並存，新功能建議統一走 DI 注入的 Service
- `ShoppingMall.Web1`、`Spec.Test`、`UnitTestProject1` 不在 sln 中，確認是否可刪除
- `Binodata.IoT.Library` 位於另一個 repo，建議改為 NuGet 套件或 git submodule，並在 README 註明取得方式
- README 為 Big5 編碼，部分編輯器會顯示亂碼，建議轉為 UTF-8
