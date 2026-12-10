CREATE TABLE [dbo].[SerialNumberList]
(
	[Id] BIGINT IDENTITY (1, 1) NOT NULL, 
	[RecordGuid] UNIQUEIDENTIFIER NULL, 
    [IsVirtual] BIT NOT NULL, 
    [PrizeGuid] UNIQUEIDENTIFIER NOT NULL, 
    [SerialNumber] NCHAR(100) NULL, 
	[PassWord] NCHAR(100) NULL,
    [CreateDateTime] DATETIME NOT NULL, 
    [UpdateDateTime] DATETIME NULL, 
     
    CONSTRAINT [PK_dbo.SerialNumberList] PRIMARY KEY CLUSTERED ([Id] ASC),
)

GO
EXEC sp_addextendedproperty @name = N'MS_Description',
    @value = N'序號',
    @level0type = N'SCHEMA',
    @level0name = N'dbo',
    @level1type = N'TABLE',
    @level1name = N'SerialNumberList',
    @level2type = N'COLUMN',
    @level2name = N'SerialNumber'
GO
EXEC sp_addextendedproperty @name = N'MS_Description',
    @value = N'密碼',
    @level0type = N'SCHEMA',
    @level0name = N'dbo',
    @level1type = N'TABLE',
    @level1name = N'SerialNumberList',
    @level2type = N'COLUMN',
    @level2name = N'PassWord'