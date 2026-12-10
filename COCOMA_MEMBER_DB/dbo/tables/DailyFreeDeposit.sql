CREATE TABLE [dbo].[DailyFreeDeposit]
(
	[Id] BIGINT IDENTITY (1, 1) NOT NULL, 
    [PocketId] BIGINT NOT NULL, 
    [Amount] INT NULL, 
    [CreateDateTime] DATETIME NULL,
	CONSTRAINT [PK_dbo.DailyFreeDeposit] PRIMARY KEY CLUSTERED ([Id] ASC),
	CONSTRAINT [FK_DailyFreeDeposit_MemberPocket] FOREIGN KEY ([PocketId]) REFERENCES [dbo].[MemberPocket] ([PocketId])
)

GO
EXEC sp_addextendedproperty @name = N'MS_Description',
    @value = N'領次數量',
    @level0type = N'SCHEMA',
    @level0name = N'dbo',
    @level1type = N'TABLE',
    @level1name = N'DailyFreeDeposit',
    @level2type = N'COLUMN',
    @level2name = N'Amount'