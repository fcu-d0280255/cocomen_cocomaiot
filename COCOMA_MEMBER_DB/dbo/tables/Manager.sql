CREATE TABLE [dbo].[Manager] (
    [Id]       BIGINT    IDENTITY(1,1)  NOT NULL,
	[GUID]	  uniqueidentifier NOT NULL,
	[ClientId]        BIGINT        NOT NULL,
    [Account]         NVARCHAR (50) NOT NULL,
	[AccountType]     INT           NOT NULL,
    [Mail]            NVARCHAR (50) NULL,
    [Name]       NVARCHAR (20) NULL,
    [NickName]        NVARCHAR (20) NULL,
    [CellPhoneNumber] NVARCHAR (20) NULL,
    [CreateDateTime]  DATETIME      NULL,
    [UpdateDateTime]  DATETIME      NULL,
	[PushToken]       NVARCHAR (300)NULL,
    CONSTRAINT [PK_Managers] PRIMARY KEY CLUSTERED ([Id] ASC),
	CONSTRAINT [FK_Managers_ClientId] FOREIGN KEY ([ClientId]) REFERENCES [dbo].[Client] ([ClientId]),
    UNIQUE NONCLUSTERED ([Account] ASC)
);



