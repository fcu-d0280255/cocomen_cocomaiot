CREATE TABLE [dbo].[MascotProductLog] (
    [LogId]            UNIQUEIDENTIFIER NOT NULL,
    [MemberId]         BIGINT           NOT NULL,
    [MemberAccount]    NVARCHAR (255)   NOT NULL,
    [MemberName]       NVARCHAR (255)   NOT NULL,
    [OrderId]          NVARCHAR (400)   NOT NULL,
    [OrderDate]        DATETIME         NOT NULL,
    [ProductId]        UNIQUEIDENTIFIER NOT NULL,
    [Price]            DECIMAL (18, 5)  NOT NULL,
    [CurrencyCode]     NVARCHAR (50)    NOT NULL,
    [PayStatus]        INT              NOT NULL,
    [PayNote]          NVARCHAR (800)   NOT NULL,
    [AppCode]          NVARCHAR (50)    NOT NULL,
    [AppProductId]     NVARCHAR (400)   NOT NULL,
    [PurchaseToken]    NCHAR (300)      NULL,
    [IsPurchaseFinish] BIT              CONSTRAINT [DF_MascotProductLog_isPurchaseFinish] DEFAULT ((0)) NOT NULL,
    [CreatedBy]        NVARCHAR (128)   NOT NULL,
    [CreatedDate]      DATETIME         NOT NULL,
    [UpdatedBy]        NVARCHAR (128)   NOT NULL,
    [UpdatedDate]      DATETIME         NOT NULL,
    [IsEnabled]        BIT              NOT NULL,
    CONSTRAINT [PK_MascotProductLog] PRIMARY KEY CLUSTERED ([LogId] ASC)
);








GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'是否顯示', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'MascotProductLog', @level2type = N'COLUMN', @level2name = N'IsEnabled';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'修改時間', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'MascotProductLog', @level2type = N'COLUMN', @level2name = N'UpdatedDate';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'修改者', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'MascotProductLog', @level2type = N'COLUMN', @level2name = N'UpdatedBy';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'建立時間', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'MascotProductLog', @level2type = N'COLUMN', @level2name = N'CreatedDate';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'建立者', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'MascotProductLog', @level2type = N'COLUMN', @level2name = N'CreatedBy';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Store商品編號', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'MascotProductLog', @level2type = N'COLUMN', @level2name = N'AppProductId';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'GooglePlay、AppStore', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'MascotProductLog', @level2type = N'COLUMN', @level2name = N'AppCode';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'狀態-0:未付款；1:已付款；2:付款失敗；3:已退款', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'MascotProductLog', @level2type = N'COLUMN', @level2name = N'PayStatus';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'幣別', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'MascotProductLog', @level2type = N'COLUMN', @level2name = N'CurrencyCode';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'價格', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'MascotProductLog', @level2type = N'COLUMN', @level2name = N'Price';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'商品編號', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'MascotProductLog', @level2type = N'COLUMN', @level2name = N'ProductId';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'購買時間', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'MascotProductLog', @level2type = N'COLUMN', @level2name = N'OrderDate';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'訂單編號', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'MascotProductLog', @level2type = N'COLUMN', @level2name = N'OrderId';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'購買者姓名', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'MascotProductLog', @level2type = N'COLUMN', @level2name = N'MemberName';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'購買者帳號', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'MascotProductLog', @level2type = N'COLUMN', @level2name = N'MemberAccount';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'購買者編號', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'MascotProductLog', @level2type = N'COLUMN', @level2name = N'MemberId';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'紀錄編號', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'MascotProductLog', @level2type = N'COLUMN', @level2name = N'LogId';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'吉祥物內購項目-訂單', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'MascotProductLog';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'付款失敗時所回傳的記錄', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'MascotProductLog', @level2type = N'COLUMN', @level2name = N'PayNote';

