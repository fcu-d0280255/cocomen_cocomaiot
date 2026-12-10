/*
Post-Deployment Script Template							
--------------------------------------------------------------------------------------
 This file contains SQL statements that will be appended to the build script.		
 Use SQLCMD syntax to include a file in the post-deployment script.			
 Example:      :r .\myfile.sql								
 Use SQLCMD syntax to reference a variable in the post-deployment script.		
 Example:      :setvar TableName MyTable							
               SELECT * FROM [$(TableName)]					
--------------------------------------------------------------------------------------
*/

USE [COCOMA_MEMBER_DB]
GO

if( (SELECT COUNT([ClientId]) FROM [dbo].[Client] WHERE [ClientId] = 1) = 0 )
BEGIN
	SET IDENTITY_INSERT [dbo].[Client] ON;

	INSERT INTO [dbo].[Client] ([ClientId],[ClientGUID],[TaxId],[ClientAliasesName],[Telephone],[Fax],[Name],[Layer],[ClientType],[Memo],[ParentClientId],[Creator],[CreateDateTime],[Updator],[UpdateDateTime],[Account]) 
	VALUES (1,NEWID(),null,'Cocomen','0225987055','0225987712',N'珂珂瑪物聯網',0,0,null,null,'System',GETDATE(),null,null,'201705181738')
	
END
GO

if( (Select COUNT([AccountTypeId]) FROM [dbo].[AccountType]) = 0 )
BEGIN
	INSERT INTO [dbo].[AccountType] ([AccountTypeId],[AccountTypeName]) VALUES(0,N'sa')
	INSERT INTO [dbo].[AccountType] ([AccountTypeId],[AccountTypeName]) VALUES(1,N'管理者')
	INSERT INTO [dbo].[AccountType] ([AccountTypeId],[AccountTypeName]) VALUES(2,N'經銷商')
	INSERT INTO [dbo].[AccountType] ([AccountTypeId],[AccountTypeName]) VALUES(3,N'特約商')
	INSERT INTO [dbo].[AccountType] ([AccountTypeId],[AccountTypeName]) VALUES(4,N'特約商手機帳號')
	INSERT INTO [dbo].[AccountType] ([AccountTypeId],[AccountTypeName]) VALUES(5,N'TypeA')
	INSERT INTO [dbo].[AccountType] ([AccountTypeId],[AccountTypeName]) VALUES(6,N'TypeB')
	INSERT INTO [dbo].[AccountType] ([AccountTypeId],[AccountTypeName]) VALUES(7,N'TypeC')
	INSERT INTO [dbo].[AccountType] ([AccountTypeId],[AccountTypeName]) VALUES(8,N'TypeD')
END
GO

if( (Select COUNT([Id]) FROM [dbo].[ClientType]) = 0 )
BEGIN
	INSERT INTO [dbo].[ClientType] ([Id],[TypeName]) VALUES(0,N'總部')
	INSERT INTO [dbo].[ClientType] ([Id],[TypeName]) VALUES(1,N'經銷商')
	INSERT INTO [dbo].[ClientType] ([Id],[TypeName]) VALUES(2,N'特約商')

END
GO

if( (Select COUNT([CurrencyId]) FROM [dbo].[Currency]) = 0 )
BEGIN
	INSERT INTO [dbo].[Currency] ([CurrencyId],[Type]) VALUES(1,N'每日次數')
	INSERT INTO [dbo].[Currency] ([CurrencyId],[Type]) VALUES(2,N'遊戲次數')
	INSERT INTO [dbo].[Currency] ([CurrencyId],[Type]) VALUES(3,N'晶幣')
END
GO


if( (Select COUNT([PocketId]) FROM [dbo].[ClientPocket]) = 0 )
BEGIN
	INSERT INTO [dbo].[ClientPocket]([ClientId],[CurrencyId],[Amount],[CreateDateTime],[UpdateDateTime])VALUES(1,1,9999,GETDATE(),GETDATE())
	INSERT INTO [dbo].[ClientPocket]([ClientId],[CurrencyId],[Amount],[CreateDateTime],[UpdateDateTime])VALUES(1,2,9999,GETDATE(),GETDATE())
END
GO

