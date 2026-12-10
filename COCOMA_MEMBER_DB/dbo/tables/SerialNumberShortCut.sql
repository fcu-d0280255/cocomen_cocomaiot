CREATE TABLE [dbo].[SerialNumberShortCut]
(
	[Id] BIGINT IDENTITY (1, 1) NOT NULL, 
	[PrizeGuid] UNIQUEIDENTIFIER NOT NULL, 
    [IosShortCut] NCHAR(100) NULL, 
    [AndroidShortCut] NCHAR(100) NULL, 
    [CreateDateTime] DATETIME NOT NULL, 
    CONSTRAINT [PK_dbo.SerialNumberShortCut] PRIMARY KEY CLUSTERED ([Id] ASC)
)
