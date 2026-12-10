CREATE TABLE [dbo].[DevicesClientsRegister] (
    [RClientId] BIGINT NOT NULL,
    [RDeviceId] BIGINT NOT NULL,
    CONSTRAINT [PK_DevicesClientsRegister] PRIMARY KEY CLUSTERED ([RClientId] ASC, [RDeviceId] ASC),
    CONSTRAINT [FK_DevicesClientsRegister_Clients] FOREIGN KEY ([RClientId]) REFERENCES [dbo].[Clients] ([ClientId]) ON DELETE CASCADE,
    CONSTRAINT [FK_DevicesClientsRegister_Devices] FOREIGN KEY ([RDeviceId]) REFERENCES [dbo].[Devices] ([DeviceId]) ON DELETE CASCADE
);

