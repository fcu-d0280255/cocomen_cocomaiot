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

USE [BINODATA_IOT_COCOMA]
GO

if( (SELECT COUNT([ClientId]) FROM [dbo].[Clients] WHERE [ClientId] = 1) = 0 )
BEGIN
	SET IDENTITY_INSERT [dbo].[Clients] ON;

	INSERT INTO [dbo].[Clients] ([ClientId],[ClientGUID],[TaxId],[ClientAliasesName],[Telephone],[Fax],[Name],[Layer],[ClientType],[Memo],[ParentClientId],[Creator],[CreateDateTime],[Updator],[UpdateDateTime]) VALUES (1,NEWID(),null,'Binodata','0225987055','0225987712',N'台灣雲創軟體',0,'root',null,null,'System',GETDATE(),null,null)

	SET IDENTITY_INSERT [dbo].[Clients] OFF;
	
END
GO


if( (Select COUNT([AccountTypeId]) FROM [dbo].[AccountType]) = 0 )
BEGIN
	INSERT INTO [dbo].[AccountType] ([AccountTypeId],[AccountTypeName]) VALUES(0,N'sa')
	INSERT INTO [dbo].[AccountType] ([AccountTypeId],[AccountTypeName]) VALUES(1,N'管理者')
	INSERT INTO [dbo].[AccountType] ([AccountTypeId],[AccountTypeName]) VALUES(2,N'主機管理者')
	INSERT INTO [dbo].[AccountType] ([AccountTypeId],[AccountTypeName]) VALUES(3,N'下層單位')

END
GO

if( (Select COUNT([DeviceIdType]) FROM [dbo].[DeviceType]) = 0 )
BEGIN
	INSERT INTO [dbo].[DeviceType] ([DeviceIdType],[DeviceTypeName]) VALUES (0,N'未指定機器類型')
	INSERT INTO [dbo].[DeviceType] ([DeviceIdType],[DeviceTypeName]) VALUES (1,N'尋寶機')
	INSERT INTO [dbo].[DeviceType] ([DeviceIdType],[DeviceTypeName]) VALUES (2,N'兌幣機')
	INSERT INTO [dbo].[DeviceType] ([DeviceIdType],[DeviceTypeName]) VALUES (3,N'選物販賣機')
END
GO

if( (Select COUNT(LocationType) FROM [dbo].[StoreLocationType]) = 0 )
BEGIN
	INSERT INTO [dbo].[StoreLocationType] ([LocationType],[LocationTypeName]) VALUES (0,N'直營')
	INSERT INTO [dbo].[StoreLocationType] ([LocationType],[LocationTypeName]) VALUES (1,N'加盟')
	INSERT INTO [dbo].[StoreLocationType] ([LocationType],[LocationTypeName]) VALUES (2,N'結盟')
	INSERT INTO [dbo].[StoreLocationType] ([LocationType],[LocationTypeName]) VALUES (3,N'代管')
END
GO



if( (Select COUNT([AccountStatusId]) FROM [dbo].[AccountStatus]) = 0 )
BEGIN
	INSERT INTO [dbo].[AccountStatus] ([AccountStatusId],[AccountStatusName]) VALUES (1,'Pending')
	INSERT INTO [dbo].[AccountStatus] ([AccountStatusId],[AccountStatusName]) VALUES (2,'Open')
	INSERT INTO [dbo].[AccountStatus] ([AccountStatusId],[AccountStatusName]) VALUES (3,'Deny')
END
GO


if( (Select COUNT([UseStatusId]) FROM [dbo].[UseStatusType]) = 0 )
BEGIN
	INSERT INTO [dbo].[UseStatusType] ([UseStatusId],[UseStatusDescription]) VALUES (0,N'正常')
	INSERT INTO [dbo].[UseStatusType] ([UseStatusId],[UseStatusDescription]) VALUES (1,N'故障')
END
GO





