CREATE TABLE [dbo].[Picture] (
    [Id]             BIGINT         IDENTITY (1, 1) NOT NULL,
    [PrizeId]        BIGINT         NULL,
    [NewsId]         BIGINT         NULL,
    [ClientId]       BIGINT         NULL,
    [IssueId]        BIGINT         NULL,
    [VirtualId]      BIGINT         NULL,
    [MessageId]      BIGINT         NULL,
    [FileName]       NVARCHAR (255) NOT NULL,
    [CreateDateTime] DATETIME       NOT NULL,
    CONSTRAINT [PK_Picture] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_Client_ClientId] FOREIGN KEY ([ClientId]) REFERENCES [dbo].[Client] ([ClientId]) ON DELETE CASCADE,
    CONSTRAINT [FK_News_NewsId] FOREIGN KEY ([NewsId]) REFERENCES [dbo].[News] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_Picture_MemberMessage] FOREIGN KEY ([MessageId]) REFERENCES [dbo].[MemberMessage] ([Id]),
    CONSTRAINT [FK_Prize_PrizeId] FOREIGN KEY ([PrizeId]) REFERENCES [dbo].[Prize] ([Id]) ON DELETE CASCADE,
	CONSTRAINT [FK_Issue_IssueId] FOREIGN KEY ([IssueId]) REFERENCES [dbo].[IssueTicket] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_VirtualPrize_VirtualId] FOREIGN KEY ([VirtualId]) REFERENCES [dbo].[VirtualPrize] ([Id]) ON DELETE CASCADE
);


