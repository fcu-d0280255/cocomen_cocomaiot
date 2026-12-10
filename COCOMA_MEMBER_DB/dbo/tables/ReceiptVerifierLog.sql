CREATE TABLE [dbo].[ReceiptVerifierLog]
(
	[Id] INT IDENTITY (1, 1) NOT NULL, 
    [Title] NVARCHAR(MAX) NULL, 
    [Description] NVARCHAR(MAX) NULL, 
    [Comment] NVARCHAR(MAX) NULL, 
    [Status] NVARCHAR(MAX) NULL, 
    [CreateDateTime] DATETIME NULL
	 CONSTRAINT [PK_ReceiptVerifierLog] PRIMARY KEY CLUSTERED ([Id] ASC)
);
