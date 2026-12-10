CREATE TABLE [dbo].[SharedRewardRecord]
(
	[Id] BIGINT NOT NULL PRIMARY KEY 		IDENTITY (1, 1) , 
	[OrderId] BIGINT NOT NULL,
	[OrderNo] NVARCHAR(20) NOT NULL, 
	[OrderAmount] INT NOT NULL, 
    [ClientId] BIGINT NOT NULL, 
    [Amount] INT NOT NULL, 
    [SharedRewardStatusId] INT NOT NULL, 
    [DealerClientId] BIGINT NULL, 
	[CreateDateTime] DATETIME NOT NULL, 
    [UpdateDateTime] DATETIME NOT NULL, 
    [OrderInterval] VARCHAR(20) NULL, 
    CONSTRAINT [FK_SharedRewardRecord_Order] FOREIGN KEY ([OrderId]) REFERENCES [dbo].[Order] ([Id]),
    CONSTRAINT [FK_SharedRewardRecord_Client] FOREIGN KEY ([ClientId]) REFERENCES [dbo].[Client] ([ClientId]),
    CONSTRAINT [FK_SharedRewardRecord_SharedRewardStatus] FOREIGN KEY ([SharedRewardStatusId]) REFERENCES [dbo].[SharedRewardStatus] ([Id]),
    CONSTRAINT [FK_SharedRewardRecord_DealerClient] FOREIGN KEY ([DealerClientId]) REFERENCES [dbo].[Client] ([ClientId]),
)

GO
EXEC sp_addextendedproperty @name = N'MS_Description',
    @value = N'訂單編號',
    @level0type = N'SCHEMA',
    @level0name = N'dbo',
    @level1type = N'TABLE',
    @level1name = N'SharedRewardRecord',
    @level2type = N'COLUMN',
    @level2name = N'OrderNo'
GO
EXEC sp_addextendedproperty @name = N'MS_Description',
    @value = N'訂單金額',
    @level0type = N'SCHEMA',
    @level0name = N'dbo',
    @level1type = N'TABLE',
    @level1name = N'SharedRewardRecord',
    @level2type = N'COLUMN',
    @level2name = N'OrderAmount'
GO
EXEC sp_addextendedproperty @name = N'MS_Description',
    @value = N'經銷商編號',
    @level0type = N'SCHEMA',
    @level0name = N'dbo',
    @level1type = N'TABLE',
    @level1name = N'SharedRewardRecord',
    @level2type = N'COLUMN',
    @level2name = N'ClientId'
GO
EXEC sp_addextendedproperty @name = N'MS_Description',
    @value = N'經銷商金額',
    @level0type = N'SCHEMA',
    @level0name = N'dbo',
    @level1type = N'TABLE',
    @level1name = N'SharedRewardRecord',
    @level2type = N'COLUMN',
    @level2name = N'Amount'
GO
EXEC sp_addextendedproperty @name = N'MS_Description',
    @value = N'分潤狀態',
    @level0type = N'SCHEMA',
    @level0name = N'dbo',
    @level1type = N'TABLE',
    @level1name = N'SharedRewardRecord',
    @level2type = N'COLUMN',
    @level2name = N'SharedRewardStatusId'
GO
EXEC sp_addextendedproperty @name = N'MS_Description',
    @value = N'服務經銷商',
    @level0type = N'SCHEMA',
    @level0name = N'dbo',
    @level1type = N'TABLE',
    @level1name = N'SharedRewardRecord',
    @level2type = N'COLUMN',
    @level2name = N'DealerClientId'
GO
EXEC sp_addextendedproperty @name = N'MS_Description',
    @value = N'時間區間',
    @level0type = N'SCHEMA',
    @level0name = N'dbo',
    @level1type = N'TABLE',
    @level1name = N'SharedRewardRecord',
    @level2type = N'COLUMN',
    @level2name = N'OrderInterval'