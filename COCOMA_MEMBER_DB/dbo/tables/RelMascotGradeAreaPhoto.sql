CREATE TABLE [dbo].[RelMascotGradeAreaPhoto] (
    [AreaId]  UNIQUEIDENTIFIER NOT NULL,
    [PhotoId] UNIQUEIDENTIFIER NOT NULL,
    [TypeId]  INT              CONSTRAINT [DF_RelMascotGradeAreaPhoto_TypeId] DEFAULT ((1)) NOT NULL,
    CONSTRAINT [PK_RelMascotGradeAreaPhoto] PRIMARY KEY CLUSTERED ([AreaId] ASC, [PhotoId] ASC, [TypeId] ASC),
    CONSTRAINT [FK_RelMascotGradeAreaPhoto_MascotGradeArea] FOREIGN KEY ([AreaId]) REFERENCES [dbo].[MascotGradeArea] ([AreaId]),
    CONSTRAINT [FK_RelMascotGradeAreaPhoto_Photo] FOREIGN KEY ([PhotoId]) REFERENCES [dbo].[MascotPhoto] ([PhotoId])
);


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'1:待機畫面,2:互動後', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'RelMascotGradeAreaPhoto', @level2type = N'COLUMN', @level2name = N'TypeId';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'吉祥物等級範圍-圖片用-關聯表', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'RelMascotGradeAreaPhoto';

