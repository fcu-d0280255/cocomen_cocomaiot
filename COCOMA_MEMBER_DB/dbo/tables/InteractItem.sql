CREATE TABLE [dbo].[InteractItem] (
    [InteractItemId] UNIQUEIDENTIFIER CONSTRAINT [DF_InteractItem_InteractItemId] DEFAULT (newid()) NOT NULL,
    [ItemType]       SMALLINT         CONSTRAINT [DF_InteractItem_ItemType] DEFAULT ((1)) NOT NULL,
    [ItemTypeName]   NVARCHAR (30)    NULL,
    [IsEnabled]      BIT              CONSTRAINT [DF_InteractItem_IsEnabled] DEFAULT ((1)) NOT NULL,
    CONSTRAINT [PK_InteractItem] PRIMARY KEY CLUSTERED ([InteractItemId] ASC)
);






GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'互動道具種類 (1次數2球3晶幣4贈品5無6商城道具)', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'InteractItem', @level2type = N'COLUMN', @level2name = N'ItemType';




GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'吉祥物互動道具Id', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'InteractItem', @level2type = N'COLUMN', @level2name = N'InteractItemId';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'寵物互動道具', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'InteractItem';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'是否啟用', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'InteractItem', @level2type = N'COLUMN', @level2name = N'IsEnabled';

