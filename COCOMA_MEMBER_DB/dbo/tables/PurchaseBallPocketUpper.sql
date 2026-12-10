CREATE TABLE [dbo].[PurchaseBallPocketUpper]
(
	[Id]	BIGINT  IDENTITY (1, 1) NOT NULL, 
    [CoinCost] INT NOT NULL,
	CONSTRAINT [PK_dbo.PurchaseBallPocketUpper] PRIMARY KEY CLUSTERED ([Id] ASC)
)
