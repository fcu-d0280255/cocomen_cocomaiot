CREATE TABLE [dbo].[ActivityPrizeRule]
(
	[Id] INT  IDENTITY(1,1) NOT NULL PRIMARY KEY, 
	[TitleId] INT NOT NULL,
    [ActivityPrizeId] BIGINT NOT NULL, 
    [Count] INT NOT NULL, 
    CONSTRAINT [FK_ActivityPrizeRule_TitleId] FOREIGN KEY ([TitleId]) REFERENCES [dbo].[ActivityPrizeTitle] ([Id]),
	CONSTRAINT [FK_ActivityPrizeRule_ActivityPrizeId] FOREIGN KEY ([ActivityPrizeId]) REFERENCES [dbo].[ActivityPrize] ([Id])
)
