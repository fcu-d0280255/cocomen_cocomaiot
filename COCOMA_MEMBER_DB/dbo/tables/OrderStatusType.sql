CREATE TABLE [dbo].[OrderStatusType] (
    [Id]   INT  NOT NULL,
    [TypeName] NVARCHAR (50) NOT NULL,
    CONSTRAINT [PK_OrderStatusType] PRIMARY KEY CLUSTERED ([Id] ASC)
);

