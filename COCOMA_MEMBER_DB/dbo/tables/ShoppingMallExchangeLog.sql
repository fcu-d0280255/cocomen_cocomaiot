CREATE TABLE [dbo].[ShoppingMallExchangeLog]
(
	[Id]  BIGINT  IDENTITY (1, 1) NOT NULL,
	[Account] NVARCHAR(50) NOT NULL,
	[PrizeId] BIGINT NOT NULL,
	[CoinCostAmount] BIGINT NOT NULL DEFAULT ((0)),
	[DepositCostAmount] BIGINT NOT NULL DEFAULT ((0)),
	[CreateDateTime] DATETIME NOT NULL DEFAULT (getdate()),
    CONSTRAINT [PK_dbo.ShoppingMallExchangeLog] PRIMARY KEY CLUSTERED ([Id] ASC)
)
