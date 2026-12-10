CREATE TABLE [dbo].[MemberPocketLog] (
    [LogId]          BIGINT        IDENTITY (1, 1) NOT NULL,
    [PocketId]       BIGINT        NOT NULL,
    [MemberId]       BIGINT        NOT NULL,
    [IncreaseAmount] INT           NULL,
    [DecreaseAmount] INT           NULL,
    [TransactionId]  INT           NULL,
    [Memo]           NVARCHAR (20) NULL,
    [CreateDateTime] DATETIME      NOT NULL,
    CONSTRAINT [PK_MemberPocketLog] PRIMARY KEY CLUSTERED ([LogId] DESC),
    CONSTRAINT [FK_MemberPocketLog_MemberId] FOREIGN KEY ([MemberId]) REFERENCES [dbo].[Member] ([MemberId]) ON DELETE CASCADE,
    CONSTRAINT [FK_MemberPocketLog_TransactionId] FOREIGN KEY ([TransactionId]) REFERENCES [dbo].[Transaction] ([TransactionId]) ON DELETE CASCADE
);






GO
EXEC sp_addextendedproperty @name = N'MS_Description',
    @value = N'晶幣次數獲取方式或移轉等狀態紀錄Id',
    @level0type = N'SCHEMA',
    @level0name = N'dbo',
    @level1type = N'TABLE',
    @level1name = N'MemberPocketLog',
    @level2type = N'COLUMN',
    @level2name = N'TransactionId'