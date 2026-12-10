CREATE TABLE [dbo].[Beacon] (
    [BeaconId]     UNIQUEIDENTIFIER CONSTRAINT [DF_Beacon_BeaconId] DEFAULT (newid()) NOT NULL,
    [Name]         NVARCHAR (100)   CONSTRAINT [DF_Beacon_Name] DEFAULT ('') NOT NULL,
    [Major]        NVARCHAR (10)    CONSTRAINT [DF_Beacon_Major] DEFAULT ('') NOT NULL,
    [Minor]        NVARCHAR (10)    CONSTRAINT [DF_Beacon_Minor] DEFAULT ('') NOT NULL,
    [CreatedBy]    NVARCHAR (128)   CONSTRAINT [DF_Beacon_CreatedBy] DEFAULT ('') NOT NULL,
    [CreatedDate]  DATETIME         CONSTRAINT [DF_Beacon_CreatedDate] DEFAULT (getdate()) NOT NULL,
    [UpdatedBy]    NVARCHAR (128)   CONSTRAINT [DF_Beacon_UpdatedBy] DEFAULT ('') NOT NULL,
    [UpdatedDate]  DATETIME         CONSTRAINT [DF_Beacon_UpdatedDate] DEFAULT (getdate()) NOT NULL,
    [IsEnabled]    BIT              CONSTRAINT [DF_Beacon_IsEnabled] DEFAULT ((1)) NOT NULL,
    [LocationGuid] UNIQUEIDENTIFIER NULL,
    [IsPublish]    BIT              CONSTRAINT [DF_Beacon_IsPublish] DEFAULT ((1)) NOT NULL,
    CONSTRAINT [PK_Beacon] PRIMARY KEY CLUSTERED ([BeaconId] ASC)
);


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'是否發佈', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'Beacon', @level2type = N'COLUMN', @level2name = N'IsPublish';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'店家編號', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'Beacon', @level2type = N'COLUMN', @level2name = N'LocationGuid';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'是否啟用', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'Beacon', @level2type = N'COLUMN', @level2name = N'IsEnabled';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'修改時間', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'Beacon', @level2type = N'COLUMN', @level2name = N'UpdatedDate';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'修改者', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'Beacon', @level2type = N'COLUMN', @level2name = N'UpdatedBy';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'建立時間', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'Beacon', @level2type = N'COLUMN', @level2name = N'CreatedDate';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'建立者', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'Beacon', @level2type = N'COLUMN', @level2name = N'CreatedBy';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Beacon的Minor資訊，Major+Minor需檢查為唯一值', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'Beacon', @level2type = N'COLUMN', @level2name = N'Minor';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Beacon的Major資訊，Major+Minor需檢查為唯一值', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'Beacon', @level2type = N'COLUMN', @level2name = N'Major';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'名稱', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'Beacon', @level2type = N'COLUMN', @level2name = N'Name';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Beacon編號', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'Beacon', @level2type = N'COLUMN', @level2name = N'BeaconId';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Beacon管理', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'Beacon';

