CREATE TABLE [dbo].[NewsTicker]
(
	[Id] BIGINT NOT NULL  IDENTITY(1,1) PRIMARY KEY,
	[Title]				NVARCHAR(50)		 NOT NULL,
	[Content]		    NVARCHAR(100)		 NULL,
	[CreateDateTime]    DATETIME			 NOT NULL, 
    [DueDateTime] DATETIME NOT NULL, 
    [Type] INT NOT NULL DEFAULT 0
)
