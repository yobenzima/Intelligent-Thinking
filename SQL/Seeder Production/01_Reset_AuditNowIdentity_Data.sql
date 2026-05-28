SET NOCOUNT ON;
SET XACT_ABORT ON;

DECLARE @ExpectedDbName SYSNAME = N'AuditNowIdentity';

IF DB_NAME() <> @ExpectedDbName
BEGIN
    THROW 51001, 'This reset script must be executed in the AuditNowIdentity database.', 1;
END;

BEGIN TRY
    BEGIN TRAN;

    DECLARE @DeleteOrder TABLE
    (
        ObjectId INT NOT NULL PRIMARY KEY,
        FullName NVARCHAR(517) NOT NULL,
        Depth INT NOT NULL
    );

    ;WITH TargetTables AS
    (
        SELECT
            t.object_id AS ObjectId,
            QUOTENAME(s.name) + N'.' + QUOTENAME(t.name) AS FullName
        FROM sys.tables t
        INNER JOIN sys.schemas s ON s.schema_id = t.schema_id
        WHERE t.is_ms_shipped = 0
          AND t.name <> N'__EFMigrationsHistory'
    ),
    FkEdges AS
    (
        SELECT
            fk.parent_object_id AS ChildObjectId,
            fk.referenced_object_id AS ParentObjectId
        FROM sys.foreign_keys fk
        WHERE fk.parent_object_id IN (SELECT ObjectId FROM TargetTables)
          AND fk.referenced_object_id IN (SELECT ObjectId FROM TargetTables)
    ),
    Roots AS
    (
        SELECT tt.ObjectId
        FROM TargetTables tt
        WHERE NOT EXISTS
        (
            SELECT 1
            FROM FkEdges fe
            WHERE fe.ChildObjectId = tt.ObjectId
        )
    ),
    Tree AS
    (
        SELECT r.ObjectId, 0 AS Depth
        FROM Roots r

        UNION ALL

        SELECT fe.ChildObjectId, tr.Depth + 1
        FROM Tree tr
        INNER JOIN FkEdges fe ON fe.ParentObjectId = tr.ObjectId
    ),
    Ranked AS
    (
        SELECT
            tt.ObjectId,
            tt.FullName,
            ISNULL(MAX(tr.Depth), 0) AS Depth
        FROM TargetTables tt
        LEFT JOIN Tree tr ON tr.ObjectId = tt.ObjectId
        GROUP BY tt.ObjectId, tt.FullName
    )
    INSERT INTO @DeleteOrder (ObjectId, FullName, Depth)
    SELECT ObjectId, FullName, Depth
    FROM Ranked
    OPTION (MAXRECURSION 32767);

    DECLARE @sql NVARCHAR(MAX) = N'';
    DECLARE @DisableConstraintsSql NVARCHAR(MAX) = N'';
    DECLARE @EnableConstraintsSql NVARCHAR(MAX) = N'';

    SELECT @DisableConstraintsSql = STRING_AGG(
        N'ALTER TABLE ' + d.FullName + N' NOCHECK CONSTRAINT ALL;',
        CHAR(10)
    )
    FROM @DeleteOrder d;

    SELECT @EnableConstraintsSql = STRING_AGG(
        N'ALTER TABLE ' + d.FullName + N' WITH CHECK CHECK CONSTRAINT ALL;',
        CHAR(10)
    )
    FROM @DeleteOrder d;

    IF @DisableConstraintsSql IS NOT NULL AND LEN(@DisableConstraintsSql) > 0
    BEGIN
        EXEC sys.sp_executesql @DisableConstraintsSql;
    END;

    SELECT @sql = STRING_AGG(N'DELETE FROM ' + d.FullName + N';', CHAR(10))
        WITHIN GROUP (ORDER BY d.Depth DESC, d.FullName)
    FROM @DeleteOrder d;

    IF @sql IS NOT NULL AND LEN(@sql) > 0
    BEGIN
        EXEC sys.sp_executesql @sql;
    END;

    IF @EnableConstraintsSql IS NOT NULL AND LEN(@EnableConstraintsSql) > 0
    BEGIN
        EXEC sys.sp_executesql @EnableConstraintsSql;
    END;

    COMMIT TRAN;
END TRY
BEGIN CATCH
    DECLARE @EnableConstraintsOnErrorSql NVARCHAR(MAX) = N'';

    SELECT @EnableConstraintsOnErrorSql = STRING_AGG(
        N'ALTER TABLE ' + QUOTENAME(s.name) + N'.' + QUOTENAME(t.name) + N' WITH CHECK CHECK CONSTRAINT ALL;',
        CHAR(10)
    )
    FROM sys.tables t
    INNER JOIN sys.schemas s ON s.schema_id = t.schema_id
    WHERE t.is_ms_shipped = 0
      AND t.name <> N'__EFMigrationsHistory';

    BEGIN TRY
        IF @EnableConstraintsOnErrorSql IS NOT NULL AND LEN(@EnableConstraintsOnErrorSql) > 0
            EXEC sys.sp_executesql @EnableConstraintsOnErrorSql;
    END TRY
    BEGIN CATCH
        -- If re-enable fails, preserve original error flow.
    END CATCH;

    IF @@TRANCOUNT > 0
        ROLLBACK TRAN;

    THROW;
END CATCH;

SELECT
    TableName = s.name + N'.' + t.name,
    [RowCount] = SUM(p.rows)
FROM sys.tables t
INNER JOIN sys.schemas s ON s.schema_id = t.schema_id
INNER JOIN sys.partitions p ON p.object_id = t.object_id
WHERE t.is_ms_shipped = 0
  AND t.name <> N'__EFMigrationsHistory'
  AND p.index_id IN (0, 1)
GROUP BY s.name, t.name
ORDER BY TableName;
