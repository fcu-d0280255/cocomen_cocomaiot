CREATE TABLE [dbo].[VirtualExchangeRecord]
(
	[Id]				BIGINT					IDENTITY (1, 1) NOT NULL,
    [GUID]				UNIQUEIDENTIFIER		NOT NULL,
	[Account]			NVARCHAR (50)			NOT NULL,
    [PrizeId]			BIGINT					NOT NULL,
	[Memo]				NVARCHAR(100)			NULL,
    [CreateDateTime]	DATETIME				NOT NULL, 
    [UpdateDateTime]	DATETIME				NULL,
	[Status] INT NOT NULL DEFAULT ((0)), 
    [Type] INT NOT NULL DEFAULT ((0)), 
	[DueDateTime] DATETIME NULL, 
    CONSTRAINT [PK_VirtualExchangeRecord] PRIMARY KEY CLUSTERED ([Id] ASC),
	CONSTRAINT [FK_VirtualExchangeRecord_PrizeId] FOREIGN KEY ([PrizeId]) REFERENCES [dbo].[VirtualPrize] ([Id]),
	CONSTRAINT [FK_VirtualExchangeRecord_VirtualExchangeStatusId] FOREIGN KEY ([Status]) REFERENCES [dbo].[VirtualExchangeStatus] ([Id]),
	CONSTRAINT [FK_VirtualExchangeRecord_VirtualExchangeTypeId] FOREIGN KEY ([Type]) REFERENCES [dbo].[VirtualExchangeType] ([Id])
)

GO

EXEC sp_addextendedproperty @name = N'MS_Description',
    @value = N'虛擬禮物獲得方式',
    @level0type = N'SCHEMA',
    @level0name = N'dbo',
    @level1type = N'TABLE',
    @level1name = N'VirtualExchangeRecord',
    @level2type = N'COLUMN',
    @level2name = N'Type'
GO
EXEC sp_addextendedproperty @name = N'MS_Description',
    @value = N'虛擬禮物是否使用',
    @level0type = N'SCHEMA',
    @level0name = N'dbo',
    @level1type = N'TABLE',
    @level1name = N'VirtualExchangeRecord',
    @level2type = N'COLUMN',
    @level2name = N'Status'