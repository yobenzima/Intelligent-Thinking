SET NOCOUNT ON;
SET XACT_ABORT ON;

IF OBJECT_ID(N'dbo.AspNetUsers', N'U') IS NULL
    THROW 50001, 'AspNetUsers table not found in current database.', 1;

IF COL_LENGTH(N'dbo.AspNetUsers', N'AvatarUrl') IS NULL
BEGIN
    ALTER TABLE dbo.AspNetUsers
    ADD AvatarUrl NVARCHAR(1024) NULL;
END;

SELECT TOP (1)
    ColumnName = c.name,
    DataType = t.name,
    MaxLength = c.max_length,
    IsNullable = c.is_nullable
FROM sys.columns c
INNER JOIN sys.types t ON t.user_type_id = c.user_type_id
WHERE c.object_id = OBJECT_ID(N'dbo.AspNetUsers')
  AND c.name = N'AvatarUrl';
