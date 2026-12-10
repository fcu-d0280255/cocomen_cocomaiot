CREATE TABLE [dbo].[MallPrizeExtension] (
    [Id]             BIGINT         NOT NULL,
    [Price]          INT            CONSTRAINT [DF_MallPrizeExtension_Price] DEFAULT ((0)) NOT NULL,
    [ExtraFee]       INT            CONSTRAINT [DF_MallPrizeExtension_ExtraFee] DEFAULT ((0)) NOT NULL,
    [Specification]  NVARCHAR (MAX) NULL,
    [ThumbnailIndex] INT            CONSTRAINT [DF_MallPrizeExtension_ThumbnailIndex] DEFAULT ((-1)) NOT NULL,
    [SortWeight] BIGINT NOT NULL DEFAULT ((0)), 
    [ShippingDepositFee] INT NOT NULL DEFAULT ((0)), 
    [CoinServiceCharge] INT NOT NULL DEFAULT ((0)), 
    [DepositServiceCharge] INT NOT NULL DEFAULT ((0)), 
    CONSTRAINT [PK_MallPrizeExtension] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_MallPrizeExtension_Prize] FOREIGN KEY ([Id]) REFERENCES [dbo].[Prize] ([Id])
);



