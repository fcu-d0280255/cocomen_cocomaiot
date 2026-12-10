CREATE TABLE [dbo].[ReservationSettingDateTime]
(
	[Id] BIGINT IDENTITY (1, 1) NOT NULL , 
	
	[ReservatitionTime] DATETIME NULL, 
    [ReservationPlaceId] BIGINT NOT NULL, 
    [IsPublish] BIT NOT NULL DEFAULT 0, 
    CONSTRAINT [PK_dbo.ReservationSettingDateTime] PRIMARY KEY CLUSTERED ([Id] ASC),
	CONSTRAINT [FK_ReservationSettingDateTime_ReservationPlace] FOREIGN KEY ([ReservationPlaceId]) REFERENCES [dbo].[ReservationPlace] ([Id]),
    
)