if( (Select COUNT([Lvl]) FROM [dbo].[LvlMap]) = 0 )
BEGIN
	INSERT INTO [dbo].[LvlMap] ([Lvl],[BallUpper],[CumNum]) VALUES(1,10,0)
	INSERT INTO [dbo].[LvlMap] ([Lvl],[BallUpper],[CumNum]) VALUES(2,11,5)
	INSERT INTO [dbo].[LvlMap] ([Lvl],[BallUpper],[CumNum]) VALUES(3,12,11)
	INSERT INTO [dbo].[LvlMap] ([Lvl],[BallUpper],[CumNum]) VALUES(4,13,18)
	INSERT INTO [dbo].[LvlMap] ([Lvl],[BallUpper],[CumNum]) VALUES(5,14,26)
	INSERT INTO [dbo].[LvlMap] ([Lvl],[BallUpper],[CumNum]) VALUES(6,15,36)
	INSERT INTO [dbo].[LvlMap] ([Lvl],[BallUpper],[CumNum]) VALUES(7,16,48)
	INSERT INTO [dbo].[LvlMap] ([Lvl],[BallUpper],[CumNum]) VALUES(8,17,62)
	INSERT INTO [dbo].[LvlMap] ([Lvl],[BallUpper],[CumNum]) VALUES(9,18,78)
	INSERT INTO [dbo].[LvlMap] ([Lvl],[BallUpper],[CumNum]) VALUES(10,19,96)
	INSERT INTO [dbo].[LvlMap] ([Lvl],[BallUpper],[CumNum]) VALUES(11,20,118)
	INSERT INTO [dbo].[LvlMap] ([Lvl],[BallUpper],[CumNum]) VALUES(12,21,144)
	INSERT INTO [dbo].[LvlMap] ([Lvl],[BallUpper],[CumNum]) VALUES(13,22,174)
	INSERT INTO [dbo].[LvlMap] ([Lvl],[BallUpper],[CumNum]) VALUES(14,23,208)
	INSERT INTO [dbo].[LvlMap] ([Lvl],[BallUpper],[CumNum]) VALUES(15,24,246)
	INSERT INTO [dbo].[LvlMap] ([Lvl],[BallUpper],[CumNum]) VALUES(16,25,290)
	INSERT INTO [dbo].[LvlMap] ([Lvl],[BallUpper],[CumNum]) VALUES(17,26,340)
	INSERT INTO [dbo].[LvlMap] ([Lvl],[BallUpper],[CumNum]) VALUES(18,27,396)
	INSERT INTO [dbo].[LvlMap] ([Lvl],[BallUpper],[CumNum]) VALUES(19,28,458)
	INSERT INTO [dbo].[LvlMap] ([Lvl],[BallUpper],[CumNum]) VALUES(20,29,526)
	INSERT INTO [dbo].[LvlMap] ([Lvl],[BallUpper],[CumNum]) VALUES(21,30,620)
	INSERT INTO [dbo].[LvlMap] ([Lvl],[BallUpper],[CumNum]) VALUES(22,31,725)
	INSERT INTO [dbo].[LvlMap] ([Lvl],[BallUpper],[CumNum]) VALUES(23,32,845)
	INSERT INTO [dbo].[LvlMap] ([Lvl],[BallUpper],[CumNum]) VALUES(24,33,985)
	INSERT INTO [dbo].[LvlMap] ([Lvl],[BallUpper],[CumNum]) VALUES(25,34,1150)
	INSERT INTO [dbo].[LvlMap] ([Lvl],[BallUpper],[CumNum]) VALUES(26,35,1345)
	INSERT INTO [dbo].[LvlMap] ([Lvl],[BallUpper],[CumNum]) VALUES(27,36,1575)
	INSERT INTO [dbo].[LvlMap] ([Lvl],[BallUpper],[CumNum]) VALUES(28,37,1845)
	INSERT INTO [dbo].[LvlMap] ([Lvl],[BallUpper],[CumNum]) VALUES(29,38,2160)
	INSERT INTO [dbo].[LvlMap] ([Lvl],[BallUpper],[CumNum]) VALUES(30,39,2525)
	INSERT INTO [dbo].[LvlMap] ([Lvl],[BallUpper],[CumNum]) VALUES(31,40,9999)

END
GO
if( (Select COUNT([TransactionId]) FROM [dbo].[Transaction]) = 0 )
BEGIN
	INSERT INTO [dbo].[Transaction] ([TransactionId],[Type],[CurrencyId]) VALUES(1,N'系統贈次',1)
	INSERT INTO [dbo].[Transaction] ([TransactionId],[Type],[CurrencyId]) VALUES(2,N'購買次數',2)
	INSERT INTO [dbo].[Transaction] ([TransactionId],[Type],[CurrencyId]) VALUES(3,N'贈送次數(系統次數)',1)
	INSERT INTO [dbo].[Transaction] ([TransactionId],[Type],[CurrencyId]) VALUES(4,N'贈送次數(購買次數)',2)
	INSERT INTO [dbo].[Transaction] ([TransactionId],[Type],[CurrencyId]) VALUES(5,N'移轉(系統次數)',1)	
	INSERT INTO [dbo].[Transaction] ([TransactionId],[Type],[CurrencyId]) VALUES(6,N'移轉(購買次數)',2)
	INSERT INTO [dbo].[Transaction] ([TransactionId],[Type],[CurrencyId]) VALUES(7,N'遊戲(系統次數)',1)	
	INSERT INTO [dbo].[Transaction] ([TransactionId],[Type],[CurrencyId]) VALUES(8,N'遊戲(購買次數)',2)
	INSERT INTO [dbo].[Transaction] ([TransactionId],[Type],[CurrencyId]) VALUES(9,N'移轉(充值預扣)',2)
	INSERT INTO [dbo].[Transaction] ([TransactionId],[Type],[CurrencyId]) VALUES(10,N'移轉(充值歸還)',2)
	INSERT INTO [dbo].[Transaction] ([TransactionId],[Type],[CurrencyId]) VALUES(11,N'虛擬遊戲(系統次數)',1)
	INSERT INTO [dbo].[Transaction] ([TransactionId],[Type],[CurrencyId]) VALUES(12,N'虛擬遊戲(購買次數)',2)
	INSERT INTO [dbo].[Transaction] ([TransactionId],[Type],[CurrencyId]) VALUES(13,N'虛擬遊戲(晶幣)',3)
END
GO

if( (Select COUNT([ClientStatusId]) FROM [dbo].[ClientStatus]) = 0 )
BEGIN
	INSERT INTO [dbo].[ClientStatus] ([ClientStatusId],[TypeName]) VALUES(0,N'啟用')
	INSERT INTO [dbo].[ClientStatus] ([ClientStatusId],[TypeName]) VALUES(1,N'審核中')
	INSERT INTO [dbo].[ClientStatus] ([ClientStatusId],[TypeName]) VALUES(2,N'停權')
END
GO

