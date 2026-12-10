CREATE TABLE [dbo].[ManagersLocations]
(
	[RManagerId] BIGINT NOT NULL,
    [RLocationId] BIGINT NOT NULL,
    CONSTRAINT [PK_ManagersLocations] PRIMARY KEY CLUSTERED ([RManagerId] ASC, [RLocationId] ASC),
    CONSTRAINT [FK_ManagersLocations_ManagerId] FOREIGN KEY ([RManagerId]) REFERENCES [dbo].[Managers] ([ManagerId]) ON DELETE CASCADE,
    CONSTRAINT [FK_ManagersLocations_LocationId] FOREIGN KEY ([RLocationId]) REFERENCES [dbo].[StoreLocations] ([LocationId]) ON DELETE CASCADE
)
