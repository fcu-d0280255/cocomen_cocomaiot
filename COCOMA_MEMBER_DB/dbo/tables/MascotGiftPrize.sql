CREATE TABLE [dbo].[MascotGiftPrize] (
    [GiftPrizeId] UNIQUEIDENTIFIER CONSTRAINT [DF_MascotGiftPrize_GiftPrizeId] DEFAULT (newid()) NOT NULL,
    [PrizeGuid]   UNIQUEIDENTIFIER NOT NULL,
    [GiftRate]    INT              CONSTRAINT [DF_MascotGiftPrize_GiftRate] DEFAULT ((0)) NOT NULL,
    [CreatedBy]   NVARCHAR (128)   CONSTRAINT [DF_MascotGiftPrize_CreatedBy] DEFAULT ('') NOT NULL,
    [CreatedDate] DATETIME         CONSTRAINT [DF_MascotGiftPrize_CreatedDate] DEFAULT (getdate()) NOT NULL,
    [UpdatedBy]   NVARCHAR (128)   CONSTRAINT [DF_MascotGiftPrize_UpdatedBy] DEFAULT ('') NOT NULL,
    [UpdatedDate] DATETIME         CONSTRAINT [DF_MascotGiftPrize_UpdatedDate] DEFAULT (getdate()) NOT NULL,
    [IsVirtual]   BIT              CONSTRAINT [DF_MascotGiftPrize_IsVirtual] DEFAULT ((0)) NOT NULL,
    [IsEnabled]   BIT              CONSTRAINT [DF_MascotGiftPrize_IsEnabled] DEFAULT ((1)) NOT NULL,
    [IsPublish]   BIT              CONSTRAINT [DF_MascotGiftPrize_IsPublish] DEFAULT ((1)) NOT NULL,
    [PhotoId]     UNIQUEIDENTIFIER NULL,
    CONSTRAINT [PK_MascotGiftPrize] PRIMARY KEY CLUSTERED ([GiftPrizeId] ASC),
    CONSTRAINT [FK_MascotGiftPrize_MascotPhoto] FOREIGN KEY ([PhotoId]) REFERENCES [dbo].[MascotPhoto] ([PhotoId])
);


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'圖片編號', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'MascotGiftPrize', @level2type = N'COLUMN', @level2name = N'PhotoId';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'是否發佈', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'MascotGiftPrize', @level2type = N'COLUMN', @level2name = N'IsPublish';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'是否啟用', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'MascotGiftPrize', @level2type = N'COLUMN', @level2name = N'IsEnabled';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'是否為虛擬贈品', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'MascotGiftPrize', @level2type = N'COLUMN', @level2name = N'IsVirtual';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'修改時間', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'MascotGiftPrize', @level2type = N'COLUMN', @level2name = N'UpdatedDate';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'修改者', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'MascotGiftPrize', @level2type = N'COLUMN', @level2name = N'UpdatedBy';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'建立時間', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'MascotGiftPrize', @level2type = N'COLUMN', @level2name = N'CreatedDate';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'建立者', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'MascotGiftPrize', @level2type = N'COLUMN', @level2name = N'CreatedBy';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'取得贈品機率', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'MascotGiftPrize', @level2type = N'COLUMN', @level2name = N'GiftRate';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'贈品 Guid', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'MascotGiftPrize', @level2type = N'COLUMN', @level2name = N'PrizeGuid';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'設定編號', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'MascotGiftPrize', @level2type = N'COLUMN', @level2name = N'GiftPrizeId';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'吉祥物餵食獎品為隨機贈品時的設定表', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'MascotGiftPrize';

