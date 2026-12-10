CREATE TABLE [dbo].[News]
(
	[Id]				BIGINT IDENTITY(1,1) NOT NULL,
	[Title]				NVARCHAR(50)		 NOT NULL,
	[Content]		    NVARCHAR(MAX)		 NULL,
	[Url]				NVARCHAR(MAX)		 NULL,
	[Creator]           NVARCHAR (50)		 NOT NULL,
    [CreateDateTime]    DATETIME			 NOT NULL,
    [Updator]           NVARCHAR (50)		 NULL,
    [UpdateDateTime]    DATETIME			 NULL,

	CONSTRAINT [PK_News] PRIMARY KEY CLUSTERED ([Id] ASC)
)
