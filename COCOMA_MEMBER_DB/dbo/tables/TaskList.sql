CREATE TABLE [dbo].[TaskList]
(
	[Id] BIGINT IDENTITY(1,1) NOT NULL PRIMARY KEY, 
    [GUID] UNIQUEIDENTIFIER NOT NULL, 
    [Title] NVARCHAR(50) NOT NULL, 
    [Content] NVARCHAR(300) NULL, 
    [ActivityPrizeId] BIGINT NOT NULL, 
    [Type] INT NOT NULL, 
    [Count] INT NOT NULL,
	CONSTRAINT [FK_TaskList_ActivityPrizeId] FOREIGN KEY ([ActivityPrizeId]) REFERENCES [dbo].[ActivityPrize] ([Id]),
	CONSTRAINT [FK_TaskList_Type] FOREIGN KEY ([Type]) REFERENCES [dbo].[TaskType] ([Id])
)
