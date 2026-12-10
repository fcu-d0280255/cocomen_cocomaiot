CREATE TABLE [dbo].[PrizeBundleInfo]
(
	[Id] BIGINT  IDENTITY (1, 1) NOT NULL,
	[Title] NVARCHAR(100) NULL, 
    [Name] NVARCHAR(100) NULL, 
    [Description] NVARCHAR(MAX) NULL,
    [CreateDateTime] DATETIME NULL, 
    [UpdateDateTime] DATETIME NULL, 
    CONSTRAINT [PK_PrizeBundleInfo] PRIMARY KEY CLUSTERED ([Id] ASC),
)
