CREATE TABLE [dbo].[PrizeBundleRelationship]
(
	[Id] BIGINT  IDENTITY (1, 1) NOT NULL,
	[BundleId] BIGINT NOT NULL, 
    [PrizeGuid] UNIQUEIDENTIFIER NOT NULL, 
    [CreateDateTime] DATETIME NULL, 
    [UpdateDateTime] DATETIME NULL, 
    [IsMain] BIT NOT NULL DEFAULT ((0)), 
    [Publish] BIT NOT NULL DEFAULT ((0)), 
    CONSTRAINT [PK_PrizeBundleRelationship] PRIMARY KEY CLUSTERED ([Id] ASC),
	CONSTRAINT [FK_PrizeBundleRelationship_PrizeBundleInfo] FOREIGN KEY ([BundleId]) REFERENCES [dbo].[PrizeBundleInfo] ([Id])
)

GO
EXEC sp_addextendedproperty @name = N'MS_Description',
    @value = N'是否為主要獎品，當使用者得到此獎品時判斷是否有多選一功能',
    @level0type = N'SCHEMA',
    @level0name = N'dbo',
    @level1type = N'TABLE',
    @level1name = N'PrizeBundleRelationship',
    @level2type = N'COLUMN',
    @level2name = N'IsMain'