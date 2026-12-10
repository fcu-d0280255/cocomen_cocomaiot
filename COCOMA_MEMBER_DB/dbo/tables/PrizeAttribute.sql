CREATE TABLE [dbo].[PrizeAttribute]
(
	[AttributeId]		INT           NOT NULL,
    [AttributeName]		NVARCHAR (50) NULL,
    CONSTRAINT [PK_PrizeAttribute] PRIMARY KEY CLUSTERED ([AttributeId] ASC)
)

GO
EXEC sp_addextendedproperty @name = N'MS_Description',
    @value = N'實虛擬',
    @level0type = N'SCHEMA',
    @level0name = N'dbo',
    @level1type = N'TABLE',
    @level1name = N'PrizeAttribute',
    @level2type = N'COLUMN',
    @level2name = N'AttributeId'
GO
EXEC sp_addextendedproperty @name = N'MS_Description',
    @value = N'name',
    @level0type = N'SCHEMA',
    @level0name = N'dbo',
    @level1type = N'TABLE',
    @level1name = N'PrizeAttribute',
    @level2type = N'COLUMN',
    @level2name = N'AttributeName'