CREATE TABLE [dbo].[Clients] (
    [ClientId]          BIGINT   IDENTITY(1,1)   NOT NULL,
	[ClientGUID]		uniqueidentifier,
    [TaxId]             NVARCHAR (50) NULL,
    [ClientAliasesName] NVARCHAR (50) NULL,
    [Telephone]         NVARCHAR (15) NULL,
    [Fax]               NVARCHAR (15) NULL,
    [Name]              NVARCHAR (50) NULL,
    [Layer]             INT           NOT NULL,
	[ClientType]		NVARCHAR (30)  NULL,
	[Memo]				NVARCHAR (200) NULL,
    [ParentClientId]    BIGINT        NULL,
    [Creator]           NVARCHAR (50) NOT NULL,
    [CreateDateTime]    DATETIME      NOT NULL,
    [Updator]           NVARCHAR (50) NULL,
    [UpdateDateTime]    DATETIME      NULL,
    CONSTRAINT [PK_Clients] PRIMARY KEY CLUSTERED ([ClientId] ASC),
    CONSTRAINT [FK_Clients_Clients1] FOREIGN KEY ([ParentClientId]) REFERENCES [dbo].[Clients] ([ClientId])
);

