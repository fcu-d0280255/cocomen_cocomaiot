CREATE TABLE [dbo].[PrizeRuleType]
(
	[PrizeRuleTypeId]	INT			IDENTITY (1, 1) NOT NULL,
    [TypeName]			NVARCHAR(50)	NULL,
    CONSTRAINT [PK_PrizeRuleType] PRIMARY KEY CLUSTERED ([PrizeRuleTypeId] ASC)
)

GO
EXEC sp_addextendedproperty @name = N'MS_Description',
    @value = N'哪種遊戲商品的標示name',
    @level0type = N'SCHEMA',
    @level0name = N'dbo',
    @level1type = N'TABLE',
    @level1name = N'PrizeRuleType',
    @level2type = N'COLUMN',
    @level2name = N'TypeName'