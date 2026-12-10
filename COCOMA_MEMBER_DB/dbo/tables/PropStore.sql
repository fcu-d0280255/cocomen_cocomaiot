CREATE TABLE [dbo].[PropStore] (
    [PropId]            UNIQUEIDENTIFIER NOT NULL,
    [Name]              NVARCHAR (255)   NOT NULL,
    [PhotoId]           UNIQUEIDENTIFIER NULL,
    [Description]       NVARCHAR (MAX)   NOT NULL,
    [CurrencyValue]     INT              NOT NULL,
    [ContributionValue] INT              NOT NULL,
    [HpValue]           INT              NOT NULL,
    [ExpValue]          INT              NOT NULL,
    [CreatedBy]         NCHAR (128)      NOT NULL,
    [CreatedDate]       DATETIME         NOT NULL,
    [UpdatedBy]         NCHAR (128)      NOT NULL,
    [UpdatedDate]       DATETIME         NOT NULL,
    [IsEnabled]         BIT              NOT NULL,
    [IsPublish]         BIT              NOT NULL,
    CONSTRAINT [PK_PropStore] PRIMARY KEY CLUSTERED ([PropId] ASC),
    CONSTRAINT [FK_PropStore_MascotPhoto] FOREIGN KEY ([PhotoId]) REFERENCES [dbo].[MascotPhoto] ([PhotoId])
);


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'是否刪除', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'PropStore', @level2type = N'COLUMN', @level2name = N'IsPublish';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'是否啟用', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'PropStore', @level2type = N'COLUMN', @level2name = N'IsEnabled';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'修改時間', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'PropStore', @level2type = N'COLUMN', @level2name = N'UpdatedDate';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'修改者', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'PropStore', @level2type = N'COLUMN', @level2name = N'UpdatedBy';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'建立時間', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'PropStore', @level2type = N'COLUMN', @level2name = N'CreatedDate';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'建立者', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'PropStore', @level2type = N'COLUMN', @level2name = N'CreatedBy';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'經驗值', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'PropStore', @level2type = N'COLUMN', @level2name = N'ExpValue';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'血量值', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'PropStore', @level2type = N'COLUMN', @level2name = N'HpValue';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'貢獻值', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'PropStore', @level2type = N'COLUMN', @level2name = N'ContributionValue';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'次數等值', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'PropStore', @level2type = N'COLUMN', @level2name = N'CurrencyValue';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'描述-無Html', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'PropStore', @level2type = N'COLUMN', @level2name = N'Description';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'圖片編號', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'PropStore', @level2type = N'COLUMN', @level2name = N'PhotoId';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'商品名稱', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'PropStore', @level2type = N'COLUMN', @level2name = N'Name';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'雞腿商品-編號', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'PropStore', @level2type = N'COLUMN', @level2name = N'PropId';

