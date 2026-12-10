CREATE TABLE [dbo].[SharedReward](
	[Id]   INT  NOT NULL,
    [TypeName] NVARCHAR (50) NOT NULL,
    [LayerSR] INT NOT NULL, 
    [UpperLayerSR] INT NOT NULL, 
    CONSTRAINT [PK_SharedReward] PRIMARY KEY CLUSTERED ([Id] ASC)
);