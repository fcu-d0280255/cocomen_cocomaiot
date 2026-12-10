CREATE TABLE [dbo].[ManagementStatus] (
    [ManagementStatusId] INT           NOT NULL,
    [StatusDescription]  NVARCHAR (50) NULL,
    CONSTRAINT [PK_ManagementStatus] PRIMARY KEY CLUSTERED ([ManagementStatusId] ASC)
);

