CREATE TABLE [dbo].[ClientCategoryMeta]
(
	[CategoryId] INT NOT NULL,
	[ClientId] BIGINT NOT NULL
	CONSTRAINT [PK_ClientCategoryMeta] PRIMARY KEY CLUSTERED ([CategoryId] ASC, [ClientId] ASC),
    CONSTRAINT [FK_ClientCategoryMeta_Client] FOREIGN KEY ([ClientId]) REFERENCES [dbo].[Client] ([ClientId]) ON DELETE CASCADE,
    CONSTRAINT [FK_ClientCategoryMeta_Category] FOREIGN KEY ([CategoryId]) REFERENCES [dbo].[ClientCategory] ([Id]) ON DELETE CASCADE
)
