CREATE TABLE [dbo].[LotteryPocket]
(
	[Id]			  BIGINT    IDENTITY(1,1)  NOT NULL,
	[MemberId]		  BIGINT        NOT NULL,
	[StatusId]		  INT           NOT NULL,
	[PrizeTitle]	  NVARCHAR(50)  NULL,
	[Value]			  VARCHAR(20)   NULL,
	[CreateDateTime]  DATETIME      NOT NULL,
	[PrizeDateTime]	  DATETIME      NULL,

	CONSTRAINT [PK_LotteryPocket] PRIMARY KEY CLUSTERED ([Id] ASC),
	CONSTRAINT [FK_LotteryPocket_MemberId] FOREIGN KEY ([MemberId]) REFERENCES [dbo].[Member] ([MemberId]) ON DELETE Cascade,
	CONSTRAINT [FK_LotteryPocket_StatusId] FOREIGN KEY ([StatusId]) REFERENCES [dbo].[LotteryStatus] ([Id]),
)
