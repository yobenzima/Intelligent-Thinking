SET NOCOUNT ON;
SET XACT_ABORT ON;

BEGIN TRY
    BEGIN TRAN;

    DECLARE @DropForeignKeysSql NVARCHAR(MAX) = N'';

    ;WITH FKsToDrop AS
    (
        SELECT
            fk.name AS ForeignKeyName,
            ps.name AS ParentSchemaName,
            pt.name AS ParentTableName
        FROM sys.foreign_keys fk
        INNER JOIN sys.tables pt ON pt.object_id = fk.parent_object_id
        INNER JOIN sys.schemas ps ON ps.schema_id = pt.schema_id
        WHERE fk.referenced_object_id IN
        (
            OBJECT_ID(N'dbo.MenuItems', N'U'),
            OBJECT_ID(N'dbo.Permissions', N'U'),
            OBJECT_ID(N'dbo.RoleMenuItems', N'U'),
            OBJECT_ID(N'dbo.RolePermissions', N'U')
        )
    )
    SELECT @DropForeignKeysSql = STRING_AGG(
        N'ALTER TABLE ' + QUOTENAME(ParentSchemaName) + N'.' + QUOTENAME(ParentTableName)
        + N' DROP CONSTRAINT ' + QUOTENAME(ForeignKeyName) + N';',
        CHAR(10)
    )
    FROM FKsToDrop;

    IF @DropForeignKeysSql IS NOT NULL AND LEN(@DropForeignKeysSql) > 0
    BEGIN
        EXEC sys.sp_executesql @DropForeignKeysSql;
    END;

    IF OBJECT_ID(N'dbo.RolePermissions', N'U') IS NOT NULL
        DROP TABLE dbo.RolePermissions;

    IF OBJECT_ID(N'dbo.RoleMenuItems', N'U') IS NOT NULL
        DROP TABLE dbo.RoleMenuItems;

    IF OBJECT_ID(N'dbo.Permissions', N'U') IS NOT NULL
        DROP TABLE dbo.Permissions;

    IF OBJECT_ID(N'dbo.MenuItems', N'U') IS NOT NULL
        DROP TABLE dbo.MenuItems;

    COMMIT TRAN;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0
        ROLLBACK TRAN;

    THROW;
END CATCH;

SELECT [TableName] = t.name
FROM sys.tables t
WHERE t.name IN (N'MenuItems', N'Permissions', N'RoleMenuItems', N'RolePermissions')
ORDER BY t.name;
