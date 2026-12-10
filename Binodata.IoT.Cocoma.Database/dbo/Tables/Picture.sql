CREATE TABLE [dbo].[Picture] (
    [Id]             BIGINT         IDENTITY (1, 1) NOT NULL,
    [LocationId]     BIGINT         NULL,
    [FileName]       NVARCHAR (255) NOT NULL,
    [CreateDateTime] DATETIME       NOT NULL,
    CONSTRAINT [PK_Picture] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_StoreLocations_LocationId] FOREIGN KEY ([LocationId]) REFERENCES [dbo].[StoreLocations] ([LocationId]) ON DELETE CASCADE
);

