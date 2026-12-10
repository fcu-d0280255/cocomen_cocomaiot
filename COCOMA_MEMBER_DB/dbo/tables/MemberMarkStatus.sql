CREATE TABLE [dbo].[MemberMarkStatus]
(
	[Id] INT NOT NULL PRIMARY KEY, 
    [StatusName] NVARCHAR(50) NOT NULL
)

GO
EXEC sp_addextendedproperty @name = N'MS_Description',
    @value = N'會員標記狀態name',
    @level0type = N'SCHEMA',
    @level0name = N'dbo',
    @level1type = N'TABLE',
    @level1name = N'MemberMarkStatus',
    @level2type = N'COLUMN',
    @level2name = N'StatusName'