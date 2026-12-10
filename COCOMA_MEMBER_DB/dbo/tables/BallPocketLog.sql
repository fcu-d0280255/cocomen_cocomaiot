CREATE TABLE [dbo].[BallPocketLog] (
    [LogId]          BIGINT        IDENTITY (1, 1) NOT NULL,
    [MemberId]       BIGINT        NOT NULL,
    [BallNumber]     INT           NOT NULL,
    [IncreaseAmount] INT           NULL,
    [DecreaseAmount] INT           NULL,
    [TaskId]         NVARCHAR (50) NULL,
    [CreateDateTime] DATETIME      NOT NULL,
    [CoinCurrency] INT NULL, 
    CONSTRAINT [PK_BallPocketLog] PRIMARY KEY CLUSTERED ([LogId] DESC),
    CONSTRAINT [FK_BallPocketLog_MemberId] FOREIGN KEY ([MemberId]) REFERENCES [dbo].[Member] ([MemberId]) ON DELETE CASCADE
);


GO
EXEC sp_addextendedproperty @name = N'MS_Description',
    @value = N'球轉晶幣幣值',
    @level0type = N'SCHEMA',
    @level0name = N'dbo',
    @level1type = N'TABLE',
    @level1name = N'BallPocketLog',
    @level2type = N'COLUMN',
    @level2name = N'CoinCurrency'
GO
EXEC sp_addextendedproperty @name = N'MS_Description',
    @value = N'存CommTask的TaskId',
    @level0type = N'SCHEMA',
    @level0name = N'dbo',
    @level1type = N'TABLE',
    @level1name = N'BallPocketLog',
    @level2type = N'COLUMN',
    @level2name = N'TaskId'