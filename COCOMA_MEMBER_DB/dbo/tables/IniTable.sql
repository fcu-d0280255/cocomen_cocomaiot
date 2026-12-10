CREATE TABLE [dbo].[IniTable]
(
	[Id]			INT						 NOT NULL,
	[Amount]        INT						 NOT NULL,
	[Memo]          NVARCHAR (50)			 NULL,
	
	CONSTRAINT [PK_IniTable] PRIMARY KEY CLUSTERED ([Id] ASC)
)
