CREATE TABLE [dbo].[FourStarSubject]
(
	[Id]			  BIGINT IDENTITY (1, 1)	NOT NULL PRIMARY KEY,	
	[GUID]			  UNIQUEIDENTIFIER			NOT NULL, 
	[Value]			  VARCHAR(20)			    NULL,
	[CreateDateTime]  DATETIME					NOT NULL,
	[Active]		  BIT						NOT NULL,
)
