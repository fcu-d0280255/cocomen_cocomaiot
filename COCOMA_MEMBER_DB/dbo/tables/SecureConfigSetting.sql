CREATE TABLE [dbo].[SecureConfigSetting]
(
	[Id]    INT				NOT NULL PRIMARY KEY,
	[key]   NVARCHAR (50)   NOT NULL,
	[Value] NVARCHAR (200)  NOT NULL
)
