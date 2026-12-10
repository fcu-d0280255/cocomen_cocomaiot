CREATE TABLE [dbo].[Client] (
    [ClientId]          BIGINT           IDENTITY (1, 1) NOT NULL,
    [ClientGUID]        UNIQUEIDENTIFIER NULL,
    [Account]           NVARCHAR (15)    NOT NULL,
    [TaxId]             NVARCHAR (50)    NULL,
    [ClientAliasesName] NVARCHAR (50)    NULL,
    [Telephone]         NVARCHAR (15)    NULL,
    [Fax]               NVARCHAR (15)    NULL,
    [Name]              NVARCHAR (50)    NULL,
    [Layer]             INT              NOT NULL,
    [ClientType]        INT              NULL,
    [Town]              NVARCHAR (10)    NULL,
    [City]              NVARCHAR (10)    NULL,
    [BusinessHours]     NVARCHAR (50)    NULL,
    [LocationAddress]   NVARCHAR (100)   NULL,
    [Longitude]         FLOAT (53)       NULL,
    [Latitude]          FLOAT (53)       NULL,
    [Memo]              NVARCHAR (200)   NULL,
    [ParentClientId]    BIGINT           NULL,
    [Creator]           NVARCHAR (50)    NOT NULL,
    [CreateDateTime]    DATETIME         NOT NULL,
    [Updator]           NVARCHAR (50)    NULL,
    [UpdateDateTime]    DATETIME         NULL,
    [ClientStatusId]    INT              NULL,
    [IsOnSite]          BIT              NULL,
    [Email]             NVARCHAR (50)    NULL,
    [FinancialCode]     VARCHAR (7)      NULL,
    [BankAccount]       VARCHAR (14)     NULL,
    [CompanyNo]         VARCHAR (4)      NULL,
    [IDN]               VARCHAR (16)     NULL,
    [ManagerSeparated] BIT NOT NULL DEFAULT 0, 
    CONSTRAINT [PK_Client] PRIMARY KEY CLUSTERED ([ClientId] ASC),
    CONSTRAINT [FK_Client_ClientStatusId] FOREIGN KEY ([ClientStatusId]) REFERENCES [dbo].[ClientStatus] ([ClientStatusId]) ON DELETE CASCADE,
    CONSTRAINT [FK_Client_ParentClient] FOREIGN KEY ([ParentClientId]) REFERENCES [dbo].[Client] ([ClientId])
);








GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'0=成功;1=審核中;2=停權', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'Client', @level2type = N'COLUMN', @level2name = N'ClientStatusId';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'統編或身份證', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'Client', @level2type = N'COLUMN', @level2name = N'IDN';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'收款人帳號所屬銀行財政部代號', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'Client', @level2type = N'COLUMN', @level2name = N'FinancialCode';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'企業編號(台中銀行編定賦予)', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'Client', @level2type = N'COLUMN', @level2name = N'CompanyNo';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'收款人帳號', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'Client', @level2type = N'COLUMN', @level2name = N'BankAccount';


GO
EXEC sp_addextendedproperty @name = N'MS_Description',
    @value = N'子帳號獨立',
    @level0type = N'SCHEMA',
    @level0name = N'dbo',
    @level1type = N'TABLE',
    @level1name = N'Client',
    @level2type = N'COLUMN',
    @level2name = N'ManagerSeparated'