if( (Select COUNT([Id]) FROM [dbo].[RoleType]) = 0 )
BEGIN
	INSERT INTO [dbo].[RoleType] ([Id],[Name]) VALUES(0,N'經銷商')
	INSERT INTO [dbo].[RoleType] ([Id],[Name]) VALUES(1,N'特約商')
	INSERT INTO [dbo].[RoleType] ([Id],[Name]) VALUES(2,N'會員')
END
GO

if( (Select COUNT([Id]) FROM [dbo].[IniTable]) = 0 )
BEGIN
	INSERT INTO [dbo].[IniTable] ([Id],[Amount],[Memo]) VALUES(0,1000,N'經銷商系統贈送次數初始值')
	INSERT INTO [dbo].[IniTable] ([Id],[Amount],[Memo]) VALUES(1,1000,N'特約商系統贈送次數初始值')
	INSERT INTO [dbo].[IniTable] ([Id],[Amount],[Memo]) VALUES(2,0,N'會員系統贈送次數初始值')
	INSERT INTO [dbo].[IniTable] ([Id],[Amount],[Memo]) VALUES(3,3,N'10等以下會員每日系統贈送次數')
	INSERT INTO [dbo].[IniTable] ([Id],[Amount],[Memo]) VALUES(4,9999,N'會員購買次數初始值')
	INSERT INTO [dbo].[IniTable] ([Id],[Amount],[Memo]) VALUES(5,0,N'會員晶幣初始值')
	INSERT INTO [dbo].[IniTable] ([Id],[Amount],[Memo]) VALUES(6,15,N'分鐘(現場提交審核失效時間)')
	INSERT INTO [dbo].[IniTable] ([Id],[Amount],[Memo]) VALUES(7,30,N'天(系統產生審核失效時間)')
	INSERT INTO [dbo].[IniTable] ([Id],[Amount],[Memo]) VALUES(8,4,N'20等以下會員每日系統贈送次數')
END
GO

if( (Select COUNT([Id]) FROM [dbo].[APPStatus]) = 0 )
BEGIN
	INSERT INTO [dbo].[APPStatus] ([Id],[TypeName]) VALUES(0,N'審核中')
	INSERT INTO [dbo].[APPStatus] ([Id],[TypeName]) VALUES(1,N'完成')
	INSERT INTO [dbo].[APPStatus] ([Id],[TypeName]) VALUES(2,N'取消')
END
GO

if((Select Count([Id]) FROM　[dbo].[ClientCategory]) = 0)
BEGIN
	INSERT INTO [dbo].[ClientCategory] ([Id],[Name]) VALUES (1,N'餐飲')
	INSERT INTO [dbo].[ClientCategory] ([Id],[Name]) VALUES (2,N'服飾')
	INSERT INTO [dbo].[ClientCategory] ([Id],[Name]) VALUES (3,N'住宅')
	INSERT INTO [dbo].[ClientCategory] ([Id],[Name]) VALUES (4,N'交通')
	INSERT INTO [dbo].[ClientCategory] ([Id],[Name]) VALUES (5,N'教育')
	INSERT INTO [dbo].[ClientCategory] ([Id],[Name]) VALUES (6,N'娛樂')
	INSERT INTO [dbo].[ClientCategory] ([Id],[Name]) VALUES (7,N'其他')
END
GO

if((Select Count([PrizeRuleTypeId]) FROM　[dbo].[PrizeRuleType]) = 0)
BEGIN
	SET IDENTITY_INSERT [dbo].[PrizeRuleType] ON;
	INSERT INTO [dbo].[PrizeRuleType] ([PrizeRuleTypeId],[TypeName]) VALUES (0,N'未選擇')
	INSERT INTO [dbo].[PrizeRuleType] ([PrizeRuleTypeId],[TypeName]) VALUES (1,N'單球')
	INSERT INTO [dbo].[PrizeRuleType] ([PrizeRuleTypeId],[TypeName]) VALUES (2,N'賓果')
	INSERT INTO [dbo].[PrizeRuleType] ([PrizeRuleTypeId],[TypeName]) VALUES (3,N'轉轉樂')
	INSERT INTO [dbo].[PrizeRuleType] ([PrizeRuleTypeId],[TypeName]) VALUES (4,N'樂透')
	INSERT INTO [dbo].[PrizeRuleType] ([PrizeRuleTypeId],[TypeName]) VALUES (5,N'四星彩')

	SET IDENTITY_INSERT [dbo].[PrizeRuleType] OFF;
END
GO

if((Select Count([Id]) FROM　[dbo].[BingoSubject]) = 0)
BEGIN
	INSERT INTO [dbo].[BingoSubject] ([GUID],[Value],[Active],[CreateDateTime]) VALUES (NEWID(),'111,112,113,114,115,116,117,118,119',1,GETDATE())
END
GO

if((Select Count([Id]) FROM　[dbo].[FourStarSubject]) = 0)
BEGIN
	INSERT INTO [dbo].[FourStarSubject] ([GUID],[Value],[Active],[CreateDateTime]) VALUES (NEWID(),'111,112,113,114',1,GETDATE())
	INSERT INTO [dbo].[FourStarSubject] ([GUID],[Value],[Active],[CreateDateTime]) VALUES (NEWID(),'115,116,117,118',1,GETDATE())
	INSERT INTO [dbo].[FourStarSubject] ([GUID],[Value],[Active],[CreateDateTime]) VALUES (NEWID(),'119,111,112,113',1,GETDATE())
	INSERT INTO [dbo].[FourStarSubject] ([GUID],[Value],[Active],[CreateDateTime]) VALUES (NEWID(),'114,115,116,117',1,GETDATE())

