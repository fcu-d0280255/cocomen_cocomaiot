CREATE TABLE [dbo].[MascotPhoto] (
    [PhotoId]        UNIQUEIDENTIFIER CONSTRAINT [DF_Photo_PhotoId] DEFAULT (newid()) NOT NULL,
    [FileName]       NVARCHAR (255)   CONSTRAINT [DF_Photo_FileName] DEFAULT ('') NOT NULL,
    [ExtensionName]  NVARCHAR (50)    CONSTRAINT [DF_Photo_ExtensionName] DEFAULT ('') NOT NULL,
    [ControllerName] NVARCHAR (50)    CONSTRAINT [DF_Photo_ControllerName] DEFAULT ('') NOT NULL,
    [ContentType]    NVARCHAR (50)    CONSTRAINT [DF_Photo_ContentType] DEFAULT ('') NOT NULL,
    [FileSize]       INT              CONSTRAINT [DF_Photo_FileSize] DEFAULT ((0)) NOT NULL,
    [Sort]           INT              CONSTRAINT [DF_Photo_Sort] DEFAULT ((0)) NOT NULL,
    [IsEnabled]      BIT              CONSTRAINT [DF_Photo_IsEnable] DEFAULT ((1)) NOT NULL,
    [CreatedBy]      NVARCHAR (128)   CONSTRAINT [DF_Photo_CreateBy] DEFAULT ('') NOT NULL,
    [CreatedDate]    DATETIME         CONSTRAINT [DF_Photo_CreateTime] DEFAULT (getdate()) NOT NULL,
    [UpdatedBy]      NVARCHAR (128)   CONSTRAINT [DF_Photo_ModifyBy] DEFAULT ('') NOT NULL,
    [UpdatedDate]    DATETIME         CONSTRAINT [DF_Photo_ModifyTime] DEFAULT (getdate()) NOT NULL,
    [PhotoSeq]       INT              IDENTITY (1, 1) NOT NULL,
    [IsPublish]      BIT              CONSTRAINT [DF_MascotPhoto_IsPublish] DEFAULT ((1)) NOT NULL,
    CONSTRAINT [PK_Photo] PRIMARY KEY NONCLUSTERED ([PhotoId] ASC)
);


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'是否發佈', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'MascotPhoto', @level2type = N'COLUMN', @level2name = N'IsPublish';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'圖片自動編號', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'MascotPhoto', @level2type = N'COLUMN', @level2name = N'PhotoSeq';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'修改時間', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'MascotPhoto', @level2type = N'COLUMN', @level2name = N'UpdatedDate';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'修改者', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'MascotPhoto', @level2type = N'COLUMN', @level2name = N'UpdatedBy';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'建立時間', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'MascotPhoto', @level2type = N'COLUMN', @level2name = N'CreatedDate';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'建立者', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'MascotPhoto', @level2type = N'COLUMN', @level2name = N'CreatedBy';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'是否顯示', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'MascotPhoto', @level2type = N'COLUMN', @level2name = N'IsEnabled';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'排序', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'MascotPhoto', @level2type = N'COLUMN', @level2name = N'Sort';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'檔案大小', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'MascotPhoto', @level2type = N'COLUMN', @level2name = N'FileSize';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'檔案類型', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'MascotPhoto', @level2type = N'COLUMN', @level2name = N'ContentType';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'所屬系統', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'MascotPhoto', @level2type = N'COLUMN', @level2name = N'ControllerName';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'副檔名', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'MascotPhoto', @level2type = N'COLUMN', @level2name = N'ExtensionName';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'檔案名稱', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'MascotPhoto', @level2type = N'COLUMN', @level2name = N'FileName';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'編號', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'MascotPhoto', @level2type = N'COLUMN', @level2name = N'PhotoId';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'圖片管理', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'MascotPhoto';

