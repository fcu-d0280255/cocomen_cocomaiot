CREATE TABLE [dbo].[ApiTable] (
    [Id]            BIGINT         IDENTITY (1, 1) NOT NULL,
    [ResultCode]    NVARCHAR (50)  NOT NULL,
    [ResultMessage] NVARCHAR (200) NOT NULL,
    CONSTRAINT [PK_ApiTable] PRIMARY KEY CLUSTERED ([Id] ASC)
);






GO
EXECUTE sp_addextendedproperty @name = N'MS_Description', @value = N'例外錯誤', @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'ApiTable';