END
GO

if((Select Count([Id]) FROM　[dbo].[BallPrizeType]) = 0)
BEGIN
	INSERT INTO [dbo].[BallPrizeType] ([Id],[Name]) VALUES (1,N'數量')
	INSERT INTO [dbo].[BallPrizeType] ([Id],[Name]) VALUES (2,N'機率')
END
GO


if((Select Count([Id]) FROM　[dbo].[Ball]) = 0)
BEGIN
	INSERT INTO [dbo].[Ball] ([GUID],[BallNumber],[Value],[TypeId],[CreateDateTime]) VALUES (NEWID(),111,0,2,GETDATE())
	INSERT INTO [dbo].[Ball] ([GUID],[BallNumber],[Value],[TypeId],[CreateDateTime]) VALUES (NEWID(),112,0,2,GETDATE())
	INSERT INTO [dbo].[Ball] ([GUID],[BallNumber],[Value],[TypeId],[CreateDateTime]) VALUES (NEWID(),113,0,2,GETDATE())
	INSERT INTO [dbo].[Ball] ([GUID],[BallNumber],[Value],[TypeId],[CreateDateTime]) VALUES (NEWID(),114,0,2,GETDATE())
	INSERT INTO [dbo].[Ball] ([GUID],[BallNumber],[Value],[TypeId],[CreateDateTime]) VALUES (NEWID(),115,0,2,GETDATE())
	INSERT INTO [dbo].[Ball] ([GUID],[BallNumber],[Value],[TypeId],[CreateDateTime]) VALUES (NEWID(),116,0,2,GETDATE())
	INSERT INTO [dbo].[Ball] ([GUID],[BallNumber],[Value],[TypeId],[CreateDateTime]) VALUES (NEWID(),117,0,2,GETDATE())
	INSERT INTO [dbo].[Ball] ([GUID],[BallNumber],[Value],[TypeId],[CreateDateTime]) VALUES (NEWID(),118,0,2,GETDATE())
	INSERT INTO [dbo].[Ball] ([GUID],[BallNumber],[Value],[TypeId],[CreateDateTime]) VALUES (NEWID(),119,0,2,GETDATE())
END
GO

if((Select Count([PrizeRuleId]) FROM　[dbo].[PrizeRule]) = 0)
BEGIN
	SET IDENTITY_INSERT [dbo].[PrizeRule] ON;
	INSERT INTO [dbo].[PrizeRule] ([PrizeRuleId],[RuleTypeId],[Condition]) VALUES (0,0,N'未選擇')
	INSERT INTO [dbo].[PrizeRule] ([PrizeRuleId],[RuleTypeId],[Condition]) VALUES (1,2,N'1條線')
	INSERT INTO [dbo].[PrizeRule] ([PrizeRuleId],[RuleTypeId],[Condition]) VALUES (2,2,N'2條線')
	INSERT INTO [dbo].[PrizeRule] ([PrizeRuleId],[RuleTypeId],[Condition]) VALUES (3,2,N'3條線')
	INSERT INTO [dbo].[PrizeRule] ([PrizeRuleId],[RuleTypeId],[Condition]) VALUES (4,2,N'4條線')
	INSERT INTO [dbo].[PrizeRule] ([PrizeRuleId],[RuleTypeId],[Condition]) VALUES (5,2,N'5條線')
	INSERT INTO [dbo].[PrizeRule] ([PrizeRuleId],[RuleTypeId],[Condition]) VALUES (6,2,N'6條線')
	INSERT INTO [dbo].[PrizeRule] ([PrizeRuleId],[RuleTypeId],[Condition]) VALUES (7,2,N'7條線')
	INSERT INTO [dbo].[PrizeRule] ([PrizeRuleId],[RuleTypeId],[Condition]) VALUES (8,2,N'8條線')

	INSERT INTO [dbo].[PrizeRule] ([PrizeRuleId],[RuleTypeId],[Condition]) VALUES (9,3,N'0')
	INSERT INTO [dbo].[PrizeRule] ([PrizeRuleId],[RuleTypeId],[Condition]) VALUES (10,3,N'1')
	INSERT INTO [dbo].[PrizeRule] ([PrizeRuleId],[RuleTypeId],[Condition]) VALUES (11,3,N'2')
	INSERT INTO [dbo].[PrizeRule] ([PrizeRuleId],[RuleTypeId],[Condition]) VALUES (12,3,N'3')
	INSERT INTO [dbo].[PrizeRule] ([PrizeRuleId],[RuleTypeId],[Condition]) VALUES (13,3,N'4')
	INSERT INTO [dbo].[PrizeRule] ([PrizeRuleId],[RuleTypeId],[Condition]) VALUES (14,3,N'5')

	INSERT INTO [dbo].[PrizeRule] ([PrizeRuleId],[RuleTypeId],[Condition]) VALUES (15,4,N'3顆球')
	INSERT INTO [dbo].[PrizeRule] ([PrizeRuleId],[RuleTypeId],[Condition]) VALUES (16,4,N'4顆球')
	INSERT INTO [dbo].[PrizeRule] ([PrizeRuleId],[RuleTypeId],[Condition]) VALUES (17,4,N'5顆球')
	INSERT INTO [dbo].[PrizeRule] ([PrizeRuleId],[RuleTypeId],[Condition]) VALUES (18,4,N'6顆球')

	INSERT INTO [dbo].[PrizeRule] ([PrizeRuleId],[RuleTypeId],[Condition]) VALUES (19,5,N'四星彩')

	SET IDENTITY_INSERT [dbo].[PrizeRule] OFF;
END
GO

