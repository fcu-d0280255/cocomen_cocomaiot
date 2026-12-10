CREATE TABLE [dbo].[Ball] (
    [Id]             BIGINT           IDENTITY (1, 1) NOT NULL,
    [GUID]           UNIQUEIDENTIFIER NOT NULL,
    [BallNumber]     INT              NOT NULL,
    [TypeId]         INT              NOT NULL,
    [Value]          INT              NOT NULL,
    [VirtualValue]   INT              DEFAULT ((0)) NOT NULL,
    [CreateDateTime] DATETIME         NOT NULL,
    [UpdateDateTime] DATETIME         NULL,
    CONSTRAINT [PK_Ball] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_Ball_TypeId] FOREIGN KEY ([TypeId]) REFERENCES [dbo].[BallPrizeType] ([Id]),
    CONSTRAINT [Ball_unique] UNIQUE NONCLUSTERED ([BallNumber] ASC)
);




GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'Ball', @level2type = N'COLUMN', @level2name = N'TypeId';


GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'Ball', @level2type = N'COLUMN', @level2name = N'BallNumber';

