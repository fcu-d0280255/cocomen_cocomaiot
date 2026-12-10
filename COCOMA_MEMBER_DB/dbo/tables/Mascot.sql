CREATE TABLE [dbo].[Mascot] (
    [MascotId]     UNIQUEIDENTIFIER CONSTRAINT [DF_Mascot_MascotId] DEFAULT (newid()) NOT NULL,
    [Name]         NVARCHAR (255)   CONSTRAINT [DF_Mascot_Name] DEFAULT ('') NOT NULL,
    [GradeId]      UNIQUEIDENTIFIER NOT NULL,
    [Hp]           INT              CONSTRAINT [DF_Mascot_Hp] DEFAULT ((100)) NOT NULL,
    [Exp]          INT              CONSTRAINT [DF_Mascot_Exp] DEFAULT ((0)) NOT NULL,
    [Hits]         INT              CONSTRAINT [DF_Mascot_PlayCount] DEFAULT ((0)) NOT NULL,
    [PhotoId]      UNIQUEIDENTIFIER NULL,
    [CreatedBy]    NVARCHAR (128)   CONSTRAINT [DF_Mascot_CreatedBy] DEFAULT ('') NOT NULL,
    [CreatedDate]  DATETIME         CONSTRAINT [DF_Mascot_CreatedDate] DEFAULT (getdate()) NOT NULL,
    [UpdatedBy]    NVARCHAR (128)   CONSTRAINT [DF_Mascot_UpdatedBy] DEFAULT ('') NOT NULL,
    [UpdatedDate]  DATETIME         CONSTRAINT [DF_Mascot_UpdatedDate] DEFAULT (getdate()) NOT NULL,
    [IsEnabled]    BIT              CONSTRAINT [DF_Mascot_IsEnabled] DEFAULT ((1)) NOT NULL,
    [IsPublish]    BIT              CONSTRAINT [DF_Mascot_IsPublish] DEFAULT ((1)) NOT NULL,
    [LocationGuid] UNIQUEIDENTIFIER NULL,
    [DayId]        UNIQUEIDENTIFIER NULL,
    [InteractId]   UNIQUEIDENTIFIER NULL,
    CONSTRAINT [PK_Mascot] PRIMARY KEY CLUSTERED ([MascotId] ASC),
    CONSTRAINT [FK_Mascot_Interact] FOREIGN KEY ([InteractId]) REFERENCES [dbo].[Interact] ([InteractId]),
    CONSTRAINT [FK_Mascot_MascotDay] FOREIGN KEY ([DayId]) REFERENCES [dbo].[MascotDay] ([DayId]),
    CONSTRAINT [FK_Mascot_MascotGrade] FOREIGN KEY ([GradeId]) REFERENCES [dbo].[MascotGrade] ([GradeId]),
    CONSTRAINT [FK_Mascot_Photo] FOREIGN KEY ([PhotoId]) REFERENCES [dbo].[MascotPhoto] ([PhotoId])
);




GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'每日次數', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'Mascot', @level2type = N'COLUMN', @level2name = N'DayId';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'店家編號', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'Mascot', @level2type = N'COLUMN', @level2name = N'LocationGuid';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'是否發佈', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'Mascot', @level2type = N'COLUMN', @level2name = N'IsPublish';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'是否顯示', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'Mascot', @level2type = N'COLUMN', @level2name = N'IsEnabled';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'修改時間', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'Mascot', @level2type = N'COLUMN', @level2name = N'UpdatedDate';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'修改者', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'Mascot', @level2type = N'COLUMN', @level2name = N'UpdatedBy';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'建立時間', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'Mascot', @level2type = N'COLUMN', @level2name = N'CreatedDate';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'建立者', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'Mascot', @level2type = N'COLUMN', @level2name = N'CreatedBy';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'背景圖', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'Mascot', @level2type = N'COLUMN', @level2name = N'PhotoId';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'點擊率(總遊玩次數)', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'Mascot', @level2type = N'COLUMN', @level2name = N'Hits';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'目前經驗值', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'Mascot', @level2type = N'COLUMN', @level2name = N'Exp';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'目前HP', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'Mascot', @level2type = N'COLUMN', @level2name = N'Hp';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'目前等級', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'Mascot', @level2type = N'COLUMN', @level2name = N'GradeId';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'名稱', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'Mascot', @level2type = N'COLUMN', @level2name = N'Name';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'吉祥物編號', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'Mascot', @level2type = N'COLUMN', @level2name = N'MascotId';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'吉祥物主表', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'Mascot';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'獎品獲得率-編號', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'Mascot', @level2type = N'COLUMN', @level2name = N'InteractId';

