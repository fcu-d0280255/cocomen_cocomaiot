CREATE TABLE [dbo].[IssueTicket]
(
	[Id] 	BIGINT	IDENTITY (1, 1) NOT NULL PRIMARY KEY, 
	[IssueGUID]	UNIQUEIDENTIFIER		NOT NULL,
    [MemberAccount] NVARCHAR(50) NOT NULL, 
    [Mail] NVARCHAR(50) NULL, 
    [CategoryId] INT NOT NULL, 
    [Content] NVARCHAR(500) NOT NULL, 
    [Status] INT NOT NULL DEFAULT 0, 
    [InCharge] NVARCHAR(50) NULL, 
    [CreateDateTime] DATETIME NOT NULL, 
    [UpdateDateTime] DATETIME NULL,
	[Memo] NVARCHAR(50) NULL, 
    CONSTRAINT [FK_IssueTicket_IssueCategoryId] FOREIGN KEY ([CategoryId]) REFERENCES [dbo].[IssueCategory] ([Id]),
	CONSTRAINT [FK_IssueTicket_IssueStatusId] FOREIGN KEY ([Status]) REFERENCES [dbo].[IssueStatus] ([Id])
)
