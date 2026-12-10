CREATE TABLE [dbo].[Currency] (
    [CurrencyId] INT           NOT NULL,
    [Type]       NVARCHAR (50) NOT NULL,

    CONSTRAINT [PK_Currency] PRIMARY KEY CLUSTERED ([CurrencyId] ASC),
    CONSTRAINT [Currency_Description_Unique] UNIQUE NONCLUSTERED ([Type] ASC)
);



