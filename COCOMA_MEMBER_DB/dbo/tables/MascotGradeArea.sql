CREATE TABLE [dbo].[MascotGradeArea] (
    [AreaId]      UNIQUEIDENTIFIER NOT NULL,
    [MascotId]    UNIQUEIDENTIFIER NOT NULL,
    [StartNumber] INT              NOT NULL,
    [EndNumber]   INT              NOT NULL,
    CONSTRAINT [PK_MascotGradeArea] PRIMARY KEY CLUSTERED ([AreaId] ASC),
    CONSTRAINT [FK_MascotGradeArea_Mascot] FOREIGN KEY ([MascotId]) REFERENCES [dbo].[Mascot] ([MascotId])
);


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'最後等級', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'MascotGradeArea', @level2type = N'COLUMN', @level2name = N'EndNumber';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'開始等級', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'MascotGradeArea', @level2type = N'COLUMN', @level2name = N'StartNumber';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'吉祥物編號', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'MascotGradeArea', @level2type = N'COLUMN', @level2name = N'MascotId';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'key', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'MascotGradeArea', @level2type = N'COLUMN', @level2name = N'AreaId';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'吉祥物等級範圍-圖片用', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'MascotGradeArea';

