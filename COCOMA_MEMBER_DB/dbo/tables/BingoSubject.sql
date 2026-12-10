CREATE TABLE [dbo].[BingoSubject]
(
	[Id]	         BIGINT IDENTITY (1, 1) NOT NULL,
    [GUID]			 UNIQUEIDENTIFIER NOT NULL, 
    [Value]          VARCHAR(100) NOT NULL, 
	[Active]	     BIT NULL, 
    [CreateDateTime] DATETIME NOT NULL,
	CONSTRAINT [PK_BingoSubject] PRIMARY KEY CLUSTERED ([Id] ASC),
)
