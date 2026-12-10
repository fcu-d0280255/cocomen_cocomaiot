CREATE TABLE [dbo].[MascotInteractLog] (
    [LogId]          UNIQUEIDENTIFIER CONSTRAINT [DF_MascotIInteractLog_TakeId] DEFAULT (newid()) NOT NULL,
    [LocationId]     BIGINT           CONSTRAINT [DF_MascotInteractLog_LocationId] DEFAULT ('') NOT NULL,
    [LocationCode]   NVARCHAR (255)   CONSTRAINT [DF_MascotInteractLog_LocationCode] DEFAULT ('') NOT NULL,
    [MascotId]       UNIQUEIDENTIFIER NOT NULL,
    [MascotName]     NVARCHAR (255)   CONSTRAINT [DF_MascotIInteractLog_MascotName] DEFAULT ('') NOT NULL,
    [MemberId]       BIGINT           NOT NULL,
    [MemberAccount]  NVARCHAR (255)   CONSTRAINT [DF_MascotInteractLog_MemberAccount] DEFAULT ('') NOT NULL,
    [MemberName]     NVARCHAR (255)   CONSTRAINT [DF_MascotInteractLog_MemberName] DEFAULT ('') NOT NULL,
    [ItemType]       SMALLINT         NOT NULL,
    [GiftType]       SMALLINT         CONSTRAINT [DF_MascotIInteractLog_GiftType] DEFAULT ((5)) NOT NULL,
    [GiftAmount]     INT              CONSTRAINT [DF_MascotInteractLog_GiftAmount] DEFAULT ((0)) NOT NULL,
    [Action]         NVARCHAR (255)   NOT NULL,
    [Number]         INT              NOT NULL,
    [PropsGuid]      UNIQUEIDENTIFIER NULL,
    [PropsName]      NVARCHAR (255)   NULL,
    [PrizeGuid]      UNIQUEIDENTIFIER NULL,
    [PrizeName]      NVARCHAR (255)   NULL,
    [IsPrizeVirtual] BIT              NULL,
    [LogDate]        DATE             NOT NULL,
    [CreatedBy]      NVARCHAR (128)   NOT NULL,
    [CreatedDate]    DATETIME         NOT NULL,
    [UpdatedBy]      NVARCHAR (128)   NOT NULL,
    [UpdatedDate]    DATETIME         NOT NULL,
    CONSTRAINT [PK_MascotUserContributeTake] PRIMARY KEY CLUSTERED ([LogId] ASC),
    CONSTRAINT [FK_MascotUserContributeTake_Mascot] FOREIGN KEY ([MascotId]) REFERENCES [dbo].[Mascot] ([MascotId])
);


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'修改時間', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'MascotInteractLog', @level2type = N'COLUMN', @level2name = N'UpdatedDate';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'修改者', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'MascotInteractLog', @level2type = N'COLUMN', @level2name = N'UpdatedBy';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'建立時間', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'MascotInteractLog', @level2type = N'COLUMN', @level2name = N'CreatedDate';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'建立者', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'MascotInteractLog', @level2type = N'COLUMN', @level2name = N'CreatedBy';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'互動完成日期', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'MascotInteractLog', @level2type = N'COLUMN', @level2name = N'LogDate';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'是否為虛擬贈品', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'MascotInteractLog', @level2type = N'COLUMN', @level2name = N'IsPrizeVirtual';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'獎品名稱', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'MascotInteractLog', @level2type = N'COLUMN', @level2name = N'PrizeName';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'獎品編號', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'MascotInteractLog', @level2type = N'COLUMN', @level2name = N'PrizeGuid';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'球/道具名稱', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'MascotInteractLog', @level2type = N'COLUMN', @level2name = N'PropsName';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'球/道具guid', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'MascotInteractLog', @level2type = N'COLUMN', @level2name = N'PropsGuid';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'貢獻值', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'MascotInteractLog', @level2type = N'COLUMN', @level2name = N'Number';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'行為', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'MascotInteractLog', @level2type = N'COLUMN', @level2name = N'Action';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'餵食獎勵數量', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'MascotInteractLog', @level2type = N'COLUMN', @level2name = N'GiftAmount';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'餵食獎勵(1次數2球3晶幣4贈品5無)', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'MascotInteractLog', @level2type = N'COLUMN', @level2name = N'GiftType';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'餵食類型(1次數2球3晶幣4贈品5無)', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'MascotInteractLog', @level2type = N'COLUMN', @level2name = N'ItemType';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'使用者名稱', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'MascotInteractLog', @level2type = N'COLUMN', @level2name = N'MemberName';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'使用者帳號', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'MascotInteractLog', @level2type = N'COLUMN', @level2name = N'MemberAccount';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'使用者編號', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'MascotInteractLog', @level2type = N'COLUMN', @level2name = N'MemberId';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'吉祥物名稱', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'MascotInteractLog', @level2type = N'COLUMN', @level2name = N'MascotName';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'吉祥物編號', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'MascotInteractLog', @level2type = N'COLUMN', @level2name = N'MascotId';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'店家名稱', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'MascotInteractLog', @level2type = N'COLUMN', @level2name = N'LocationCode';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'店家編號', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'MascotInteractLog', @level2type = N'COLUMN', @level2name = N'LocationId';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'key', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'MascotInteractLog', @level2type = N'COLUMN', @level2name = N'LogId';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'吉祥物使用者貢獻度記錄', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'MascotInteractLog';

