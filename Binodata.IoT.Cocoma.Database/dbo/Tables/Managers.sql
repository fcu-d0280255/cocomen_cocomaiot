CREATE TABLE [dbo].[Managers] (
    [ManagerId]       BIGINT    IDENTITY(1,1)  NOT NULL,
	[ManagerGUID]	  uniqueidentifier,
    [ClientId]        BIGINT        NULL,
    [Account]         NVARCHAR (50) NOT NULL,
    [Mail]            NVARCHAR (50) NULL,
    [Name]       NVARCHAR (20) NULL,
    [NickName]        NVARCHAR (20) NULL,
    [CellPhoneNumber] NVARCHAR (20) NULL,
    [AccountType]     INT           NOT NULL,
    [AccountStatus]   INT           NOT NULL,
	[Role]   NVARCHAR (20)           NOT NULL,
    [Creator]         NVARCHAR (50) NOT NULL,
    [CreateDateTime]  DATETIME      NULL,
    [Updator]         NVARCHAR (50) NULL,
    [UpdateDateTime]  DATETIME      NULL,
    CONSTRAINT [PK_Managers] PRIMARY KEY CLUSTERED ([ManagerId] ASC),
    CONSTRAINT [FK_Managers_ClientId] FOREIGN KEY ([ClientId]) REFERENCES [dbo].[Clients] ([ClientId]),
    UNIQUE NONCLUSTERED ([Account] ASC)
);

