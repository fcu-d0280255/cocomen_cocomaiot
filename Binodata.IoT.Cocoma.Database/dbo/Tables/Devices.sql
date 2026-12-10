CREATE TABLE [dbo].[Devices] (
    [DeviceId]                BIGINT   IDENTITY(1,1)  NOT NULL,
	[DeviceGUID]			  uniqueidentifier,
	[DeviceContractNumber]	  NVARCHAR (50)  NULL,
    [DeviceMacAddress]        NVARCHAR (50)  NULL,
    [DeviceTypeId]            INT            NULL,
    [Memo]					  NVARCHAR (200) NULL,
    [ActivateStatus]          BIT            NOT NULL,
    [UseStatusId]             INT            NULL,
    [SoftwareUpdateVersionId] NVARCHAR (50)  NULL,
    [Creator]                 NVARCHAR (50)  NOT NULL,
    [CreateDateTime]          DATETIME       NOT NULL,
    [Updator]                 NVARCHAR (50)  NULL,
    [UpdateDateTime]          DATETIME       NULL,
    [LocationId]              BIGINT         NULL,
    CONSTRAINT [PK_Devices] PRIMARY KEY CLUSTERED ([DeviceId] ASC),
    CONSTRAINT [FK_Devices_LocationId] FOREIGN KEY ([LocationId]) REFERENCES [dbo].[StoreLocations] ([LocationId])
);

