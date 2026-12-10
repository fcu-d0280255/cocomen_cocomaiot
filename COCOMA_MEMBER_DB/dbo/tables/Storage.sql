CREATE TABLE [dbo].[Storage] (
    [FileName]       NVARCHAR(255)  NOT NULL,
	[Base64]	  VARCHAR(MAX) NOT NULL,
    [CreateDateTime]  DATETIME NULL,
    [UpdateDateTime]  DATETIME NULL,
    CONSTRAINT [PK_Storage] PRIMARY KEY CLUSTERED ([FileName]),
);

