CREATE TABLE [dbo].[InteractReward] (
    [InteractDefineId] UNIQUEIDENTIFIER CONSTRAINT [DF_InteractDefine_InteractDefineId] DEFAULT (newid()) NOT NULL,
    [InteractItemId]   UNIQUEIDENTIFIER NOT NULL,
    [InteractGiftId]   UNIQUEIDENTIFIER NOT NULL,
    [RewardRate]       INT              CONSTRAINT [DF_InteractReward_RewardRate] DEFAULT ((0)) NOT NULL,
    [RewardAmount]     INT              CONSTRAINT [DF_InteractReward_RewardAmount] DEFAULT ((1)) NOT NULL,
    CONSTRAINT [PK_InteractDefine] PRIMARY KEY CLUSTERED ([InteractDefineId] ASC),
    CONSTRAINT [FK_InteractReward_InteractGift] FOREIGN KEY ([InteractGiftId]) REFERENCES [dbo].[InteractGift] ([InteractGiftId]),
    CONSTRAINT [FK_InteractReward_InteractItem] FOREIGN KEY ([InteractItemId]) REFERENCES [dbo].[InteractItem] ([InteractItemId])
);


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'獲獎數量', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'InteractReward', @level2type = N'COLUMN', @level2name = N'RewardAmount';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'獲獎機率', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'InteractReward', @level2type = N'COLUMN', @level2name = N'RewardRate';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'吉祥物互動獎勵品Id', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'InteractReward', @level2type = N'COLUMN', @level2name = N'InteractGiftId';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'吉祥物互動道具Id', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'InteractReward', @level2type = N'COLUMN', @level2name = N'InteractItemId';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'吉祥物互動設定Id', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'InteractReward', @level2type = N'COLUMN', @level2name = N'InteractDefineId';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'吉祥物互動道具與獎勵對應設定表', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'InteractReward';

