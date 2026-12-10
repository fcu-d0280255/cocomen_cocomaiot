CREATE TABLE [dbo].[MallCatalog] (
    [Id]        VARCHAR (36)   NOT NULL,
    [ParentId]  VARCHAR (36)   NULL,
    [Name]      NVARCHAR (50)  NULL,
    [IdCache]   NVARCHAR (MAX) NULL,
    [NameCache] NVARCHAR (MAX) NULL,
    CONSTRAINT [PK_MallCatalog] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_MallCatalog_MallCatalog] FOREIGN KEY ([ParentId]) REFERENCES [dbo].[MallCatalog] ([Id])
);

