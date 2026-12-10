CREATE TABLE [dbo].[MemberPropStore] (
    [StoreId]     UNIQUEIDENTIFIER NOT NULL,
    [MemberId]    BIGINT           NOT NULL,
    [PropId]      UNIQUEIDENTIFIER NOT NULL,
    [Amount]      INT              NOT NULL,
    [CreatedBy]   NVARCHAR (128)   NOT NULL,
    [CreatedDate] DATETIME         NOT NULL,
    [UpdatedBy]   NVARCHAR (128)   NOT NULL,
    [UpdatedDate] DATETIME         NOT NULL,
    [IsEnabled]   BIT              NOT NULL,
    [IsPublish]   BIT              NOT NULL,
    CONSTRAINT [PK_MemberPropStore] PRIMARY KEY CLUSTERED ([StoreId] ASC),
    CONSTRAINT [FK_MemberPropStore_PropStore] FOREIGN KEY ([PropId]) REFERENCES [dbo].[PropStore] ([PropId])
);




GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'是否發佈', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'MemberPropStore', @level2type = N'COLUMN', @level2name = N'IsPublish';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'是否啟用', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'MemberPropStore', @level2type = N'COLUMN', @level2name = N'IsEnabled';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'修改時間', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'MemberPropStore', @level2type = N'COLUMN', @level2name = N'UpdatedDate';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'修改者', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'MemberPropStore', @level2type = N'COLUMN', @level2name = N'UpdatedBy';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'建立時間', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'MemberPropStore', @level2type = N'COLUMN', @level2name = N'CreatedDate';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'建立者', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'MemberPropStore', @level2type = N'COLUMN', @level2name = N'CreatedBy';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'數量', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'MemberPropStore', @level2type = N'COLUMN', @level2name = N'Amount';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'商品道具編號', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'MemberPropStore', @level2type = N'COLUMN', @level2name = N'PropId';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'會員編號', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'MemberPropStore', @level2type = N'COLUMN', @level2name = N'MemberId';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'吉祥物-會員商品道具-編號', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'MemberPropStore', @level2type = N'COLUMN', @level2name = N'StoreId';

