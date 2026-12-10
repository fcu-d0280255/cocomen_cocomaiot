CREATE TABLE [dbo].[ClientPocket] (
    [PocketId]       BIGINT   IDENTITY (1, 1) NOT NULL,
    [ClientId]       BIGINT   NOT NULL,
    [CurrencyId]     INT      NOT NULL,
    [Amount]         INT	  NOT NULL,
    [CreateDateTime] DATETIME NOT NULL,
    [UpdateDateTime] DATETIME NULL,

    CONSTRAINT [PK_ClientPocket] PRIMARY KEY CLUSTERED ([PocketId] ASC),
    CONSTRAINT [FK_ClientPocket_ClientId] FOREIGN KEY ([ClientId]) REFERENCES [dbo].[Client] ([ClientId]) ON DELETE CASCADE,
    CONSTRAINT [FK_ClientPocket_CurrencyId] FOREIGN KEY ([CurrencyId]) REFERENCES [dbo].[Currency] ([CurrencyId]) ON DELETE CASCADE
);



