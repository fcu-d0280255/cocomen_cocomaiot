CREATE TABLE [dbo].[SharedRewardFileLog]
(
	[Id] INT NOT NULL PRIMARY KEY IDENTITY(1,1), 
    [FileName] NVARCHAR(50) NOT NULL, 
    [ValidFileString] NVARCHAR(50) NOT NULL, 
	[Memo] NVARCHAR(50) NULL, 
    [CreateDateTime] DATETIME NOT NULL
)
