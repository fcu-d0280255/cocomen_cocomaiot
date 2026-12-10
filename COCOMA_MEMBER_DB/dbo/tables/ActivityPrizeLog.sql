CREATE TABLE [dbo].[ActivityPrizeLog]
(
	[LogId] NVARCHAR(50) NOT NULL PRIMARY KEY, 
    [Account] NVARCHAR(50) NOT NULL, 
	[TitleId] INT NOT NULL,
    [ActivityPrizeId] BIGINT	 NOT NULL,
	[CreateDateTime] DATETIME NOT NULL, 
    [Memo] NVARCHAR(50) NULL
)
