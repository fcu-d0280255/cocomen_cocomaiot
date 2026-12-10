CREATE TABLE [dbo].[VirtualExchangeStatus]
(
	[Id] INT NOT NULL PRIMARY KEY, 
    [StatusName] NVARCHAR(50) NULL
)

GO
EXEC sp_addextendedproperty @name = N'MS_Description',
    @value = N'虛擬禮物是否使用',
    @level0type = N'SCHEMA',
    @level0name = N'dbo',
    @level1type = N'TABLE',
    @level1name = N'VirtualExchangeStatus',
    @level2type = N'COLUMN',
    @level2name = N'StatusName'