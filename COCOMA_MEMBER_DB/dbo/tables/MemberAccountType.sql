CREATE TABLE [dbo].[MemberAccountType] (
    [AccountTypeId]   INT           NOT NULL,
    [AccountTypeName] NVARCHAR (50) NULL,
    CONSTRAINT [PK_AccountType] PRIMARY KEY CLUSTERED ([AccountTypeId] ASC)
);

