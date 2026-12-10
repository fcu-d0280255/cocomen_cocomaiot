CREATE TABLE [dbo].[PropStoreLog] (
    [LogId]         UNIQUEIDENTIFIER NOT NULL,
    [MemberId]      BIGINT           NOT NULL,
    [MemberAccount] NVARCHAR (255)   NOT NULL,
    [MemberName]    NVARCHAR (255)   NOT NULL,
    [PropId]        UNIQUEIDENTIFIER NOT NULL,
    [PropName]      NVARCHAR (255)   NOT NULL,
    [Count]         INT              NOT NULL,
    [CurrencyValue] INT              NOT NULL,
    [TotalCurrency] INT              NOT NULL,
    [CreatedBy]     NVARCHAR (128)   NOT NULL,
    [CreatedDate]   DATETIME         NOT NULL,
    [UpdatedBy]     NVARCHAR (128)   NOT NULL,
    [UpdatedDate]   DATETIME         NOT NULL,
    [IsEnabled]     BIT              NOT NULL,
    CONSTRAINT [PK_PropStoreLog] PRIMARY KEY CLUSTERED ([LogId] ASC)
);


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'是否沒刪除', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'PropStoreLog', @level2type = N'COLUMN', @level2name = N'IsEnabled';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'修改時間', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'PropStoreLog', @level2type = N'COLUMN', @level2name = N'UpdatedDate';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'修改者', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'PropStoreLog', @level2type = N'COLUMN', @level2name = N'UpdatedBy';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'建立時間', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'PropStoreLog', @level2type = N'COLUMN', @level2name = N'CreatedDate';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'建立者', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'PropStoreLog', @level2type = N'COLUMN', @level2name = N'CreatedBy';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'總次數等值', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'PropStoreLog', @level2type = N'COLUMN', @level2name = N'TotalCurrency';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'單位次數等值', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'PropStoreLog', @level2type = N'COLUMN', @level2name = N'CurrencyValue';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'購買個數', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'PropStoreLog', @level2type = N'COLUMN', @level2name = N'Count';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'雞腿名稱', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'PropStoreLog', @level2type = N'COLUMN', @level2name = N'PropName';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'雞腿編號', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'PropStoreLog', @level2type = N'COLUMN', @level2name = N'PropId';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'會員名稱', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'PropStoreLog', @level2type = N'COLUMN', @level2name = N'MemberName';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'會員帳號', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'PropStoreLog', @level2type = N'COLUMN', @level2name = N'MemberAccount';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'會員編號', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'PropStoreLog', @level2type = N'COLUMN', @level2name = N'MemberId';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'紀錄編號', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'PropStoreLog', @level2type = N'COLUMN', @level2name = N'LogId';

