CREATE TABLE [dbo].[CoinWeightValue]
(
	[Id] INT NOT NULL PRIMARY KEY, 
    [PrizeId] INT NOT NULL, 
    [Value] INT NOT NULL, 
	[AttributeId]	INT NOT NULL DEFAULT 0,
    [CreateDateTime] DATETIME NOT NULL, 
    [UpdateDateTime] DATETIME NULL
)
