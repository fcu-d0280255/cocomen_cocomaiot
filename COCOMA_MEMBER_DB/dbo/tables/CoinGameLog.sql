CREATE TABLE [dbo].[CoinGameLog]
(
	[Id] BIGINT IDENTITY (1, 1) NOT NULL , 
    [Account] NVARCHAR(50) NOT NULL, 
    [PrizeName] NVARCHAR(50) NULL, 
    [IsBig] BIT NULL, 
    [CoinPacket] INT NULL, 
    [CreateDateTime] DATETIME NULL DEFAULT (getdate()),
	[AwardRecordGuid] UNIQUEIDENTIFIER NULL, 
    CONSTRAINT [PK_dbo.CoinGameLog] PRIMARY KEY CLUSTERED ([Id] ASC)
)
