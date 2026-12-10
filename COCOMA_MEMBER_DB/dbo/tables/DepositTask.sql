CREATE TABLE [dbo].[DepositTask]
(
	[TaskId]			  NVARCHAR (50)		NOT NULL,
	[TaskGUID]            UNIQUEIDENTIFIER  NULL,
	[DepositTypeId]	      INT			    NULL,
	[MemberAccount]		  NVARCHAR (50)		NULL,
	[StoreGUID]			  UNIQUEIDENTIFIER  NOT NULL,
	[StatusId]			  INT				NOT NULL,
	[Income]			  INT				NULL,
	[Deposit]			  INT				NOT NULL,
	[Updator]			  NVARCHAR (50)		NULL,
	[CreateDateTime]	  DATETIME			NOT NULL,
	[UpdateDateTime]	  DATETIME			NOT NULL,
	[DueDateTime]	      DATETIME			NULL,
	[CurrencyId] INT NOT NULL DEFAULT 2, 

    CONSTRAINT [PK_DepositTask] PRIMARY KEY CLUSTERED ([TaskId] DESC),
	CONSTRAINT [FK_DepositTask_StatusId] FOREIGN KEY ([StatusId]) REFERENCES [dbo].[APPStatus] ([Id]),
	CONSTRAINT [FK_DepositTask_DepositTypeId] FOREIGN KEY ([DepositTypeId]) REFERENCES [dbo].[DepositType] ([Id]),
	CONSTRAINT [FK_DepositTask_Currency] FOREIGN KEY ([CurrencyId]) REFERENCES [dbo].[Currency] ([CurrencyId])

)
