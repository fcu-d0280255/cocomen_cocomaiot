CREATE TABLE [dbo].[DeviceTransaction] (
    [TransactionId]    NVARCHAR (50) NOT NULL,
    [DeviceId]         BIGINT        NOT NULL,
	[DeviceMacAddress]        NVARCHAR (50)  NULL,
    [TransactionType]  INT           NOT NULL,
    [TransactionYear]  INT           NOT NULL,
    [TransactionMonth] INT           NOT NULL,
    [TransactionDay]   INT           NOT NULL,
    CONSTRAINT [PK_DeviceTransaction] PRIMARY KEY CLUSTERED ([TransactionId] ASC)
);

