CREATE TABLE [dbo].[MascotGrade] (
    [GradeId] UNIQUEIDENTIFIER CONSTRAINT [DF_MascotInstance_MascotInstanceId] DEFAULT (newid()) NOT NULL,
    [Grade]   INT              CONSTRAINT [DF_MascotInstance_Grade] DEFAULT ((1)) NOT NULL,
    [Hp]      INT              CONSTRAINT [DF_MascotInstance_Hp] DEFAULT ((150)) NOT NULL,
    [Exp]     INT              CONSTRAINT [DF_MascotInstance_Exp] DEFAULT ((100)) NOT NULL,
    CONSTRAINT [PK_MascotInstance] PRIMARY KEY CLUSTERED ([GradeId] ASC)
);


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'下一級所需經驗值', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'MascotGrade', @level2type = N'COLUMN', @level2name = N'Exp';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'Hp', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'MascotGrade', @level2type = N'COLUMN', @level2name = N'Hp';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'等級', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'MascotGrade', @level2type = N'COLUMN', @level2name = N'Grade';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'key', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'MascotGrade', @level2type = N'COLUMN', @level2name = N'GradeId';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'吉祥物升級所需表', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'MascotGrade';

