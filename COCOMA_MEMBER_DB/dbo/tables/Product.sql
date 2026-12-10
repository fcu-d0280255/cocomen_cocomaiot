CREATE TABLE [dbo].[Product]
(
	[Id] INT     IDENTITY (1, 1) NOT NULL PRIMARY KEY, 
    [Name] NVARCHAR(30) NOT NULL, 
    [Amount] INT NOT NULL, 
    [PocketPoint] INT NOT NULL, 
    [CreateDateTime] DATETIME NOT NULL, 
    [UpdateDateTime] DATETIME NOT NULL, 
    [ExpireDateTime] DATETIME NULL, 
    [DeleteFlag] BIT NOT NULL
)
