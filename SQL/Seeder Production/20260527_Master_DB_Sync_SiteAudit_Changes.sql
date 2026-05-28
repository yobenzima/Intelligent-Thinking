/*
    Master DB Sync Script - SiteAudit Changes (2026-05-27)
    Safe to run multiple times (idempotent where possible).

    Covers:
    1) Section.SiteAuditID schema support for SiteAudit-scoped hierarchy.
    2) Latest-first ordering for SiteAudit filtered procedures.
    3) UnitType.UnitTypeID primary key sanity alignment.
*/

SET NOCOUNT ON;
SET XACT_ABORT ON;

PRINT '--- START: 20260527 Master DB Sync ---';

BEGIN TRY
    BEGIN TRAN;

    /* =========================================================
       1) Section.SiteAuditID + FK + Index
       ========================================================= */
    IF OBJECT_ID('dbo.Section', 'U') IS NULL
    BEGIN
        THROW 50001, 'Table dbo.Section does not exist.', 1;
    END;

    IF OBJECT_ID('dbo.SiteAudit', 'U') IS NULL
    BEGIN
        THROW 50002, 'Table dbo.SiteAudit does not exist.', 1;
    END;

    IF COL_LENGTH('dbo.Section', 'SiteAuditID') IS NULL
    BEGIN
        ALTER TABLE dbo.Section
        ADD SiteAuditID INT NULL;

        PRINT 'Added column dbo.Section.SiteAuditID';
    END
    ELSE
    BEGIN
        PRINT 'Column dbo.Section.SiteAuditID already exists';
    END;

    IF NOT EXISTS
    (
        SELECT 1
        FROM sys.foreign_keys
        WHERE name = 'FK_Section_SiteAudit_SiteAuditID'
          AND parent_object_id = OBJECT_ID('dbo.Section')
    )
    BEGIN
        ALTER TABLE dbo.Section WITH CHECK
        ADD CONSTRAINT FK_Section_SiteAudit_SiteAuditID
            FOREIGN KEY (SiteAuditID)
            REFERENCES dbo.SiteAudit (SiteAuditID);

        PRINT 'Added FK FK_Section_SiteAudit_SiteAuditID';
    END
    ELSE
    BEGIN
        PRINT 'FK FK_Section_SiteAudit_SiteAuditID already exists';
    END;

    IF NOT EXISTS
    (
        SELECT 1
        FROM sys.indexes
        WHERE name = 'IX_Section_SiteAuditID_OrderWithinAudit_SectionID'
          AND object_id = OBJECT_ID('dbo.Section')
    )
    BEGIN
        CREATE NONCLUSTERED INDEX IX_Section_SiteAuditID_OrderWithinAudit_SectionID
            ON dbo.Section (SiteAuditID, OrderWithinAudit, SectionID)
            WHERE SiteAuditID IS NOT NULL;

        PRINT 'Added index IX_Section_SiteAuditID_OrderWithinAudit_SectionID';
    END
    ELSE
    BEGIN
        PRINT 'Index IX_Section_SiteAuditID_OrderWithinAudit_SectionID already exists';
    END;

    /* =========================================================
       2) Stored procedures with newest-first ordering
       ========================================================= */

    EXEC ('
CREATE OR ALTER PROCEDURE dbo.sp_GetSiteAuditsFilteredPaged
(
    @IsComplete        BIT            = NULL,
    @AuditStartDate    DATETIME2(0)   = NULL,
    @AuditEndDate      DATETIME2(0)   = NULL,
    @AuditActiveStatus BIT            = NULL,
    @AccountID         INT            = NULL,
    @SiteID            INT            = NULL,
    @AuditGroupID      INT            = NULL,
    @AuditID           INT            = NULL,
    @AssignedUserID    INT            = NULL,
    @Skip              INT            = 0,
    @Take              INT            = 50
)
AS
BEGIN
    SET NOCOUNT ON;

    IF (@Skip < 0) SET @Skip = 0;
    IF (@Take IS NULL OR @Take <= 0) SET @Take = 50;

    ;WITH Filtered AS
    (
        SELECT
             sa.SiteAuditID,
             sa.AccountID,
             sa.SiteID,
             a.AuditGroupID,
             sa.AuditID,
             sa.AuditScore,
             sa.AuditPercentage,
             sa.AuditPassmark,
             sa.AuditRefNo,
             sa.AssignedUserID,
             sa.GeoLocationID,
             sa.OriginalDateDue,
             sa.DateDue,
             sa.AuditStartDate,
             sa.AuditEndDate,
             sa.IsComplete,
             sa.DateComplete,
             sa.IsScheduled,
             sa.AuditApproved,
             sa.ApprovedBy,
             sa.ApprovedDate,
             sa.IsAuditReportSent,
             sa.Published,
             sa.PublishBy,
             sa.PublishDate,
             sa.PublishURL,
             sa.SpecialInstructions,
             sa.AuditComments,
             sa.ActionsNotRequired,
             sa.CommentsNotRequired,
             sa.LaboratoryID,
             sa.IncidentsLogged,
             sa.LastUpdated,
             sa.UpdatedBy,
             sa.IsExpired,
             sa.Active,
             COUNT(1) OVER() AS TotalCount
        FROM dbo.SiteAudit sa
        INNER JOIN dbo.[Audit] a
            ON a.AuditID = sa.AuditID
        WHERE
            (@IsComplete IS NULL OR sa.IsComplete = @IsComplete)
            AND (@AuditStartDate IS NULL OR sa.AuditStartDate >= @AuditStartDate)
            AND (@AuditEndDate IS NULL OR sa.AuditStartDate <= @AuditEndDate)
            AND (
                @AuditActiveStatus IS NULL
                OR (sa.Active = @AuditActiveStatus AND a.Active = @AuditActiveStatus)
            )
            AND (@AccountID IS NULL OR sa.AccountID = @AccountID)
            AND (@SiteID IS NULL OR sa.SiteID = @SiteID)
            AND (@AuditGroupID IS NULL OR a.AuditGroupID = @AuditGroupID)
            AND (@AuditID IS NULL OR sa.AuditID = @AuditID)
            AND (@AssignedUserID IS NULL OR sa.AssignedUserID = @AssignedUserID)
    )
    SELECT
        SiteAuditID,
        AccountID,
        SiteID,
        AuditGroupID,
        AuditID,
        AuditScore,
        AuditPercentage,
        AuditPassmark,
        AuditRefNo,
        AssignedUserID,
        GeoLocationID,
        OriginalDateDue,
        DateDue,
        AuditStartDate,
        AuditEndDate,
        IsComplete,
        DateComplete,
        IsScheduled,
        AuditApproved,
        ApprovedBy,
        ApprovedDate,
        IsAuditReportSent,
        Published,
        PublishBy,
        PublishDate,
        PublishURL,
        SpecialInstructions,
        AuditComments,
        ActionsNotRequired,
        CommentsNotRequired,
        LaboratoryID,
        IncidentsLogged,
        LastUpdated,
        UpdatedBy,
        IsExpired,
        Active,
        TotalCount
    FROM Filtered
    ORDER BY SiteAuditID DESC, AuditStartDate DESC
    OFFSET @Skip ROWS FETCH NEXT @Take ROWS ONLY;
END;
');

    PRINT 'Applied dbo.sp_GetSiteAuditsFilteredPaged';

    EXEC ('
CREATE OR ALTER PROCEDURE dbo.sp_GetSiteAuditsFiltered
(
    @IsComplete        BIT            = NULL,
    @AuditStartDate    DATETIME2(0)   = NULL,
    @AuditEndDate      DATETIME2(0)   = NULL,
    @AuditActiveStatus BIT            = NULL,
    @AccountID         INT            = NULL,
    @SiteID            INT            = NULL,
    @AuditGroupID      INT            = NULL,
    @AuditID           INT            = NULL,
    @AssignedUserID    INT            = NULL
)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        sa.SiteAuditID,
        sa.AuditID,
        ISNULL(a.AuditGroupID, 0) AS AuditGroupID,
        a.AuditTitle,
        ISNULL(a.TotalAuditScore, 0) AS TotalAuditScore,
        ISNULL(a.Passmark, 0) AS Passmark,
        sa.AccountID,
        acc.AccountName,
        sa.SiteID,
        sa.AssignedUserID,
        s.SiteName,
        sa.AuditScore,
        ISNULL(sa.AuditPercentage, 0) AS AuditPercentage,
        ISNULL(sa.AuditPassmark, 0) AS AuditPassmark,
        a.ApprovedID,
        a.Author AS AuditAuthor,
        sa.AuditComments,
        sa.AuditStartDate,
        sa.AuditEndDate,
        sa.IsComplete,
        sa.DateComplete AS DateCompleted,
        a.ReportProfileID,
        ag.AuditGroup AS AuditGroupName,
        NULLIF(LTRIM(RTRIM(CONCAT(u.FirstName, '' '', u.LastName))), '''') AS ApprovedUserName
    FROM dbo.SiteAudit sa
    INNER JOIN dbo.Audit a
        ON sa.AuditID = a.AuditID
    INNER JOIN dbo.Site s
        ON sa.SiteID = s.SiteID
    INNER JOIN dbo.Account acc
        ON sa.AccountID = acc.AccountID
    INNER JOIN dbo.AuditGroup ag
        ON a.AuditGroupID = ag.AuditGroupID
    LEFT JOIN dbo.[User] u
        ON a.ApprovedID = u.UserID
    LEFT JOIN dbo.ReportProfile rp
        ON a.ReportProfileID = rp.ReportProfileID
    WHERE
        (@IsComplete IS NULL OR sa.IsComplete = @IsComplete)
        AND (@AuditStartDate IS NULL OR sa.AuditStartDate >= @AuditStartDate)
        AND (@AuditEndDate IS NULL OR sa.AuditStartDate <= @AuditEndDate)
        AND (
            @AuditActiveStatus IS NULL
            OR (sa.Active = @AuditActiveStatus AND a.Active = @AuditActiveStatus)
        )
        AND (@AccountID IS NULL OR sa.AccountID = @AccountID)
        AND (@SiteID IS NULL OR sa.SiteID = @SiteID)
        AND (@AuditGroupID IS NULL OR a.AuditGroupID = @AuditGroupID)
        AND (@AuditID IS NULL OR sa.AuditID = @AuditID)
        AND (@AssignedUserID IS NULL OR sa.AssignedUserID = @AssignedUserID)
    ORDER BY sa.SiteAuditID DESC, sa.AuditStartDate DESC;
END;
');

    PRINT 'Applied dbo.sp_GetSiteAuditsFiltered';

    /* =========================================================
       3) UnitType primary key sanity alignment
       ========================================================= */
    IF OBJECT_ID('dbo.UnitType', 'U') IS NULL
    BEGIN
        PRINT 'WARNING: Table dbo.UnitType not found. Skipping UnitType PK check.';
    END
    ELSE IF COL_LENGTH('dbo.UnitType', 'UnitTypeID') IS NULL
    BEGIN
        PRINT 'WARNING: Column dbo.UnitType.UnitTypeID not found. Skipping UnitType PK check.';
    END
    ELSE
    BEGIN
        IF NOT EXISTS
        (
            SELECT 1
            FROM sys.key_constraints kc
            JOIN sys.index_columns ic
                ON kc.parent_object_id = ic.object_id
               AND kc.unique_index_id = ic.index_id
            JOIN sys.columns c
                ON c.object_id = ic.object_id
               AND c.column_id = ic.column_id
            WHERE kc.parent_object_id = OBJECT_ID('dbo.UnitType')
              AND kc.[type] = 'PK'
              AND c.name = 'UnitTypeID'
        )
        BEGIN
            IF EXISTS (SELECT 1 FROM dbo.UnitType WHERE UnitTypeID IS NULL)
            BEGIN
                THROW 50003, 'Cannot add PK on dbo.UnitType(UnitTypeID): NULL values exist.', 1;
            END;

            IF EXISTS
            (
                SELECT UnitTypeID
                FROM dbo.UnitType
                GROUP BY UnitTypeID
                HAVING COUNT(1) > 1
            )
            BEGIN
                THROW 50004, 'Cannot add PK on dbo.UnitType(UnitTypeID): duplicate values exist.', 1;
            END;

            ALTER TABLE dbo.UnitType
            ADD CONSTRAINT PK_UnitType PRIMARY KEY CLUSTERED (UnitTypeID);

            PRINT 'Added PK PK_UnitType on dbo.UnitType(UnitTypeID)';
        END
        ELSE
        BEGIN
            PRINT 'PK including UnitTypeID already exists on dbo.UnitType';
        END;
    END;

    COMMIT TRAN;
    PRINT '--- SUCCESS: 20260527 Master DB Sync committed ---';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0
        ROLLBACK TRAN;

    DECLARE @ErrMsg NVARCHAR(4000) = ERROR_MESSAGE();
    DECLARE @ErrNo INT = ERROR_NUMBER();
    DECLARE @ErrState INT = ERROR_STATE();
    DECLARE @ErrLine INT = ERROR_LINE();

    PRINT '--- FAILED: 20260527 Master DB Sync rolled back ---';
    RAISERROR('DB sync failed. Error %d, State %d, Line %d: %s', 16, 1, @ErrNo, @ErrState, @ErrLine, @ErrMsg);
END CATCH;

/* =========================================================
   Post-run verification
   ========================================================= */
SELECT
    COLUMN_NAME,
    DATA_TYPE,
    IS_NULLABLE
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_SCHEMA = 'dbo'
  AND TABLE_NAME = 'Section'
  AND COLUMN_NAME = 'SiteAuditID';

SELECT fk.name AS ForeignKeyName
FROM sys.foreign_keys fk
WHERE fk.parent_object_id = OBJECT_ID('dbo.Section')
  AND fk.name = 'FK_Section_SiteAudit_SiteAuditID';

SELECT i.name AS IndexName
FROM sys.indexes i
WHERE i.object_id = OBJECT_ID('dbo.Section')
  AND i.name = 'IX_Section_SiteAuditID_OrderWithinAudit_SectionID';

SELECT
    p.name AS ProcedureName,
    m.definition
FROM sys.procedures p
JOIN sys.sql_modules m ON p.object_id = m.object_id
WHERE p.name IN ('sp_GetSiteAuditsFilteredPaged', 'sp_GetSiteAuditsFiltered');

SELECT
    kc.name AS PrimaryKeyName,
    c.name AS PrimaryKeyColumn
FROM sys.key_constraints kc
JOIN sys.index_columns ic
    ON kc.parent_object_id = ic.object_id
   AND kc.unique_index_id = ic.index_id
JOIN sys.columns c
    ON c.object_id = ic.object_id
   AND c.column_id = ic.column_id
WHERE kc.parent_object_id = OBJECT_ID('dbo.UnitType')
  AND kc.[type] = 'PK';
