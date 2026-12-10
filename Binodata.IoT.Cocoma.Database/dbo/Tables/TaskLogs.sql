CREATE TABLE [dbo].[TaskLogs] (
    [TaskId]         NVARCHAR (50)  NOT NULL,
    [TaskType]       INT            NOT NULL,
    [LogContent]     NVARCHAR (200) NULL,
    [DeviceId]       BIGINT         NULL,
	[DeviceMacAddress]   NVARCHAR (50)  NULL,
    [MemberAccount]  NVARCHAR (50)  NULL,
    [TaskStatusCode] NVARCHAR (10)  NULL,
    [CreateDateTime] NCHAR (10)     NULL,
	
    CONSTRAINT [PK_TaskLogs] PRIMARY KEY CLUSTERED ([TaskId] ASC)
);

