CREATE TABLE [dbo].[ExchangeStatus]
(
	[ExchangeStatusId]		INT           NOT NULL,
    [StatusName]		NVARCHAR (50) NULL,
    CONSTRAINT [PK_ExchangeStatus] PRIMARY KEY CLUSTERED ([ExchangeStatusId] ASC)
)
