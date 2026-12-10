CREATE TABLE [dbo].[ReservationPlace]
(
	[Id] BIGINT IDENTITY (1, 1) NOT NULL ,
	[Name] NVARCHAR(50) NULL, 
    [Address] NVARCHAR(MAX) NULL, 
    [Longitude] FLOAT NULL, 
    [Latitude] FLOAT NULL, 
    [IsPublish] BIT NOT NULL DEFAULT 1, 
    CONSTRAINT [PK_dbo.ReservationPlace] PRIMARY KEY CLUSTERED ([Id] ASC)
)
