CREATE TABLE [dbo].[ActivityPrize]
(
	[Id]                BIGINT    IDENTITY(1,1)  NOT NULL PRIMARY KEY,
	[GUID]				uniqueidentifier         NOT NULL, 
    [Type] INT NOT NULL, 
    [CurrencyId] INT NULL, 
	[PrizeGUID] UNIQUEIDENTIFIER NULL,
    [Amount] INT NOT NULL DEFAULT 1, 
    [CreateDateTime] DATETIME NOT NULL, 
    [UpdateDateTime] DATETIME NULL,
    CONSTRAINT [FK_ActivityPrize_Type] FOREIGN KEY ([Type]) REFERENCES [dbo].[ActivityPrizeType] ([Id])
  
)
