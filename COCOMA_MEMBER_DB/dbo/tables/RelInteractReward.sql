CREATE TABLE [dbo].[RelInteractReward] (
    [InteractId]       UNIQUEIDENTIFIER NOT NULL,
    [InteractDefineId] UNIQUEIDENTIFIER NOT NULL,
    CONSTRAINT [PK_RelInteracReward] PRIMARY KEY CLUSTERED ([InteractId] ASC, [InteractDefineId] ASC),
    CONSTRAINT [FK_RelInteracReward_Interact] FOREIGN KEY ([InteractId]) REFERENCES [dbo].[Interact] ([InteractId]),
    CONSTRAINT [FK_RelInteracReward_InteractReward] FOREIGN KEY ([InteractDefineId]) REFERENCES [dbo].[InteractReward] ([InteractDefineId])
);

