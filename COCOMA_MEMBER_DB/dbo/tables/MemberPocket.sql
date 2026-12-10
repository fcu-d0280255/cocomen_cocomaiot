CREATE TABLE [dbo].[MemberPocket] (
    [PocketId]       BIGINT   IDENTITY (1, 1) NOT NULL,
    [MemberId]       BIGINT   NOT NULL,
    [CurrencyId]     INT      NOT NULL,
    [Amount]         INT      NOT NULL,
    [CreateDateTime] DATETIME NOT NULL,
    [UpdateDateTime] DATETIME NULL,
    CONSTRAINT [PK_MemberPocket] PRIMARY KEY CLUSTERED ([PocketId] ASC),
    CONSTRAINT [FK_MemberPocket_CurrencyId] FOREIGN KEY ([CurrencyId]) REFERENCES [dbo].[Currency] ([CurrencyId]) ON DELETE CASCADE,
    CONSTRAINT [FK_MemberPocket_MemberId] FOREIGN KEY ([MemberId]) REFERENCES [dbo].[Member] ([MemberId]) ON DELETE CASCADE
);








GO
CREATE UNIQUE NONCLUSTERED INDEX [UX_Member_Currency]
    ON [dbo].[MemberPocket]([MemberId] ASC, [CurrencyId] ASC);


GO
EXEC sp_addextendedproperty @name = N'MS_Description',
    @value = N'1系統贈送2購買取得3晶幣4內購取得',
    @level0type = N'SCHEMA',
    @level0name = N'dbo',
    @level1type = N'TABLE',
    @level1name = N'MemberPocket',
    @level2type = N'COLUMN',
    @level2name = N'CurrencyId'
GO
EXEC sp_addextendedproperty @name = N'MS_Description',
    @value = N'貨幣口袋',
    @level0type = N'SCHEMA',
    @level0name = N'dbo',
    @level1type = N'TABLE',
    @level1name = N'MemberPocket',
    @level2type = N'COLUMN',
    @level2name = N'PocketId'