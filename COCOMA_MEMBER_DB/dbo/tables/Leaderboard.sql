CREATE TABLE [dbo].[Leaderboard]
(
	[Id]  BIGINT    IDENTITY(1,1) NOT NULL PRIMARY KEY, 
	[Type] INT NOT NULL, 
	[Periods] NVARCHAR(50) NOT NULL,
	[Ranking] INT NOT NULL,
    [Account] NVARCHAR(50) NOT NULL, 
	[Value] NVARCHAR(50) NOT NULL, 
	[Process] NVARCHAR(50) NULL, 
    [CreateDateTime] DATETIME NOT NULL
	CONSTRAINT [FK_Leaderboard_Type] FOREIGN KEY ([Type]) REFERENCES [dbo].[LeaderboardType] ([Id])
)
