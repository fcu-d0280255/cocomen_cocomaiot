CREATE TABLE [dbo].[LvlMap] (
    [Lvl]         INT NOT NULL,
    [BallUpper]   INT NOT NULL,
    [CumNum]      INT NOT NULL,
    [MascotUpper] INT NULL,
    CONSTRAINT [PK_LvlMap] PRIMARY KEY CLUSTERED ([Lvl] ASC)
);



