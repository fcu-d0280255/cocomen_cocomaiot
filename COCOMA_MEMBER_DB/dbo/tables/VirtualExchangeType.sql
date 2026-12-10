CREATE TABLE [dbo].[VirtualExchangeType]
(
	[Id] INT NOT NULL PRIMARY KEY, 
    [TypeName] NVARCHAR(50) NULL
)

GO
EXEC sp_addextendedproperty @name = N'MS_Description',
    @value = N'虛擬禮物獲得方式',
    @level0type = N'SCHEMA',
    @level0name = N'dbo',
    @level1type = N'TABLE',
    @level1name = N'VirtualExchangeType',
    @level2type = N'COLUMN',
    @level2name = N'TypeName'