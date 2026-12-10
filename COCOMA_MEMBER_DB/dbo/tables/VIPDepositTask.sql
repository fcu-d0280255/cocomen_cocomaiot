CREATE TABLE [dbo].[VIPDepositTask]
(
	[Id] UNIQUEIDENTIFIER NOT NULL , 
	[TaskGuid] UNIQUEIDENTIFIER NOT NULL, 
    [Account] NVARCHAR(50) NOT NULL, 
    [ProductId] UNIQUEIDENTIFIER NOT NULL, 
    [Deposit] INT NOT NULL DEFAULT ((0)), 
    [Status] BIT NOT NULL DEFAULT ((0)),
	[MackUpStatus] BIT NOT NULL DEFAULT ((0)),
    [CreateDateTime] DATETIME NOT NULL, 
    [UpdateDateTime] DATETIME NOT NULL, 
    [AvailableDateTime] DATETIME NOT NULL, 
    CONSTRAINT [PK_dbo.VIPDepositTask] PRIMARY KEY CLUSTERED ([Id] ASC)
)

GO
EXEC sp_addextendedproperty @name = N'MS_Description',
    @value = N'任務辨識',
    @level0type = N'SCHEMA',
    @level0name = N'dbo',
    @level1type = N'TABLE',
    @level1name = N'VIPDepositTask',
    @level2type = N'COLUMN',
    @level2name = N'TaskGuid'
GO
EXEC sp_addextendedproperty @name = N'MS_Description',
    @value = N'帳號',
    @level0type = N'SCHEMA',
    @level0name = N'dbo',
    @level1type = N'TABLE',
    @level1name = N'VIPDepositTask',
    @level2type = N'COLUMN',
    @level2name = N'Account'
GO
EXEC sp_addextendedproperty @name = N'MS_Description',
    @value = N'禮包Guid',
    @level0type = N'SCHEMA',
    @level0name = N'dbo',
    @level1type = N'TABLE',
    @level1name = N'VIPDepositTask',
    @level2type = N'COLUMN',
    @level2name = N'ProductId'
GO
EXEC sp_addextendedproperty @name = N'MS_Description',
    @value = N'點數',
    @level0type = N'SCHEMA',
    @level0name = N'dbo',
    @level1type = N'TABLE',
    @level1name = N'VIPDepositTask',
    @level2type = N'COLUMN',
    @level2name = N'Deposit'
GO
EXEC sp_addextendedproperty @name = N'MS_Description',
    @value = N'領取狀態',
    @level0type = N'SCHEMA',
    @level0name = N'dbo',
    @level1type = N'TABLE',
    @level1name = N'VIPDepositTask',
    @level2type = N'COLUMN',
    @level2name = N'Status'
GO
EXEC sp_addextendedproperty @name = N'MS_Description',
    @value = N'創建時間',
    @level0type = N'SCHEMA',
    @level0name = N'dbo',
    @level1type = N'TABLE',
    @level1name = N'VIPDepositTask',
    @level2type = N'COLUMN',
    @level2name = N'CreateDateTime'
GO
EXEC sp_addextendedproperty @name = N'MS_Description',
    @value = N'領取時間',
    @level0type = N'SCHEMA',
    @level0name = N'dbo',
    @level1type = N'TABLE',
    @level1name = N'VIPDepositTask',
    @level2type = N'COLUMN',
    @level2name = N'UpdateDateTime'
GO
EXEC sp_addextendedproperty @name = N'MS_Description',
    @value = N'可領取時間',
    @level0type = N'SCHEMA',
    @level0name = N'dbo',
    @level1type = N'TABLE',
    @level1name = N'VIPDepositTask',
    @level2type = N'COLUMN',
    @level2name = N'AvailableDateTime'
GO
EXEC sp_addextendedproperty @name = N'MS_Description',
    @value = N'補領狀態',
    @level0type = N'SCHEMA',
    @level0name = N'dbo',
    @level1type = N'TABLE',
    @level1name = N'VIPDepositTask',
    @level2type = N'COLUMN',
    @level2name = N'MackUpStatus'