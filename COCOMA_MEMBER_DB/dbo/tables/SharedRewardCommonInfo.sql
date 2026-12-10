CREATE TABLE [dbo].[SharedRewardCommonInfo]
(
	[Id] INT NOT NULL PRIMARY KEY, 
    [BankAccount] VARCHAR(16) NOT NULL, 
    [CompanyNo] VARCHAR(4) NOT NULL, 
    [IDN] VARCHAR(16) NOT NULL, 
    [Name] NVARCHAR(64) NOT NULL
)

GO
EXEC sp_addextendedproperty @name = N'MS_Description',
    @value = N'台中銀行帳號',
    @level0type = N'SCHEMA',
    @level0name = N'dbo',
    @level1type = N'TABLE',
    @level1name = N'SharedRewardCommonInfo',
    @level2type = N'COLUMN',
    @level2name = N'BankAccount'
GO
EXEC sp_addextendedproperty @name = N'MS_Description',
    @value = N'企業編號(台中銀行編定賦予)',
    @level0type = N'SCHEMA',
    @level0name = N'dbo',
    @level1type = N'TABLE',
    @level1name = N'SharedRewardCommonInfo',
    @level2type = N'COLUMN',
    @level2name = N'CompanyNo'
GO
EXEC sp_addextendedproperty @name = N'MS_Description',
    @value = N'統編或身份證',
    @level0type = N'SCHEMA',
    @level0name = N'dbo',
    @level1type = N'TABLE',
    @level1name = N'SharedRewardCommonInfo',
    @level2type = N'COLUMN',
    @level2name = N'IDN'
GO
EXEC sp_addextendedproperty @name = N'MS_Description',
    @value = N'匯款人名稱',
    @level0type = N'SCHEMA',
    @level0name = N'dbo',
    @level1type = N'TABLE',
    @level1name = N'SharedRewardCommonInfo',
    @level2type = N'COLUMN',
    @level2name = N'Name'