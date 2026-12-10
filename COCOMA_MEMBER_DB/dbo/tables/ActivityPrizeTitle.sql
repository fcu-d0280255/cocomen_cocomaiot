CREATE TABLE [dbo].[ActivityPrizeTitle]
(
	[Id] INT  IDENTITY(1,1) NOT NULL PRIMARY KEY, 
	[GUID]   UNIQUEIDENTIFIER NOT NULL,
	[Attribute] INT NOT NULL DEFAULT 0,
    [Title] NVARCHAR(50) NOT NULL,
	[StartDateTime] DATETIME NOT NULL, 
    [DueDateTime] DATETIME NOT NULL,
	CONSTRAINT [FK_ActivityPrizeTitle_Attribute] FOREIGN KEY ([Attribute]) REFERENCES [dbo].[ActivityPrizeAttribute] ([Id]),

)
