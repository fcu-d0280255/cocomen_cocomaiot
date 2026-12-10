CREATE TABLE [dbo].[Interact] (
    [InteractId]  UNIQUEIDENTIFIER CONSTRAINT [DF_Interact_InteractId] DEFAULT (newid()) NOT NULL,
    [Name]        NVARCHAR (255)   CONSTRAINT [DF_Interact_Name] DEFAULT ('') NOT NULL,
    [CreatedBy]   NVARCHAR (128)   CONSTRAINT [DF_Interact_CreatedBy] DEFAULT ('') NOT NULL,
    [CreatedDate] DATETIME         CONSTRAINT [DF_Interact_CreatedDate] DEFAULT (getdate()) NOT NULL,
    [UpdatedBy]   NVARCHAR (128)   CONSTRAINT [DF_Interact_UpdatedBy] DEFAULT ('') NOT NULL,
    [UpdatedDate] DATETIME         CONSTRAINT [DF_Interact_UpdatedDate] DEFAULT (getdate()) NOT NULL,
    [IsEnabled]   BIT              CONSTRAINT [DF_Interact_IsEnabled] DEFAULT ((1)) NOT NULL,
    [IsPublish]   BIT              CONSTRAINT [DF_Interact_IsPublish] DEFAULT ((1)) NOT NULL,
    CONSTRAINT [PK_Interact] PRIMARY KEY CLUSTERED ([InteractId] ASC)
);


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'是否發佈', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'Interact', @level2type = N'COLUMN', @level2name = N'IsPublish';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'是否啟用', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'Interact', @level2type = N'COLUMN', @level2name = N'IsEnabled';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'修改時間', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'Interact', @level2type = N'COLUMN', @level2name = N'UpdatedDate';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'修改者', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'Interact', @level2type = N'COLUMN', @level2name = N'UpdatedBy';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'建立時間', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'Interact', @level2type = N'COLUMN', @level2name = N'CreatedDate';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'建立者', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'Interact', @level2type = N'COLUMN', @level2name = N'CreatedBy';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'標題', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'Interact', @level2type = N'COLUMN', @level2name = N'Name';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'吉祥物-獎品獲得率-主表-編號', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'Interact', @level2type = N'COLUMN', @level2name = N'InteractId';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'吉祥物-獎品獲得率-主表', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'Interact';

