CREATE TABLE [dbo].[APPVersion]
(
	[Id] INT NOT NULL PRIMARY KEY, 
    [OS] NVARCHAR(50) NOT NULL, 
    [VerCode] INT NOT NULL, 
    [VerName] NVARCHAR(50) NOT NULL, 
    [Description] NVARCHAR(500) NULL
)
