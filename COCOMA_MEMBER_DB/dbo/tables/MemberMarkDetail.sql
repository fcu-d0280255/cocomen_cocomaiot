CREATE TABLE [dbo].[MemberMarkDetail]
(
	[MemberId] BIGINT NOT NULL PRIMARY KEY, 
	[Status] INT CONSTRAINT [DF_MemberMarkDetail_MemberMarkStatus] NOT NULL DEFAULT ((0)),
    [Memo] NVARCHAR(MAX) NULL, 

	[BallAcc] INT NOT NULL DEFAULT ((0)), 
    [PurchaseBallPocketAmount] INT NOT NULL DEFAULT ((0)), 
    [PrizeBagRemind] BIT NOT NULL DEFAULT ((0)), 
	[BallBagRemind] BIT NOT NULL DEFAULT ((0)), 
    [DepositRecordRemind] BIT NOT NULL DEFAULT ((0)), 
    [FourStarRemind] BIT NOT NULL DEFAULT ((0)), 
    [BingoRemind] BIT NOT NULL DEFAULT ((0)), 
    CONSTRAINT [FK_MemberMarkDetail_Member] FOREIGN KEY ([MemberId]) REFERENCES [dbo].[Member] ([MemberId]),
	CONSTRAINT [FK_MemberMarkDetail_MemberMarkStatus] FOREIGN KEY ([Status]) REFERENCES [dbo].[MemberMarkStatus] ([Id])
    
)

GO
EXEC sp_addextendedproperty @name = N'MS_Description',
    @value = N'使用者標記狀態',
    @level0type = N'SCHEMA',
    @level0name = N'dbo',
    @level1type = N'TABLE',
    @level1name = N'MemberMarkDetail',
    @level2type = N'COLUMN',
    @level2name = N'Status'
GO
EXEC sp_addextendedproperty @name = N'MS_Description',
    @value = N'刪除探吉球累積',
    @level0type = N'SCHEMA',
    @level0name = N'dbo',
    @level1type = N'TABLE',
    @level1name = N'MemberMarkDetail',
    @level2type = N'COLUMN',
    @level2name = 'BallAcc'
GO
EXEC sp_addextendedproperty @name = N'MS_Description',
    @value = N'購買包包格數量',
    @level0type = N'SCHEMA',
    @level0name = N'dbo',
    @level1type = N'TABLE',
    @level1name = N'MemberMarkDetail',
    @level2type = N'COLUMN',
    @level2name = N'PurchaseBallPocketAmount'
GO
