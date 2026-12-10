CREATE TABLE [dbo].[TestLog] (
    [Id]             INT            IDENTITY (1, 1) NOT NULL,
    [Title]          NVARCHAR (MAX) NULL,
    [Description]    NVARCHAR (MAX) NULL,
    [Comment]        NVARCHAR (MAX) NULL,
    [CreateDateTime] DATETIME       NULL,
    CONSTRAINT [PK_TestLog] PRIMARY KEY CLUSTERED ([Id] ASC)
);

