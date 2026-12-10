CREATE TABLE [dbo].[Member] (
    [MemberId]       BIGINT           IDENTITY (1, 1) NOT NULL,
    [MemberGuid]     UNIQUEIDENTIFIER NULL,
    [Account]        NVARCHAR (50)    NOT NULL,
    [BirthDay]       DATETIME         NULL,
    [Gender]         INT              NULL,
    [Name]           NVARCHAR (20)    NULL,
    [NickName]       NVARCHAR (20)    NULL,
	[Photo]          NVARCHAR (255)   NULL,
    [CreateDateTime] DATETIME         NOT NULL,
    [UpdateDateTime] DATETIME         NULL,
    [CumNum]         INT              CONSTRAINT [DF_Member_CumNum] DEFAULT ((0)) NOT NULL,
	[PushToken]      NVARCHAR (300)   NULL,
    [Status] INT NULL, 
    CONSTRAINT [PK_Member] PRIMARY KEY CLUSTERED ([MemberId] ASC)
);