if((Select Count([AttributeId]) FROM　[dbo].[PrizeAttribute]) = 0)
BEGIN
	INSERT INTO [dbo].[PrizeAttribute] ([AttributeId],[AttributeName]) VALUES (0,N'實體')
	INSERT INTO [dbo].[PrizeAttribute] ([AttributeId],[AttributeName]) VALUES (1,N'虛擬')
	INSERT INTO [dbo].[PrizeAttribute] ([AttributeId],[AttributeName]) VALUES (2,N'現金')
END
GO

if((Select Count([Id]) FROM　[dbo].[Prize]) = 0)
BEGIN
	SET IDENTITY_INSERT [dbo].[Prize] ON;
	INSERT INTO [dbo].[Prize] ([Id],[GUID],[Title],[PrizeRuleId],[AttributeId],[Inventory],[Publish],[CreateDateTime]) VALUES (1,NEWID(),N'1條線',1,0,0,1,GETDATE())
	INSERT INTO [dbo].[Prize] ([Id],[GUID],[Title],[PrizeRuleId],[AttributeId],[Inventory],[Publish],[CreateDateTime]) VALUES (2,NEWID(),N'2條線',2,0,0,1,GETDATE())
	INSERT INTO [dbo].[Prize] ([Id],[GUID],[Title],[PrizeRuleId],[AttributeId],[Inventory],[Publish],[CreateDateTime]) VALUES (3,NEWID(),N'3條線',3,0,0,1,GETDATE())
	INSERT INTO [dbo].[Prize] ([Id],[GUID],[Title],[PrizeRuleId],[AttributeId],[Inventory],[Publish],[CreateDateTime]) VALUES (4,NEWID(),N'4條線',4,0,0,1,GETDATE())
	INSERT INTO [dbo].[Prize] ([Id],[GUID],[Title],[PrizeRuleId],[AttributeId],[Inventory],[Publish],[CreateDateTime]) VALUES (5,NEWID(),N'5條線',5,0,0,1,GETDATE())
	INSERT INTO [dbo].[Prize] ([Id],[GUID],[Title],[PrizeRuleId],[AttributeId],[Inventory],[Publish],[CreateDateTime]) VALUES (6,NEWID(),N'6條線',6,0,0,1,GETDATE())
	INSERT INTO [dbo].[Prize] ([Id],[GUID],[Title],[PrizeRuleId],[AttributeId],[Inventory],[Publish],[CreateDateTime]) VALUES (7,NEWID(),N'7條線',7,0,0,1,GETDATE())
	INSERT INTO [dbo].[Prize] ([Id],[GUID],[Title],[PrizeRuleId],[AttributeId],[Inventory],[Publish],[CreateDateTime]) VALUES (8,NEWID(),N'8條線',8,0,0,1,GETDATE())

	INSERT INTO [dbo].[Prize] ([Id],[GUID],[Title],[PrizeRuleId],[AttributeId],[Inventory],[Publish],[CreateDateTime]) VALUES (9,NEWID(),N'鑽石',9,0,0,1,GETDATE())
	INSERT INTO [dbo].[Prize] ([Id],[GUID],[Title],[PrizeRuleId],[AttributeId],[Inventory],[Publish],[CreateDateTime]) VALUES (10,NEWID(),N'金',10,0,0,1,GETDATE())
	INSERT INTO [dbo].[Prize] ([Id],[GUID],[Title],[PrizeRuleId],[AttributeId],[Inventory],[Publish],[CreateDateTime]) VALUES (11,NEWID(),N'銀',11,0,0,1,GETDATE())
	INSERT INTO [dbo].[Prize] ([Id],[GUID],[Title],[PrizeRuleId],[AttributeId],[Inventory],[Publish],[CreateDateTime]) VALUES (12,NEWID(),N'銅',12,0,0,1,GETDATE())
	INSERT INTO [dbo].[Prize] ([Id],[GUID],[Title],[PrizeRuleId],[AttributeId],[Inventory],[Publish],[CreateDateTime]) VALUES (13,NEWID(),N'鐵',13,0,0,1,GETDATE())
	INSERT INTO [dbo].[Prize] ([Id],[GUID],[Title],[PrizeRuleId],[AttributeId],[Inventory],[Publish],[CreateDateTime]) VALUES (14,NEWID(),N'鋁',14,0,0,1,GETDATE())

	INSERT INTO [dbo].[Prize] ([Id],[GUID],[Title],[PrizeRuleId],[AttributeId],[Inventory],[Publish],[CreateDateTime]) VALUES (15,NEWID(),N'3顆球',15,0,0,1,GETDATE())
	INSERT INTO [dbo].[Prize] ([Id],[GUID],[Title],[PrizeRuleId],[AttributeId],[Inventory],[Publish],[CreateDateTime]) VALUES (16,NEWID(),N'4顆球',16,0,0,1,GETDATE())
	INSERT INTO [dbo].[Prize] ([Id],[GUID],[Title],[PrizeRuleId],[AttributeId],[Inventory],[Publish],[CreateDateTime]) VALUES (17,NEWID(),N'5顆球',17,0,0,1,GETDATE())
	INSERT INTO [dbo].[Prize] ([Id],[GUID],[Title],[PrizeRuleId],[AttributeId],[Inventory],[Publish],[CreateDateTime]) VALUES (18,NEWID(),N'6顆球',18,0,0,1,GETDATE())

	INSERT INTO [dbo].[Prize] ([Id],[GUID],[Title],[PrizeRuleId],[AttributeId],[Inventory],[Publish],[CreateDateTime]) VALUES (19,NEWID(),N'四星彩',19,0,0,1,GETDATE())

	SET IDENTITY_INSERT [dbo].[Prize] OFF;
