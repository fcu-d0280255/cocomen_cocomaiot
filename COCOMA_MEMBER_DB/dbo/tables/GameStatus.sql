CREATE TABLE [dbo].[GameStatus]
(
	[Id]    INT           NOT NULL,
	[Name]  NVARCHAR (50) NOT NULL,

    CONSTRAINT [PK_GameStatus] PRIMARY KEY CLUSTERED ([Id] ASC)

)
