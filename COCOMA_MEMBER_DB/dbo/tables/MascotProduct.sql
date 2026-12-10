CREATE TABLE [dbo].[MascotProduct] (
    [ProductId]           UNIQUEIDENTIFIER NOT NULL,
    [Title]               NVARCHAR (800)   NOT NULL,
    [PhotoId]             UNIQUEIDENTIFIER NULL,
    [PocketAmount]        INT              CONSTRAINT [DF_MascotProduct_PocketAmount] DEFAULT ((1)) NOT NULL,
    [CreatedBy]           NVARCHAR (128)   NOT NULL,
    [CreatedDate]         DATETIME         NOT NULL,
    [UpdatedBy]           NVARCHAR (128)   NOT NULL,
    [UpdatedDate]         DATETIME         NOT NULL,
    [IsEnabled]           BIT              NOT NULL,
    [IsPublish]           BIT              NOT NULL,
    [GooglePlayProductId] NVARCHAR (400)   NOT NULL,
    [AppStoreProductId]   NVARCHAR (400)   NOT NULL,
    CONSTRAINT [PK_MascotProduct] PRIMARY KEY CLUSTERED ([ProductId] ASC),
    CONSTRAINT [FK_MascotProduct_MascotPhoto] FOREIGN KEY ([PhotoId]) REFERENCES [dbo].[MascotPhoto] ([PhotoId])
);






GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'AppStore商品編號', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'MascotProduct', @level2type = N'COLUMN', @level2name = N'AppStoreProductId';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'GooglePlayStore商品編號', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'MascotProduct', @level2type = N'COLUMN', @level2name = N'GooglePlayProductId';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'是否上架', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'MascotProduct', @level2type = N'COLUMN', @level2name = N'IsPublish';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'是否顯示', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'MascotProduct', @level2type = N'COLUMN', @level2name = N'IsEnabled';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'修改時間', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'MascotProduct', @level2type = N'COLUMN', @level2name = N'UpdatedDate';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'修改者', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'MascotProduct', @level2type = N'COLUMN', @level2name = N'UpdatedBy';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'建立時間', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'MascotProduct', @level2type = N'COLUMN', @level2name = N'CreatedDate';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'建立者', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'MascotProduct', @level2type = N'COLUMN', @level2name = N'CreatedBy';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'次數量', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'MascotProduct', @level2type = N'COLUMN', @level2name = N'PocketAmount';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'代表圖', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'MascotProduct', @level2type = N'COLUMN', @level2name = N'PhotoId';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'標題', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'MascotProduct', @level2type = N'COLUMN', @level2name = N'Title';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'商品編號', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'MascotProduct', @level2type = N'COLUMN', @level2name = N'ProductId';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'吉祥物內購項目', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'MascotProduct';

