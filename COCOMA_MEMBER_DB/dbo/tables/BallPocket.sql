CREATE TABLE [dbo].[BallPocket]
(
	[PocketId]		  BIGINT IDENTITY(1,1)  NOT NULL,
	[MemberId] BIGINT  NOT NULL,
	[Ball_Id] BIGINT  NOT NULL,
	[Amount] int NOT NULL,
	[CreateDateTime]  DATETIME      NOT NULL,
    [UpdateDateTime]  DATETIME      NULL,
	CONSTRAINT [PK_BallPocket] PRIMARY KEY CLUSTERED ([PocketId] ASC),
	CONSTRAINT [FK_BallPocket_MemberId] FOREIGN KEY ([MemberId]) REFERENCES [dbo].[Member] ([MemberId]) ON DELETE Cascade,
	CONSTRAINT [FK_BallPocket_Ball_Id] FOREIGN KEY ([Ball_Id]) REFERENCES [dbo].[Ball] ([Id]) 
)



