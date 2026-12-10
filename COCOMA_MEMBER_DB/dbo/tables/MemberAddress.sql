CREATE TABLE [dbo].[MemberAddress]
(
	[Id]				BIGINT IDENTITY (1, 1)    NOT NULL,
    [MemberId]			BIGINT					  NOT NULL, 
    [ContactName]		NVARCHAR(20)			  NOT NULL, 
    [ContactPhone]		VARCHAR(15)				  NOT NULL, 
	[PostalCode]		NVARCHAR(10)			  NOT NULL,  
    [ContactAddress]	NVARCHAR(50)			  NOT NULL, 
    [CreateDateTime]	DATETIME				  NOT NULL, 
    [UpdateDateTime]	DATETIME		          NULL,
    CONSTRAINT [PK_MemberAddress] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_MemberAdress_MemberId] FOREIGN KEY ([MemberId]) REFERENCES [dbo].[Member] ([MemberId]) ON DELETE CASCADE
)
