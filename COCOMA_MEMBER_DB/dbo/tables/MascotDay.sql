CREATE TABLE [dbo].[MascotDay] (
    [DayId]       UNIQUEIDENTIFIER CONSTRAINT [DF_LocationDay_DayId] DEFAULT (newid()) NOT NULL,
    [Name]        NVARCHAR (255)   CONSTRAINT [DF_LocationDay_Name] DEFAULT ('') NOT NULL,
    [DayNumber]   INT              CONSTRAINT [DF_LocationDay_DayNumber] DEFAULT ((3)) NOT NULL,
    [DayRate]     INT              CONSTRAINT [DF_LocationDay_DayRate] DEFAULT ((100)) NOT NULL,
    [CreatedBy]   NVARCHAR (128)   CONSTRAINT [DF_MascotDay_CreatedBy] DEFAULT ('') NOT NULL,
    [CreatedDate] DATETIME         CONSTRAINT [DF_LocationDay_CreatedDate] DEFAULT (getdate()) NOT NULL,
    [UpdatedBy]   NVARCHAR (128)   CONSTRAINT [DF_MascotDay_UpdatedBy] DEFAULT ('') NOT NULL,
    [UpdatedDate] DATETIME         CONSTRAINT [DF_LocationDay_UpdatedDate] DEFAULT (getdate()) NOT NULL,
    [IsEnabled]   BIT              CONSTRAINT [DF_LocationDay_IsEnabled] DEFAULT ((1)) NOT NULL,
    [IsPublish]   BIT              CONSTRAINT [DF_MascotDay_IsPublish] DEFAULT ((1)) NOT NULL,
    CONSTRAINT [PK_LocationProbability] PRIMARY KEY CLUSTERED ([DayId] ASC)
);


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'是否發佈', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'MascotDay', @level2type = N'COLUMN', @level2name = N'IsPublish';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'是否啟用', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'MascotDay', @level2type = N'COLUMN', @level2name = N'IsEnabled';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'修改時間', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'MascotDay', @level2type = N'COLUMN', @level2name = N'UpdatedDate';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'修改者', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'MascotDay', @level2type = N'COLUMN', @level2name = N'UpdatedBy';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'建立時間', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'MascotDay', @level2type = N'COLUMN', @level2name = N'CreatedDate';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'建立者', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'MascotDay', @level2type = N'COLUMN', @level2name = N'CreatedBy';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'入店觸發機率', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'MascotDay', @level2type = N'COLUMN', @level2name = N'DayRate';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'每日次數', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'MascotDay', @level2type = N'COLUMN', @level2name = N'DayNumber';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'標題', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'MascotDay', @level2type = N'COLUMN', @level2name = N'Name';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'主key', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'MascotDay', @level2type = N'COLUMN', @level2name = N'DayId';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'每日次數與入店觸發機率', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'MascotDay';

