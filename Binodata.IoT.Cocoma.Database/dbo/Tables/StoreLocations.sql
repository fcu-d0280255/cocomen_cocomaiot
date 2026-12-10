CREATE TABLE [dbo].[StoreLocations] (
    [LocationId]       BIGINT IDENTITY(1,1) NOT NULL,
	[LocationGUID]	   uniqueidentifier,
    [LocationCode]     NVARCHAR(50)  NULL,
	[City]			   NVARCHAR (10)  NULL,
	[Town]			   NVARCHAR (10)  NULL,
	[BusinessHours]		NVARCHAR (50)  NULL,
    [LocationAddress]  NVARCHAR (100) NULL,
    [Longitude]        FLOAT (53)     NULL,
    [Latitude]         FLOAT (53)     NULL,
	[Memo]		NVARCHAR (500)  NULL,
    [ConfigDiagramURL] NVARCHAR (200) NULL,
    [IsBinding]        BIT            CONSTRAINT [DF_StoreLocations_IsBinding] DEFAULT ((0)) NOT NULL,
    [Creator]          NVARCHAR (50)  NOT NULL,
    [CreateDateTime]   DATETIME       NULL,
    [Updator]          NVARCHAR (50)  NULL,
    [UpdateDateTime]   DATETIME       NULL,
    [Telephone] NVARCHAR(15) NULL, 
    [LocationTypeId] INT NULL, 
    [CityCode] INT NULL, 
    [AreaCode] INT NULL, 
    CONSTRAINT [PK_StoreLocations] PRIMARY KEY CLUSTERED ([LocationId] ASC),
    CONSTRAINT [FK_StroeLocations_LocationTypeId] FOREIGN KEY ([LocationTypeId]) REFERENCES [dbo].[StoreLocationType] ([LocationType]),
	CONSTRAINT [FK_StroeLocations_AreaCode] FOREIGN KEY ([AreaCode]) REFERENCES [dbo].[AreaCode] ([AreaCode]),
	CONSTRAINT [FK_StroeLocations_CityCode] FOREIGN KEY ([CityCode]) REFERENCES [dbo].[CityCode] ([CityCode])
	
   );

