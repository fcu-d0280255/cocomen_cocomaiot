CREATE TABLE [dbo].[AccountStatus] (
    [AccountStatusId]   INT  NOT NULL,
    [AccountStatusName] NVARCHAR (50) NULL,
    CONSTRAINT [PK_AccountStatus] PRIMARY KEY CLUSTERED ([AccountStatusId] ASC)
);

