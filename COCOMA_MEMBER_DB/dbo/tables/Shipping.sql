CREATE TABLE [dbo].[Shipping]
(
	[Id]					BIGINT					IDENTITY (1, 1) NOT NULL,
    [GUID]					UNIQUEIDENTIFIER		NOT NULL,
	[ShippingName]			NVARCHAR(50)		    NULL,
    [ShippingContactPhone]	VARCHAR(15)			    NULL, 
    [ShippingWebSite]		NVARCHAR(150)		    NULL, 
	[CreateDateTime]		DATETIME				NOT NULL, 
    [UpdateDateTime]		DATETIME				NULL,
    CONSTRAINT [PK_Shipping] PRIMARY KEY ([Id]),
)
