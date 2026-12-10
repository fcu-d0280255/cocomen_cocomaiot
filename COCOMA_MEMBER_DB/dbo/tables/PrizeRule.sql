CREATE TABLE [dbo].[PrizeRule]
(
	[PrizeRuleId]	BIGINT			IDENTITY (1, 1) NOT NULL,
    [RuleTypeId]	INT				NULL, 
    [Condition]	NVARCHAR(200)	NULL, 
    [ImageFileName] NVARCHAR(200)	NULL, 
    [ImageFilePath] NVARCHAR(500)	NULL,
    CONSTRAINT [PK_PrizeRule] PRIMARY KEY CLUSTERED ([PrizeRuleId] ASC),
    CONSTRAINT [FK_PrizeRule_RuleTypeId] FOREIGN KEY ([RuleTypeId]) REFERENCES [dbo].[PrizeRuleType] ([PrizeRuleTypeId]) ON DELETE CASCADE
)

GO
EXEC sp_addextendedproperty @name = N'MS_Description',
    @value = N'遊戲種類Id',
    @level0type = N'SCHEMA',
    @level0name = N'dbo',
    @level1type = N'TABLE',
    @level1name = N'PrizeRule',
    @level2type = N'COLUMN',
    @level2name = N'RuleTypeId'
GO
EXEC sp_addextendedproperty @name = N'MS_Description',
    @value = N'遊戲個規則name',
    @level0type = N'SCHEMA',
    @level0name = N'dbo',
    @level1type = N'TABLE',
    @level1name = N'PrizeRule',
    @level2type = N'COLUMN',
    @level2name = N'Condition'