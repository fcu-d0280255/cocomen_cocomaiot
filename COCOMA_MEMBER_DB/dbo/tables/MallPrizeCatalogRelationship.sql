CREATE TABLE [dbo].[MallPrizeCatalogRelationship] (
    [CatalogId] VARCHAR (36) NOT NULL,
    [PrizeId]   BIGINT       NOT NULL,
    CONSTRAINT [PK_MallPrizeCatalogRelationship] PRIMARY KEY CLUSTERED ([CatalogId] ASC, [PrizeId] ASC),
    CONSTRAINT [FK_MallPrizeCatalogRelationship_MallCatalog] FOREIGN KEY ([CatalogId]) REFERENCES [dbo].[MallCatalog] ([Id]),
    CONSTRAINT [FK_MallPrizeCatalogRelationship_MallPrizeExtension] FOREIGN KEY ([PrizeId]) REFERENCES [dbo].[MallPrizeExtension] ([Id])
);





