CREATE TABLE [dbo].[VirtualPrize] (
    [Id]             BIGINT           IDENTITY (1, 1) NOT NULL,
    [GUID]           UNIQUEIDENTIFIER CONSTRAINT [DF_VirtualPrize_GUID] DEFAULT (newid()) NOT NULL,
    [PrizeRuleId]    BIGINT           DEFAULT ((0)) NOT NULL,
    [ClientGUID]     UNIQUEIDENTIFIER NOT NULL,
    [IsAudit]        BIT              DEFAULT ((0)) NOT NULL,
    [Title]          NVARCHAR (50)    NULL,
    [Name]           NVARCHAR (50)    NULL,
    [Description]    NVARCHAR (1000)  NULL,
	[ExURL]			 NVARCHAR (1000)   NULL,
    [Inventory]      INT              NOT NULL,
    [AttributeId]    INT              DEFAULT ((0)) NOT NULL,
    [Publish]        BIT              NOT NULL,
    [IsBig]          BIT              DEFAULT ((0)) NOT NULL,
    [CreateDateTime] DATETIME         CONSTRAINT [DF_VirtualPrize_CreateDateTime] DEFAULT (getdate()) NOT NULL,
    [UpdateDateTime] DATETIME         NULL,
    [DueDateTime]    DATETIME         NULL,
    [KeepDays]       INT              DEFAULT ((30)) NOT NULL,
    [ShippingType]   INT              DEFAULT ((4)) NOT NULL,
    [RecycleDeposit] INT NULL DEFAULT ((0)), 
    [RecycleCoin] INT NULL DEFAULT ((0)), 
    [RecycleStatus] INT NOT NULL DEFAULT ((0)), 
    CONSTRAINT [PK_VirtualPrize] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_VirtualPrize_Attribute] FOREIGN KEY ([AttributeId]) REFERENCES [dbo].[PrizeAttribute] ([AttributeId]),
    CONSTRAINT [FK_VirtualPrize_ExchangeType] FOREIGN KEY ([ShippingType]) REFERENCES [dbo].[ExchangeType] ([ExchangeTypeId]),
    CONSTRAINT [FK_VirtualPrize_PrizeRuleId] FOREIGN KEY ([PrizeRuleId]) REFERENCES [dbo].[PrizeRule] ([PrizeRuleId])
);








GO
EXEC sp_addextendedproperty @name = N'MS_Description',
    @value = N'遊戲類型關聯ID',
    @level0type = N'SCHEMA',
    @level0name = N'dbo',
    @level1type = N'TABLE',
    @level1name = N'VirtualPrize',
    @level2type = N'COLUMN',
    @level2name = N'PrizeRuleId'
GO
EXEC sp_addextendedproperty @name = N'MS_Description',
    @value = N'特約商Guid',
    @level0type = N'SCHEMA',
    @level0name = N'dbo',
    @level1type = N'TABLE',
    @level1name = N'VirtualPrize',
    @level2type = N'COLUMN',
    @level2name = N'ClientGUID'
GO

GO
EXEC sp_addextendedproperty @name = N'MS_Description',
    @value = N'庫存量',
    @level0type = N'SCHEMA',
    @level0name = N'dbo',
    @level1type = N'TABLE',
    @level1name = N'VirtualPrize',
    @level2type = N'COLUMN',
    @level2name = N'Inventory'
GO
EXEC sp_addextendedproperty @name = N'MS_Description',
    @value = N'分辨虛擬實體(目前沒實際作用)',
    @level0type = N'SCHEMA',
    @level0name = N'dbo',
    @level1type = N'TABLE',
    @level1name = N'VirtualPrize',
    @level2type = N'COLUMN',
    @level2name = N'AttributeId'
GO
EXEC sp_addextendedproperty @name = N'MS_Description',
    @value = N'上下架',
    @level0type = N'SCHEMA',
    @level0name = N'dbo',
    @level1type = N'TABLE',
    @level1name = N'VirtualPrize',
    @level2type = N'COLUMN',
    @level2name = N'Publish'
GO
EXEC sp_addextendedproperty @name = N'MS_Description',
    @value = N'大小獎',
    @level0type = N'SCHEMA',
    @level0name = N'dbo',
    @level1type = N'TABLE',
    @level1name = N'VirtualPrize',
    @level2type = N'COLUMN',
    @level2name = N'IsBig'
GO
EXEC sp_addextendedproperty @name = N'MS_Description',
    @value = N'截止日期',
    @level0type = N'SCHEMA',
    @level0name = N'dbo',
    @level1type = N'TABLE',
    @level1name = N'VirtualPrize',
    @level2type = N'COLUMN',
    @level2name = N'DueDateTime'
GO
EXEC sp_addextendedproperty @name = N'MS_Description',
    @value = N'獲得時的保存天數',
    @level0type = N'SCHEMA',
    @level0name = N'dbo',
    @level1type = N'TABLE',
    @level1name = N'VirtualPrize',
    @level2type = N'COLUMN',
    @level2name = N'KeepDays'
GO
EXEC sp_addextendedproperty @name = N'MS_Description',
    @value = N'取得方式限制設定',
    @level0type = N'SCHEMA',
    @level0name = N'dbo',
    @level1type = N'TABLE',
    @level1name = N'VirtualPrize',
    @level2type = N'COLUMN',
    @level2name = N'ShippingType'
GO
EXEC sp_addextendedproperty @name = N'MS_Description',
    @value = N'是否審核',
    @level0type = N'SCHEMA',
    @level0name = N'dbo',
    @level1type = N'TABLE',
    @level1name = N'VirtualPrize',
    @level2type = N'COLUMN',
    @level2name = N'IsAudit'
GO
EXEC sp_addextendedproperty @name = N'MS_Description',
    @value = N'回收並獲得次數',
    @level0type = N'SCHEMA',
    @level0name = N'dbo',
    @level1type = N'TABLE',
    @level1name = N'VirtualPrize',
    @level2type = N'COLUMN',
    @level2name = N'RecycleDeposit'
GO
EXEC sp_addextendedproperty @name = N'MS_Description',
    @value = N'回收並獲得晶幣',
    @level0type = N'SCHEMA',
    @level0name = N'dbo',
    @level1type = N'TABLE',
    @level1name = N'VirtualPrize',
    @level2type = N'COLUMN',
    @level2name = N'RecycleCoin'
GO
EXEC sp_addextendedproperty @name = N'MS_Description',
    @value = N'回收種類貨幣狀態',
    @level0type = N'SCHEMA',
    @level0name = N'dbo',
    @level1type = N'TABLE',
    @level1name = N'VirtualPrize',
    @level2type = N'COLUMN',
    @level2name = N'RecycleStatus'