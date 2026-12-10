CREATE TABLE [dbo].[ReservationPrizeSetting]
(
	[Id] BIGINT  IDENTITY (1, 1) NOT NULL,
	
	[PrizeGuid] UNIQUEIDENTIFIER NOT NULL, 
    [PlaceId] BIGINT NOT NULL, 
    [CreateDateTime] DATETIME NOT NULL, 
    [IsPulish] BIT NOT NULL DEFAULT 0, 
    CONSTRAINT [PK_ReservationPrizeSetting] PRIMARY KEY CLUSTERED ([Id] ASC),
	CONSTRAINT [FK_ReservationPrizeSetting_ReservationPlace] FOREIGN KEY ([PlaceId]) REFERENCES [dbo].[ReservationPlace] ([Id]),
    
)
