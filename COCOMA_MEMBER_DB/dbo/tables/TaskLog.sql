CREATE TABLE [dbo].[TaskLog]
(
	[LogId] NVARCHAR(50) NOT NULL PRIMARY KEY, 
	[TaskId] BIGINT NOT NULL, 
    [Account] NVARCHAR(50) NOT NULL, 
    [CreateDateTime] DATETIME NOT NULL,
	[Memo] NVARCHAR(50) NULL, 
    CONSTRAINT [FK_TaskLog_TaskId] FOREIGN KEY ([TaskId]) REFERENCES [dbo].[TaskList] ([Id])
)
