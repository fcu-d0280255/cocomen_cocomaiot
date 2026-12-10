CREATE TABLE [dbo].[CommTaskLog]
(
	[LogId]			      NVARCHAR (50) NOT NULL,
	[TaskId]			  NVARCHAR (50) NOT NULL,
	[Status]			  INT  NOT NULL,
	[CreateDateTime]	  DATETIME      NOT NULL,
	CONSTRAINT [PK_CommTaskLog] PRIMARY KEY CLUSTERED ([LogId] DESC),
	CONSTRAINT [FK_CommTask_TaskId] FOREIGN KEY ([TaskId]) REFERENCES [dbo].[CommTask] ([TaskId])
)
