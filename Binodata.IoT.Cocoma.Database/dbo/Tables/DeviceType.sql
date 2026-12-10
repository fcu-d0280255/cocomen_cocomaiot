CREATE TABLE [dbo].[DeviceType] (
    [DeviceIdType]   INT           NOT NULL,
    [DeviceTypeName] NVARCHAR (50) NOT NULL,
    CONSTRAINT [PK_DeviceType] PRIMARY KEY CLUSTERED ([DeviceIdType] ASC)
);

