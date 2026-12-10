CREATE TABLE [dbo].[BroadCastRead]
(
	[Id] BIGINT IDENTITY (1, 1) NOT NULL, 
    [MessageId] BIGINT NOT NULL, 
    [Account] NVARCHAR(50) NOT NULL, 
    [CreateDateTime] DATETIME NULL ,
	CONSTRAINT [PK_dbo.BroadCastRead] PRIMARY KEY CLUSTERED ([Id] ASC),
	CONSTRAINT [FK_BroadCastRead_MessageId] FOREIGN KEY ([MessageId]) REFERENCES [dbo].[MemberMessage] ([Id])

)
