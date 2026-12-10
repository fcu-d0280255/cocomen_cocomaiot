CREATE TABLE [dbo].[ActSequences] (
    [SeqName]  NVARCHAR (50) NOT NULL,
    [TheDate]  DATE          NOT NULL,
    [Seed]     INT           DEFAULT ((0)) NOT NULL,
    [Incr]     INT           DEFAULT ((0)) NOT NULL,
    [CurrVal]  INT           DEFAULT ((0)) NOT NULL,
    [Creater]  VARCHAR (20)  DEFAULT ('System') NOT NULL,
    [CreateDT] DATETIME      DEFAULT (getdate()) NOT NULL,
    [Updater]  VARCHAR (20)  DEFAULT ('System') NOT NULL,
    [UpdateDT] DATETIME      DEFAULT (getdate()) NOT NULL,
    CONSTRAINT [PK_ActSequences] PRIMARY KEY CLUSTERED ([SeqName] ASC, [TheDate] ASC)
);

