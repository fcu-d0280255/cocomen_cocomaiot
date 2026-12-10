CREATE TABLE [dbo].[CommTask] (
    [TaskId]           NVARCHAR (50) NOT NULL,
    [MemberAccount]    NVARCHAR (50) NOT NULL,
    [DeviceMacAddress] NVARCHAR (50) NULL,
    [Status]           INT           NOT NULL,
    [Command]          INT           NOT NULL,
    [Result]           NVARCHAR (50) NULL,
    [CreateDateTime]   DATETIME      NOT NULL,
    [DeviceGuid]       UNIQUEIDENTIFIER NULL,
    CONSTRAINT [PK_CommTask] PRIMARY KEY CLUSTERED ([TaskId] DESC)
);


