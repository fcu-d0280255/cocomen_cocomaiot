CREATE TABLE [dbo].[ExchangeRecord]
(
	[Id]				BIGINT					IDENTITY (1, 1) NOT NULL,
    [GUID]				UNIQUEIDENTIFIER		NOT NULL,
	[Account]			NVARCHAR (50)			NOT NULL,
	[ContactName]		NVARCHAR(20)			NULL, 
    [ContactPhone]		VARCHAR(15)				NULL, 
	[PostalCode]		NVARCHAR(10)			NULL,  
    [ContactAddress]	NVARCHAR(50)			NULL,
    [PrizeId]			BIGINT					NOT NULL,
	[PrizeName]	        NVARCHAR(50)			NULL,
	[ShippingId]		BIGINT				    NULL, 
	[ShippingNo]		VARCHAR(50)			    NULL, 
	[Status]			INT						NOT NULL DEFAULT ((0)), 
	[ShippingTime]		DATETIME				NULL, 
	[Memo]				VARCHAR(100)			NULL,
    [CreateDateTime]	DATETIME				NOT NULL, 
    [UpdateDateTime]	DATETIME				NULL,
	[Type]				INT						NOT NULL DEFAULT ((0)), 
	[DueDateTime]		DATETIME				NULL, 
    [IsRecycle] BIT NOT NULL DEFAULT ((0)), 
    [ManagerId] BIGINT NULL,
	[InnerStatus] INT NOT NULL DEFAULT ((0)),
    [ReservationId] BIGINT NULL, 
    CONSTRAINT [PK_ExchangeRecord] PRIMARY KEY CLUSTERED ([Id] ASC),
	CONSTRAINT [FK_ExchangeRecord_PrizeId] FOREIGN KEY ([PrizeId]) REFERENCES [dbo].[Prize] ([Id]),
	CONSTRAINT [FK_ExchangeRecord_ExchangeStatusId] FOREIGN KEY ([Status]) REFERENCES [dbo].[ExchangeStatus] ([ExchangeStatusId]),
	CONSTRAINT [FK_ExchangeRecord_ShippingId] FOREIGN KEY ([ShippingId]) REFERENCES [dbo].[Shipping] ([Id]),
	CONSTRAINT [FK_ExchangeRecord_ExchangeTypeId] FOREIGN KEY ([Type]) REFERENCES [dbo].[ExchangeType] ([ExchangeTypeId])
)

GO

EXEC sp_addextendedproperty @name = N'MS_Description',
    @value = N'0=準備中;1=取消;2=出貨中;3=已到貨',
    @level0type = N'SCHEMA',
    @level0name = N'dbo',
    @level1type = N'TABLE',
    @level1name = N'ExchangeRecord',
    @level2type = N'COLUMN',
    @level2name = N'Status'
GO
EXEC sp_addextendedproperty @name = N'MS_Description',
    @value = N'已經換回貨幣標記',
    @level0type = N'SCHEMA',
    @level0name = N'dbo',
    @level1type = N'TABLE',
    @level1name = N'ExchangeRecord',
    @level2type = N'COLUMN',
    @level2name = N'IsRecycle'
GO
EXEC sp_addextendedproperty @name = N'MS_Description',
    @value = N'特約商管理者id',
    @level0type = N'SCHEMA',
    @level0name = N'dbo',
    @level1type = N'TABLE',
    @level1name = N'ExchangeRecord',
    @level2type = N'COLUMN',
    @level2name = N'ManagerId'
GO
EXEC sp_addextendedproperty @name = N'MS_Description',
    @value = N'預約時間id',
    @level0type = N'SCHEMA',
    @level0name = N'dbo',
    @level1type = N'TABLE',
    @level1name = N'ExchangeRecord',
    @level2type = N'COLUMN',
    @level2name = N'ReservationId'