END
GO

if((Select Count([ExchangeStatusId]) FROM　[dbo].[ExchangeStatus]) = 0)
BEGIN
	INSERT INTO [dbo].[ExchangeStatus] ([ExchangeStatusId],[StatusName]) VALUES (0,N'準備中')
	INSERT INTO [dbo].[ExchangeStatus] ([ExchangeStatusId],[StatusName]) VALUES (1,N'資料未填')
	INSERT INTO [dbo].[ExchangeStatus] ([ExchangeStatusId],[StatusName]) VALUES (2,N'自取未領')
	INSERT INTO [dbo].[ExchangeStatus] ([ExchangeStatusId],[StatusName]) VALUES (3,N'已經出貨')
	INSERT INTO [dbo].[ExchangeStatus] ([ExchangeStatusId],[StatusName]) VALUES (4,N'寄件退還')
	INSERT INTO [dbo].[ExchangeStatus] ([ExchangeStatusId],[StatusName]) VALUES (5,N'逾時未領')
	INSERT INTO [dbo].[ExchangeStatus] ([ExchangeStatusId],[StatusName]) VALUES (6,N'資料有誤')
	INSERT INTO [dbo].[ExchangeStatus] ([ExchangeStatusId],[StatusName]) VALUES (7,N'核定取消')
	INSERT INTO [dbo].[ExchangeStatus] ([ExchangeStatusId],[StatusName]) VALUES (8,N'出貨中')
END
GO

if( (SELECT COUNT([Id]) FROM [dbo].[ApiTable]) = 0 )
BEGIN
	SET IDENTITY_INSERT [dbo].[ApiTable] ON;

	INSERT INTO [dbo].[ApiTable]([Id],[ResultCode],[ResultMessage])VALUES(1,0,N'success')
	INSERT INTO [dbo].[ApiTable]([Id],[ResultCode],[ResultMessage])VALUES(2,199,N'未知或未定義的例外')
	INSERT INTO [dbo].[ApiTable]([Id],[ResultCode],[ResultMessage])VALUES(3,101,N'資料庫例外錯誤')
	INSERT INTO [dbo].[ApiTable]([Id],[ResultCode],[ResultMessage])VALUES(4,102,N'外部系統整合例外錯誤')
	INSERT INTO [dbo].[ApiTable]([Id],[ResultCode],[ResultMessage])VALUES(5,201,N'驗證錯誤')
	INSERT INTO [dbo].[ApiTable]([Id],[ResultCode],[ResultMessage])VALUES(6,202,N'次數不足')
	INSERT INTO [dbo].[ApiTable]([Id],[ResultCode],[ResultMessage])VALUES(7,203,N'彩球已滿')
	INSERT INTO [dbo].[ApiTable]([Id],[ResultCode],[ResultMessage])VALUES(8,204,N'機器不存在(或條碼錯誤)')
	INSERT INTO [dbo].[ApiTable]([Id],[ResultCode],[ResultMessage])VALUES(9,205,N'會員未註冊')
	INSERT INTO [dbo].[ApiTable]([Id],[ResultCode],[ResultMessage])VALUES(10,206,N'機器使用中')
	INSERT INTO [dbo].[ApiTable]([Id],[ResultCode],[ResultMessage])VALUES(11,401,N'商店不存在')
	INSERT INTO [dbo].[ApiTable]([Id],[ResultCode],[ResultMessage])VALUES(12,402,N'查無此交易紀錄,交易取消失敗')
	INSERT INTO [dbo].[ApiTable]([Id],[ResultCode],[ResultMessage])VALUES(13,403,N'特約商次數不足,交易確認失敗')
	INSERT INTO [dbo].[ApiTable]([Id],[ResultCode],[ResultMessage])VALUES(14,404,N'查無此交易紀錄,交易確認失敗')
	INSERT INTO [dbo].[ApiTable]([Id],[ResultCode],[ResultMessage])VALUES(15,405,N'登入失敗,帳號停權中')
	SET IDENTITY_INSERT [dbo].[ApiTable] OFF;
	
END
GO

if((Select Count([Id]) FROM　[dbo].[GameStatus]) = 0)
BEGIN
	INSERT INTO [dbo].[GameStatus] ([Id],[Name]) VALUES (0,N'遊戲開始')
	INSERT INTO [dbo].[GameStatus] ([Id],[Name]) VALUES (1,N'遊戲結果')
END
GO


if( (Select COUNT([Id]) FROM [dbo].[LotteryStatus]) = 0 )
BEGIN
	INSERT INTO [dbo].[LotteryStatus] ([Id],[TypeName]) VALUES(0,N'未使用')
	INSERT INTO [dbo].[LotteryStatus] ([Id],[TypeName]) VALUES(1,N'逾期')
	INSERT INTO [dbo].[LotteryStatus] ([Id],[TypeName]) VALUES(2,N'已兌換')
END
GO


if( (Select COUNT([Id]) FROM [dbo].[DepositType]) = 0 )
BEGIN
	INSERT INTO [dbo].[DepositType] ([Id],[Name]) VALUES(0,N'現場提交')
	INSERT INTO [dbo].[DepositType] ([Id],[Name]) VALUES(1,N'系統產生')
END
GO


