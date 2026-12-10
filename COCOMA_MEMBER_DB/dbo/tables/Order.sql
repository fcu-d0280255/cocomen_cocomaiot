CREATE TABLE [dbo].[Order] (
    [Id]                   BIGINT        IDENTITY (1, 1) NOT NULL,
    [Amount]               INT           NOT NULL,
    [CreateDatetime]       DATETIME      NOT NULL,
    [ExpireDatetime]       DATETIME      NULL,
    [ReceiptDatetime]      DATETIME      NULL,
    [AppointedClientId]    BIGINT        NOT NULL,
    [DealerClientId]       BIGINT        NULL,
    [SharedRewardStatusId] INT           NOT NULL,
    [PaymentTypeId]        INT           NULL,
    [ProductName]          NVARCHAR (50) NOT NULL,
    [OrderNo]              NVARCHAR (20) NOT NULL,
    [OrderStatusTypeId]    INT           NOT NULL,
    [TradeNo]              VARCHAR (20)  NULL,
    [BankCode]            VARCHAR (10)  NULL,
    [CodeNo]              VARCHAR (30)  NULL,
    [InvoiceMemo] NVARCHAR(500) NULL, 
    [ProductId] INT NULL, 
    CONSTRAINT [PK_Order] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_Order_AppointedClientId] FOREIGN KEY ([AppointedClientId]) REFERENCES [dbo].[Client] ([ClientId]),
    CONSTRAINT [FK_Order_DealerClientId] FOREIGN KEY ([DealerClientId]) REFERENCES [dbo].[Client] ([ClientId]),
    CONSTRAINT [FK_Order_OrderStatusTypeId] FOREIGN KEY ([OrderStatusTypeId]) REFERENCES [dbo].[OrderStatusType] ([Id]),
    CONSTRAINT [FK_Order_PaymentTypeId] FOREIGN KEY ([PaymentTypeId]) REFERENCES [dbo].[PaymentType] ([Id]),
    CONSTRAINT [FK_Order_SharedRewardStatusId] FOREIGN KEY ([SharedRewardStatusId]) REFERENCES [dbo].[SharedRewardStatus] ([Id])
);


