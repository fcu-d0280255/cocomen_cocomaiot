CREATE TABLE [dbo].[RecycleRecordLog]
(
	[Id] BIGINT IDENTITY (1, 1) NOT NULL,
	 [Guid] UNIQUEIDENTIFIER NOT NULL, 
    [Account] NVARCHAR(50) NOT NULL, 
    [RecycleDeposit] INT NULL, 
    [RecycleCoin] INT NULL, 
    [RecycleStatus] INT NULL, 
    [CreateDateTime] DATETIME NULL, 
    CONSTRAINT [PK_dbo.RecycleRecordLog] PRIMARY KEY CLUSTERED ([Id] ASC)
)
