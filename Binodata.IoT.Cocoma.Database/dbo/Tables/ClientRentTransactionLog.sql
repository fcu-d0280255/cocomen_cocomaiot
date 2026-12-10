CREATE TABLE [dbo].[ClientRentTransactionRecord] (
    [TransactionId]  BIGINT   IDENTITY(1,1)  NOT NULL,
	[ClientId]       BIGINT   NOT NULL,
	[Price]			 INT	  NOT NULL,
	[FinalMonthlyPayDay] INT  NOT NULL,
    [PayMonth]       INT      NULL,
    [PayDay]         INT      NULL,
    [PayYear]        INT      NULL,
    [CreateDateTime]	 DATETIME NOT NULL,
	[UpdateDateTime]	 DATETIME NULL,
    [PayStatus]      INT      NOT NULL,
    CONSTRAINT [PK_ClientRentTransactionLog] PRIMARY KEY CLUSTERED ([TransactionId] ASC)
);

