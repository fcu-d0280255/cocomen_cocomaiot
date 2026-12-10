CREATE TABLE [dbo].[DepositTaskLog]
(
	[LogId]			      NVARCHAR (50) NOT NULL,
	[TaskId]			  NVARCHAR (50) NOT NULL,
	[StatusId]			  INT			NOT NULL,
	[CreateDateTime]	  DATETIME      NOT NULL,
	
	CONSTRAINT [PK_DepositTaskLog] PRIMARY KEY CLUSTERED ([LogId] DESC),
	CONSTRAINT [FK_DepositTaskLog] FOREIGN KEY ([TaskId]) REFERENCES [dbo].[DepositTask] ([TaskId]) ON DELETE CASCADE
)
