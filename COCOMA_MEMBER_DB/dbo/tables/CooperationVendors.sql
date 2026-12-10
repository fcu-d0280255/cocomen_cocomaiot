CREATE TABLE [dbo].[CooperationVendors] (
    [LocationId]       BIGINT IDENTITY(1,1) NOT NULL,
	[LocationGUID]	   uniqueidentifier,
    [LocationCode]     NVARCHAR (50)  NOT NULL,
	[City]			   NVARCHAR (10)  NULL,
	[Town]			   NVARCHAR (10)  NULL,
	[BusinessHours]		NVARCHAR (50)  NULL,
    [LocationAddress]  NVARCHAR (100) NULL,
    [Longitude]        FLOAT (53)     NULL,
    [Latitude]         FLOAT (53)     NULL,
	[Memo]		NVARCHAR (500)  NULL,
    [Creator]          NVARCHAR (50)  NOT NULL,
    [CreateDateTime]   DATETIME       NULL,
    [Updator]          NVARCHAR (50)  NULL,
    [UpdateDateTime]   DATETIME       NULL,
    CONSTRAINT [PK_StoreLocations] PRIMARY KEY CLUSTERED ([LocationId] ASC)
   );

