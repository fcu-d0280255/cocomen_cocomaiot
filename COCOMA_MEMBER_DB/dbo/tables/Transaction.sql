CREATE TABLE [dbo].[Transaction] (
    [TransactionId] INT           NOT NULL,
    [Type]          NVARCHAR (50) NOT NULL,
    [CurrencyId]    INT           NOT NULL,
    CONSTRAINT [PK_Transaction] PRIMARY KEY CLUSTERED ([TransactionId] ASC),
    CONSTRAINT [FK_Transaction_CurrencyId] FOREIGN KEY ([CurrencyId]) REFERENCES [dbo].[Currency] ([CurrencyId]) ON DELETE CASCADE,
    CONSTRAINT [Transaction_Description_Unique] UNIQUE NONCLUSTERED ([Type] ASC)
);




GO
EXEC sp_addextendedproperty @name = N'MS_Description',
    @value = N'晶幣次數獲取方式或移轉等狀態紀錄',
    @level0type = N'SCHEMA',
    @level0name = N'dbo',
    @level1type = N'TABLE',
    @level1name = N'Transaction',
    @level2type = N'COLUMN',
    @level2name = N'TransactionId'
GO
EXEC sp_addextendedproperty @name = N'MS_Description',
    @value = N'name',
    @level0type = N'SCHEMA',
    @level0name = N'dbo',
    @level1type = N'TABLE',
    @level1name = N'Transaction',
    @level2type = N'COLUMN',
    @level2name = N'Type'
GO
EXEC sp_addextendedproperty @name = N'MS_Description',
    @value = N'1系統贈送2購買取得3晶幣4內購取得',
    @level0type = N'SCHEMA',
    @level0name = N'dbo',
    @level1type = N'TABLE',
    @level1name = N'Transaction',
    @level2type = N'COLUMN',
    @level2name = N'CurrencyId'