if( (Select COUNT([Id]) FROM [dbo].[SecureConfigSetting]) = 0 )
BEGIN
	INSERT INTO [dbo].[SecureConfigSetting] ([Id],[key],[Value]) VALUES(1,'FTPaccount','binodata')
	INSERT INTO [dbo].[SecureConfigSetting] ([Id],[key],[Value]) VALUES(2,'FTPpassword','123456')
	INSERT INTO [dbo].[SecureConfigSetting] ([Id],[key],[Value]) VALUES(3,'GoogleMapApiKey','AIzaSyCf6Ej5LuFykTEt7MufFfcWtb8S1tjxmLo')
	INSERT INTO [dbo].[SecureConfigSetting] ([Id],[key],[Value]) VALUES(4,'GooglereCAPTCHASitekey','6LdXTC0UAAAAANqS-F0KdtHZORyZbEVOE7Ot7ABT')
	INSERT INTO [dbo].[SecureConfigSetting] ([Id],[key],[Value]) VALUES(5,'GooglereCAPTCHASecretkey','6LdXTC0UAAAAAENbrbfsTU1oYYIfJCB0oFELuaPm')
END
GO

if( (Select COUNT([Id]) FROM [dbo].[CoinWeightValue]) = 0 )
BEGIN
	INSERT INTO [dbo].[CoinWeightValue] ([Id],[PrizeId],[Value],[AttributeId],[CreateDateTime],[UpdateDateTime]) VALUES(0,9,10,0,GETDATE(),GETDATE())
	INSERT INTO [dbo].[CoinWeightValue] ([Id],[PrizeId],[Value],[AttributeId],[CreateDateTime],[UpdateDateTime]) VALUES(1,10,10,0,GETDATE(),GETDATE())
	INSERT INTO [dbo].[CoinWeightValue] ([Id],[PrizeId],[Value],[AttributeId],[CreateDateTime],[UpdateDateTime]) VALUES(2,11,10,0,GETDATE(),GETDATE())
	INSERT INTO [dbo].[CoinWeightValue] ([Id],[PrizeId],[Value],[AttributeId],[CreateDateTime],[UpdateDateTime]) VALUES(3,12,10,0,GETDATE(),GETDATE())
	INSERT INTO [dbo].[CoinWeightValue] ([Id],[PrizeId],[Value],[AttributeId],[CreateDateTime],[UpdateDateTime]) VALUES(4,13,10,0,GETDATE(),GETDATE())
	INSERT INTO [dbo].[CoinWeightValue] ([Id],[PrizeId],[Value],[AttributeId],[CreateDateTime],[UpdateDateTime]) VALUES(5,14,10,0,GETDATE(),GETDATE())
END
GO

if((Select Count([ExchangeTypeId]) FROM　[dbo].[ExchangeType]) = 0)
BEGIN
	INSERT INTO [dbo].[ExchangeType] ([ExchangeTypeId],[TypeName]) VALUES (0,N'宅配')
	INSERT INTO [dbo].[ExchangeType] ([ExchangeTypeId],[TypeName]) VALUES (1,N'自取')
	INSERT INTO [dbo].[ExchangeType] ([ExchangeTypeId],[TypeName]) VALUES (2,N'超商取貨')
	INSERT INTO [dbo].[ExchangeType] ([ExchangeTypeId],[TypeName]) VALUES (3,N'智能櫃')
END
GO

if((Select Count([Id]) FROM　[dbo].[IssueCategory]) = 0)
BEGIN
	INSERT INTO [dbo].[IssueCategory] ([Id],[CategoryName]) VALUES (0,N'APP異常')
	INSERT INTO [dbo].[IssueCategory] ([Id],[CategoryName]) VALUES (1,N'尋寶機異常')
	INSERT INTO [dbo].[IssueCategory] ([Id],[CategoryName]) VALUES (2,N'帳戶問題')
	INSERT INTO [dbo].[IssueCategory] ([Id],[CategoryName]) VALUES (3,N'獎品問題')
	INSERT INTO [dbo].[IssueCategory] ([Id],[CategoryName]) VALUES (4,N'活動問題')
	INSERT INTO [dbo].[IssueCategory] ([Id],[CategoryName]) VALUES (5,N'參加活動')
END
GO

if((Select Count([Id]) FROM　[dbo].[IssueStatus]) = 0)
BEGIN
	INSERT INTO [dbo].[IssueStatus] ([Id],[TypeName]) VALUES (0,N'未處理')
	INSERT INTO [dbo].[IssueStatus] ([Id],[TypeName]) VALUES (1,N'處理中')
	INSERT INTO [dbo].[IssueStatus] ([Id],[TypeName]) VALUES (2,N'已完成')
END
GO

if((Select Count([Id]) FROM　[dbo].[VirtualExchangeStatus]) = 0)
BEGIN
	INSERT INTO [dbo].[VirtualExchangeStatus] ([Id],[StatusName]) VALUES (0,N'未兌換')
	INSERT INTO [dbo].[VirtualExchangeStatus] ([Id],[StatusName]) VALUES (1,N'已兌換')
END
GO

if((Select Count([Id]) FROM　[dbo].[ActivityPrizeType]) = 0)
BEGIN
	INSERT INTO [dbo].[ActivityPrizeType] ([Id],[TypeName]) VALUES (0,N'贈點')
	INSERT INTO [dbo].[ActivityPrizeType] ([Id],[TypeName]) VALUES (1,N'送禮')
END
GO

if((Select Count([Id]) FROM　[dbo].[ActivityPrizeAttribute]) = 0)
BEGIN
	INSERT INTO [dbo].[ActivityPrizeAttribute] ([Id],[AttributeName]) VALUES (0,N'期間獎勵')
	INSERT INTO [dbo].[ActivityPrizeAttribute] ([Id],[AttributeName]) VALUES (1,N'信件獎勵')
END
GO

