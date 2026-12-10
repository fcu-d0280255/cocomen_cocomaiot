CREATE TABLE [dbo].[MemberTransCoinLog]
(
	[Id] BIGINT IDENTITY (1, 1) NOT NULL , 
    [GiverAccount] NVARCHAR(50) NOT NULL,
	[GainerAccount] NVARCHAR(50) NOT NULL,
    [Amount] INT Not NULL, 
    [CreateDateTime] DATETIME NULL DEFAULT (getdate()),
    CONSTRAINT [PK_dbo.MemberTransCoinLog] PRIMARY KEY CLUSTERED ([Id] ASC)
)
