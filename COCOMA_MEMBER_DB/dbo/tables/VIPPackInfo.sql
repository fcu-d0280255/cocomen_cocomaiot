CREATE TABLE [dbo].[VIPPackInfo]
(
	[Id] BIGINT IDENTITY (1, 1) NOT NULL , 
    [ProductId] UNIQUEIDENTIFIER NOT NULL, 
    [StoreProductId] NVARCHAR(400) NOT NULL, 
    [Level] INT NOT NULL DEFAULT ((0)),
	CONSTRAINT [PK_dbo.VIPPackInfo] PRIMARY KEY CLUSTERED ([Id] ASC)

)

GO
EXEC sp_addextendedproperty @name = N'MS_Description',
    @value = N'禮包Guid',
    @level0type = N'SCHEMA',
    @level0name = N'dbo',
    @level1type = N'TABLE',
    @level1name = N'VIPPackInfo',
    @level2type = N'COLUMN',
    @level2name = N'ProductId'
GO
EXEC sp_addextendedproperty @name = N'MS_Description',
    @value = N'禮包商店StringId',
    @level0type = N'SCHEMA',
    @level0name = N'dbo',
    @level1type = N'TABLE',
    @level1name = N'VIPPackInfo',
    @level2type = N'COLUMN',
    @level2name = N'StoreProductId'
GO
EXEC sp_addextendedproperty @name = N'MS_Description',
    @value = N'VIP等級',
    @level0type = N'SCHEMA',
    @level0name = N'dbo',
    @level1type = N'TABLE',
    @level1name = N'VIPPackInfo',
    @level2type = N'COLUMN',
    @level2name = N'Level'