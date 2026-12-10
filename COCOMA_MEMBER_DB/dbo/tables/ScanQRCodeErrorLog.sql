CREATE TABLE [dbo].[ScanQRCodeErrorLog]
(
	[Id] BIGINT IDENTITY (1, 1) NOT NULL,
	[Account] NVARCHAR(50) NOT NULL, 
    [Text] NVARCHAR(MAX) NULL, 
    [CreateDateTime] DATETIME NULL DEFAULT (getdate()), 
    CONSTRAINT [PK_dbo.ScanQRCodeErrorLog] PRIMARY KEY CLUSTERED ([Id] ASC)
)
