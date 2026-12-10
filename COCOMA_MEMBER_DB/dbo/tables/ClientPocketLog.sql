CREATE TABLE [dbo].[ClientPocketLog] (
    [LogId]          BIGINT        IDENTITY (1, 1) NOT NULL,
    [PocketId]       BIGINT        NOT NULL,
    [ClientId]       BIGINT        NOT NULL,
    [IncreaseAmount] INT           NULL,
    [DecreaseAmount] INT           NULL,
    [TransactionId]  INT           NULL,
    [Memo]           NVARCHAR (20) NULL,
    [CreateDateTime] DATETIME      NOT NULL,
    CONSTRAINT [PK_ClientPocketLog] PRIMARY KEY CLUSTERED ([LogId] DESC),
    CONSTRAINT [FK_ClientPocketLog_ClientId] FOREIGN KEY ([ClientId]) REFERENCES [dbo].[Client] ([ClientId]) ON DELETE CASCADE,
    CONSTRAINT [FK_ClientPocketLog_TransactionId] FOREIGN KEY ([TransactionId]) REFERENCES [dbo].[Transaction] ([TransactionId]) ON DELETE CASCADE
);





