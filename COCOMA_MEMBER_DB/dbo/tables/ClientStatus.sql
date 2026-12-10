CREATE TABLE [dbo].[ClientStatus] (
    [ClientStatusId] INT           NOT NULL,
    [TypeName]       NVARCHAR (50) NULL,
    CONSTRAINT [PK_ClientStatus] PRIMARY KEY CLUSTERED ([ClientStatusId] ASC)
);

