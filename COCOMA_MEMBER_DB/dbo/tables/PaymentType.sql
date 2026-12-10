CREATE TABLE [dbo].[PaymentType] (
    [Id]   INT  NOT NULL,
    [TypeName] NVARCHAR (50) NOT NULL,
    [SpGatwayCode] VARCHAR(10) NOT NULL, 
    CONSTRAINT [PK_PaymentType] PRIMARY KEY CLUSTERED ([Id] ASC)
);