if((Select Count([Id]) FROM　[dbo].[LeaderboardType]) = 0)
BEGIN
	INSERT INTO [dbo].[LeaderboardType] ([Id],[TypeName]) VALUES (0,N'遊玩最多次')
	INSERT INTO [dbo].[LeaderboardType] ([Id],[TypeName]) VALUES (1,N'夾中最多次')
	INSERT INTO [dbo].[LeaderboardType] ([Id],[TypeName]) VALUES (2,N'領獎最多次')
	INSERT INTO [dbo].[LeaderboardType] ([Id],[TypeName]) VALUES (3,N'失敗最多次')
END
GO

if( (Select COUNT([Id]) FROM [dbo].[PaymentType]) = 0 )
BEGIN
	INSERT INTO [dbo].[PaymentType] ([Id],[TypeName],[SpGatwayCode]) VALUES(0,N'ATM轉帳',N'VACC')
	INSERT INTO [dbo].[PaymentType] ([Id],[TypeName],[SpGatwayCode]) VALUES(1,N'信用卡',N'CREDIT' )
END
GO

if( (Select COUNT([Id]) FROM [dbo].[OrderStatusType]) = 0 )
BEGIN
	INSERT INTO [dbo].[OrderStatusType] ([Id],[TypeName]) VALUES(0,N'未付款')
	INSERT INTO [dbo].[OrderStatusType] ([Id],[TypeName]) VALUES(1,N'已付款')
	INSERT INTO [dbo].[OrderStatusType] ([Id],[TypeName]) VALUES(2,N'待轉帳')
	INSERT INTO [dbo].[OrderStatusType] ([Id],[TypeName]) VALUES(3,N'交易失敗')
END
GO

if( (Select COUNT([Id]) FROM [dbo].[SharedRewardStatus]) = 0 )
BEGIN
	INSERT INTO [dbo].[SharedRewardStatus] ([Id],[TypeName]) VALUES(0,N'未分潤')
	INSERT INTO [dbo].[SharedRewardStatus] ([Id],[TypeName]) VALUES(1,N'已分潤')
	INSERT INTO [dbo].[SharedRewardStatus] ([Id],[TypeName]) VALUES(2,N'無須分潤')
	INSERT INTO [dbo].[SharedRewardStatus] ([Id],[TypeName]) VALUES(3,N'分潤失敗')
	INSERT INTO [dbo].[SharedRewardStatus] ([Id],[TypeName]) VALUES(3,N'上層失敗')
	INSERT INTO [dbo].[SharedRewardStatus] ([Id],[TypeName]) VALUES(3,N'下層失敗')
END
GO

if( (Select COUNT([Id]) FROM [dbo].[SharedReward]) = 0 )
BEGIN
	INSERT INTO [dbo].[SharedReward] ([Id],[TypeName],[LayerSR],[UpperLayerSR]) VALUES(0,N'第一層經銷商',30,0)
	INSERT INTO [dbo].[SharedReward] ([Id],[TypeName],[LayerSR],[UpperLayerSR]) VALUES(1,N'第二層經銷商',20,10)
END
GO

if( (Select COUNT([Id]) FROM [dbo].[SpGatewayCommonInfo]) = 0 )
BEGIN
	INSERT INTO [dbo].[SpGatewayCommonInfo] ([Id],[MerchantId],[Key],[Vi]) VALUES(0,N'MS32945725',N'4MItglTkwAepxGdIys19h1hrDABYYVdk',N'8X9oGoxY8A4D7NHS')
END
GO

if( (Select COUNT([Id]) FROM [dbo].[ProductType]) = 0 )
BEGIN
	INSERT INTO [dbo].[ProductType] ([Id],[TypeName]) VALUES(0,N'次數')
	INSERT INTO [dbo].[ProductType] ([Id],[TypeName]) VALUES(1,N'廣告')
END
GO

if( (Select COUNT([Id]) FROM [dbo].[SharedRewardCommonInfo]) = 0 )
BEGIN
	INSERT INTO [dbo].[SharedRewardCommonInfo] ([Id],[BankAccount],[CompanyNo],[IDN],[Name]) VALUES(1,N'043221183884',N'7378',N'60264912',N'珂珂瑪物聯網股份有限公司')
END
GO

if( (Select COUNT([Id]) FROM [dbo].[VirtualExchangeType]) = 0 )
BEGIN
	INSERT INTO [dbo].[VirtualExchangeType] ([Id],[TypeName]) VALUES(0,N'遊戲兌換')
	INSERT INTO [dbo].[VirtualExchangeType] ([Id],[TypeName]) VALUES(1,N'簽到活動')
	INSERT INTO [dbo].[VirtualExchangeType] ([Id],[TypeName]) VALUES(2,N'站內信')
	INSERT INTO [dbo].[VirtualExchangeType] ([Id],[TypeName]) VALUES(3,N'QR條碼')
	INSERT INTO [dbo].[VirtualExchangeType] ([Id],[TypeName]) VALUES(4,N'任務獎勵')
END
GO


if( (Select COUNT([Id]) FROM [dbo].[TaskType]) = 0 )
BEGIN
	INSERT INTO [dbo].[TaskType] ([Id],[TypeName]) VALUES(0,N'升級獎勵')
	INSERT INTO [dbo].[TaskType] ([Id],[TypeName]) VALUES(1,N'遊玩次數')
	INSERT INTO [dbo].[TaskType] ([Id],[TypeName]) VALUES(2,N'領獎次數')
	INSERT INTO [dbo].[TaskType] ([Id],[TypeName]) VALUES(3,N'失敗次數')
END
GO