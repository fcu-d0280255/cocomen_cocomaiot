CREATE TABLE [dbo].[InteractGift] (
    [InteractGiftId] UNIQUEIDENTIFIER CONSTRAINT [DF_InteractGift_InteractGiftId] DEFAULT (newid()) NOT NULL,
    [GiftType]       SMALLINT         NOT NULL,
    [GiftTypeName]   NVARCHAR (30)    NULL,
    [GiftGuid]       UNIQUEIDENTIFIER NULL,
    CONSTRAINT [PK_InteractGift] PRIMARY KEY CLUSTERED ([InteractGiftId] ASC)
);


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'隨機贈品唯一編號', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'InteractGift', @level2type = N'COLUMN', @level2name = N'GiftGuid';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'互動道具種類名稱', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'InteractGift', @level2type = N'COLUMN', @level2name = N'GiftTypeName';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'互動道具種類 (1次數2球3晶幣4贈品5無)', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'InteractGift', @level2type = N'COLUMN', @level2name = N'GiftType';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'吉祥物互動獎勵品Id', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'InteractGift', @level2type = N'COLUMN', @level2name = N'InteractGiftId';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'吉祥物互動獎勵品', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'InteractGift';

