CREATE TABLE [dbo].[VirtualExchangeRecordDetail] (
    [Id]             BIGINT        NOT NULL,
    [ContactName]    NVARCHAR (20) NULL,
    [ContactPhone]   VARCHAR (15)  NULL,
    [ContactAddress] NVARCHAR (50) NULL,
    [PostalCode]     NVARCHAR (10) NULL,
    [ShippingId]     BIGINT        NULL,
    [ShippingNo]     VARCHAR (50)  NULL,
    [ShippingTime]   DATETIME      NULL,
    [Status]         INT           CONSTRAINT [DF_VirtualExchangeRecordDetail_Status] DEFAULT ((0)) NOT NULL,
    [Type]           INT           CONSTRAINT [DF_VirtualExchangeRecordDetail_Type] DEFAULT ((4)) NOT NULL,
    [IsRecycle] BIT NOT NULL DEFAULT ((0)), 
    [ManagerId] BIGINT NULL, 
    [InnerStatus] INT NOT NULL DEFAULT ((0)), 
    [ReservationId] BIGINT NULL, 
    CONSTRAINT [PK_VirtualExchangeRecordDetail] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_VirtualExchangeRecordDetail_ExchangeStatus] FOREIGN KEY ([Status]) REFERENCES [dbo].[ExchangeStatus] ([ExchangeStatusId]),
    CONSTRAINT [FK_VirtualExchangeRecordDetail_ExchangeType] FOREIGN KEY ([Type]) REFERENCES [dbo].[ExchangeType] ([ExchangeTypeId]),
    CONSTRAINT [FK_VirtualExchangeRecordDetail_Shipping] FOREIGN KEY ([ShippingId]) REFERENCES [dbo].[Shipping] ([Id]),
    CONSTRAINT [FK_VirtualExchangeRecordDetail_VirtualExchangeRecord] FOREIGN KEY ([Id]) REFERENCES [dbo].[VirtualExchangeRecord] ([Id])
);




GO
EXEC sp_addextendedproperty @name = N'MS_Description',
    @value = N'紀錄處理狀態',
    @level0type = N'SCHEMA',
    @level0name = N'dbo',
    @level1type = N'TABLE',
    @level1name = N'VirtualExchangeRecordDetail',
    @level2type = N'COLUMN',
    @level2name = N'Status'
GO
EXEC sp_addextendedproperty @name = N'MS_Description',
    @value = N'取貨方式',
    @level0type = N'SCHEMA',
    @level0name = N'dbo',
    @level1type = N'TABLE',
    @level1name = N'VirtualExchangeRecordDetail',
    @level2type = N'COLUMN',
    @level2name = N'Type'
GO
EXEC sp_addextendedproperty @name = N'MS_Description',
    @value = N'已經換回貨幣標記',
    @level0type = N'SCHEMA',
    @level0name = N'dbo',
    @level1type = N'TABLE',
    @level1name = N'VirtualExchangeRecordDetail',
    @level2type = N'COLUMN',
    @level2name = N'IsRecycle'
GO
EXEC sp_addextendedproperty @name = N'MS_Description',
    @value = N'特約商管理者id',
    @level0type = N'SCHEMA',
    @level0name = N'dbo',
    @level1type = N'TABLE',
    @level1name = N'VirtualExchangeRecordDetail',
    @level2type = N'COLUMN',
    @level2name = N'ManagerId'
GO
EXEC sp_addextendedproperty @name = N'MS_Description',
    @value = N'內部狀態',
    @level0type = N'SCHEMA',
    @level0name = N'dbo',
    @level1type = N'TABLE',
    @level1name = N'VirtualExchangeRecordDetail',
    @level2type = N'COLUMN',
    @level2name = N'InnerStatus'
GO
EXEC sp_addextendedproperty @name = N'MS_Description',
    @value = N'預約時間id',
    @level0type = N'SCHEMA',
    @level0name = N'dbo',
    @level1type = N'TABLE',
    @level1name = N'VirtualExchangeRecordDetail',
    @level2type = N'COLUMN',
    @level2name = N'ReservationId'