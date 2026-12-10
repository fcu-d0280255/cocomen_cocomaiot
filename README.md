# Binodata 雲端娃娃機專案 Read Me
>初次使用本系統者，請優先觀看**方案部署說明－本地端**！

## 目錄
* **需求與架構分析**
  * 專案需求說明
  * 開發詳細規格
* **開發說明**
  * 專案相關工具與Web API/Services使用方式
  * 開發規範
* **方案部署說明－本地端**
* **方案部署說明－雲端**
* **方案檔資料夾說明**
* **Web專案檔說明**
* **SQL資料庫說明**
* **版本控管系統**

---

## 需求與架構分析

#### 專案需求說明
* [請參考雲端(Google Drive)資料夾-娃娃機/02.需求與架構分析](https://drive.google.com/drive/folders/0B8TP-Fmc4JCMSVNQcVB2RmJNZ28)

#### 開發詳細規格
* [請參考雲端(Google Drive)資料夾-娃娃機/02.需求與架構分析](https://drive.google.com/drive/folders/0B8TP-Fmc4JCMSVNQcVB2RmJNZ28)



## 開發說明

#### 專案相關工具與Web API/Services使用方式
* [請參考雲端(Google Drive)資料夾-娃娃機/03.開發](https://drive.google.com/drive/folders/0B8TP-Fmc4JCMU2dBcnY4c2RBUVE)

#### 開發規範
* [請參考雲端(Google Drive)資料夾-娃娃機/03.開發/開發規範](https://drive.google.com/drive/folders/0B8TP-Fmc4JCMNVRqM25wLXdnSlE)



## 方案部署說明（本地端）
資料庫環境：SQL Server 2014  
開發環境：Visual Studio 2015、IIS Express  
操作步驟：  
#### 1. **方案建置** 
* 對Binodata.Claw.IoT方案按下右鍵，選擇建置方案

#### 2. **資料庫部署** (DataAccess)
* 至SQL Server建立資料庫，名稱為 `COCOMA_MEMBER_DB`
* 對`COCOMA_MEMBER_DB`按下右鍵，選擇發行
* 按下編輯，在歷程記錄中選擇要發佈的目標資料庫（如初次使用請點選 **瀏覽 **來增加目標資料庫）
* 按下發佈，就會將Schema發佈至所選的資料庫。
* 接著將以上四個步驟重複做一次，資料庫名稱為`BINODATA_IOT_COCOMA`，發行`binodata.IoT.Cocoma.Database`

#### 3. **Identity伺服器部署** (Authentication)
`請千萬記得在啟動其他專案前先啟動Identity Server`
>一個後台對應一個Identity伺服器，請根據要開啟的後台，指定相對的Identity伺服器設定。
>Binodata.Web.Auth於第一次啟動系統會使用Code First建置資料庫，並加入一個帳號為binodata的sa角色。(Startup.cs)

【ClawApp】
* 至SQL Server建立資料庫，名稱為ClawAppAuthentication
* 修改Binodata.Web.Auth中Web.config (以下程式碼原本就有，只需**解除註解or重新註解**)

資料庫連接字串，語法如下
```
<!--for Claw App Admin-->
<add name="AuthConnection" connectionString="Data Source=.;Initial Catalog=ClawAppAuthentication;Integrated Security=True" providerName="System.Data.SqlClient" />
```
`須注意把 <!--for Claw Device Admin-->之下的其他連接字串一率註解`

指定Identity伺服器允許的角色，語法如下
```
<add key="Roles" value="sa,管理者,經銷商,特約商,特約商手機帳號,TypeA,TypeB,TypeC,TypeD" />
<!--for cocomen App Admin-->
```
`須注意把 <!--for Claw Device Admin-->之上的字串註解`
* 對Binodata.Web.Auth按下右鍵，選擇設定為起始專案
* 按下鍵盤Ctrl + F5 (啟動但不偵錯模式)

【ClawDevice】
* 至SQL Server建立資料庫，名稱為CocomaIoT_Admin_Authentication
* 修改Binodata.Web.Auth中Web.config (以下程式碼原本就有，只需**解除註解or重新註解**)
```
<!--for Claw Device Admin-->
<add name="AuthConnection" connectionString="Data Source=.;Initial Catalog=CocomaIoT_Admin_Authentication;Integrated Security=True" providerName="System.Data.SqlClient" />
  
```
`須注意把 <!--for Claw App Admin-->之下的其他連接字串一率註解`
```
<add key="Roles" value="sa,管理者,主機管理者,下層單位" />
<!--for Claw Device Admin-->
```
`須注意把 <!--for cocomen App Admin-->之上的字串註解`
* 對Binodata.Web.Auth按下右鍵，選擇設定為起始專案
* 按下鍵盤Ctrl + F5 (啟動但不偵錯模式)

#### 4. **專案部署** (Web)
>請根據要開啟的後台，選擇相對應的專案部署設定  
>APP後台 → Cocoma.ClawApp.Admin.Web  
>Device後台 → Binodata.ClawDevice.Management.Web  
>Api → Cocoma.ClawApp.WebApi  

* 確認Web.config的資料庫連接字串是否為`本地端`
```
 <connectionStrings>
 <add ...... data source=.;....../>
 </connectionStrings>
```
* 對著專案按下右鍵，選擇設定為起始專案
* 按下鍵盤Ctrl + F5 (啟動但不偵錯模式)

#### 5. **完成本地端部署** 

## 方案部署說明（雲端）* 每個Web專案資料夾內，都有說明此Web如何部署，以及部署的環境
>請根據要開啟的後台，選擇相對應的專案部署設定  


#### 1. **前置作業** 

*安裝[AWS Toolkit for Visual Studio](https://aws.amazon.com/tw/visualstudio/)

*開啟AWS Explorer，建立個人存取的Profile  
依序輸入：Profile Name、Access Key ID、Secret Access Key、Account Number、  
Account Type 為 Standard AWS Account  
最後按下OK，即可完成前置作業。 
（若沒有Access Key 請與各專案雲端管理員索取）

#### 2. **專案部署** 

* 對著欲部署的專案按下右鍵，選擇Publish to AWS Elastic Beanstalk...
* Account profile to use 選擇設定好的user profile   
Region 選擇Asia Pacific(Tokyo)  
Redeploy to an existing environment 選擇雲端上相對應的環境（`千萬不可選錯！`）

|專案名稱                  |雲端站台名稱               | Project build configuration|      
|------------------------|--------------------------|--------------------------|
|Binodata.ClawDevice.Management.Web| BinodataClawDeviceManagementWeb|Release Any CPU|
|Cocoma.ClawApp.Admin.Web| CocomaClawAppAdminWeb|Release Any CPU|
|Cocoma.ClawApp.WebApi| CocomaClawAppWebApi|Release Any CPU|
|BinodataWebAuth-dev| BinodataWebAuth-dev|MemberRelease Any CPU|
|BinodataWebAuth-dev| Cocomen-iot-admin-device-auth|DeviceManagement Any CPU|

* 點選next
* Project build configuration請參考上表選擇相對應的configurration（`千萬不可選錯！`）
* 點選next
* 點選Deploy

## 方案檔資料夾說明

|資料夾名稱                  |說明                       |
|------------------------|--------------------------|
|Core| Core 資料夾專門放主要商業行為邏輯，共用的專案|
|DataAccess| DataAccess 資料夾專門放與資料庫相關的處理專案|
|Solution Items| Solution Items 資料夾專門放方案檔的說明，README.md|
|Test|Test 資料夾專門放測試專案，README.md|
|Web|資料夾專門放Web，Web Api專案，README.md|

## Web專案檔說明

|專案名稱                  |說明                       |備註|
|------------------------|--------------------------|--|
|Cocoma.ClawApp.Admin.Web| Cocoma App 後台管理系統專案||
|Cocoma.ClawApp.WebApi| Cocoma App 控制 娃娃機 Web Api||
|Cocoma.ClawApp.Business| Cocoma App 控制 娃娃機 與 後台管理系統 主要核心商業邏輯層||
|Binodata.ClawDevice.Management.Web|Device裝置管理系統專案||
|Binodata.ClawDevice.Management.Business|Device裝置管理系統商業邏輯層||
|Binodata.IoT.Library|IoT 系統所需要使用的專案            |於另一個Git儲存庫，[連結](https://bitbucket.org/binodataiot/binodata.iot.library)|

## SQL資料庫說明

|資料庫名稱                  |說明                       |備註|
|------------------------|--------------------------|--|
|COCOMA_MEMBER_DB| Cocomen App與Admin後台管理系統資料庫||
|ClawAppAuthentication| Cocoma App與Admin後台管理系統驗證伺服器||
|BINODATA_IOT_COCOMA| Device裝置後台管理系統資料庫||
|CocomaIoT_Admin_Authentication|Device裝置後台管理系統驗證伺服器||

## 版本控管系統
* 使用 git 版本控制系統
* 雲端儲存庫: Bitbucket
* 權限與帳號: 請與專案管理者申請 (bevis@binodata.com)
