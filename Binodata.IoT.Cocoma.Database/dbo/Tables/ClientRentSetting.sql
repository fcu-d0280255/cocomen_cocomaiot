CREATE TABLE [dbo].[ClientRentSetting] (
    [ClientId]           BIGINT        NOT NULL,
    [FinalMonthlyPayDay] INT           NOT NULL,
    [PayTWD]             INT           NOT NULL,
	[PayType]			 INT		   NULL,
	[CreateDateTime]     DATETIME	   NOT NULL,
	[UpdateDateTime]     DATETIME	   NULL,
    CONSTRAINT [PK_ClientRentSetting] PRIMARY KEY CLUSTERED ([ClientId] ASC),
    CONSTRAINT [FK_ClientRentSetting_ClientId] FOREIGN KEY ([ClientId]) REFERENCES [dbo].[Clients] ([ClientId])
);

