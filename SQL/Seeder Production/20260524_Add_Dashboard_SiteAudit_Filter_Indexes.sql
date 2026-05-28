/*
    Migration: Add filter and join indexes for SiteAudit dashboard/listing queries
    Date: 2026-05-24
    Scope:
    - SiteAudit filter predicates and ORDER BY AuditStartDate DESC
    - Audit filter/join predicates used by SiteAudit dashboard procedures
    - Lightweight covering indexes for lookup tables when missing

    Notes:
    - Script is idempotent (safe to re-run).
    - Indexes are additive and non-breaking.
*/

SET NOCOUNT ON;
GO

/* ==========================================================
   SiteAudit: primary filter + sort access path
   ========================================================== */
IF OBJECT_ID('dbo.SiteAudit', 'U') IS NOT NULL
AND NOT EXISTS (
    SELECT 1
    FROM sys.indexes
    WHERE object_id = OBJECT_ID('dbo.SiteAudit')
      AND name = 'IX_SiteAudit_FilterSort_ActiveCompleteStartDate'
)
BEGIN
    CREATE NONCLUSTERED INDEX IX_SiteAudit_FilterSort_ActiveCompleteStartDate
        ON dbo.SiteAudit
        (
            Active,
            IsComplete,
            AuditStartDate DESC,
            AccountID,
            SiteID,
            AuditID,
            AssignedUserID
        )
        INCLUDE
        (
            DateComplete,
            AuditScore,
            AuditPercentage,
            AuditPassmark,
            AuditComments,
            AuditEndDate
        );
END
GO

/* ==========================================================
   SiteAudit: dimension-first fallback path for selective filters
   ========================================================== */
IF OBJECT_ID('dbo.SiteAudit', 'U') IS NOT NULL
AND NOT EXISTS (
    SELECT 1
    FROM sys.indexes
    WHERE object_id = OBJECT_ID('dbo.SiteAudit')
      AND name = 'IX_SiteAudit_FilterDims_AccountSiteAuditUserDate'
)
BEGIN
    CREATE NONCLUSTERED INDEX IX_SiteAudit_FilterDims_AccountSiteAuditUserDate
        ON dbo.SiteAudit
        (
            AccountID,
            SiteID,
            AuditID,
            AssignedUserID,
            AuditStartDate DESC
        )
        INCLUDE
        (
            Active,
            IsComplete,
            DateComplete,
            AuditScore,
            AuditPercentage,
            AuditPassmark,
            AuditComments,
            AuditEndDate
        );
END
GO

/* ==========================================================
   Audit: join key + filter on AuditGroupID/Active + projected columns
   ========================================================== */
IF OBJECT_ID('dbo.Audit', 'U') IS NOT NULL
AND NOT EXISTS (
    SELECT 1
    FROM sys.indexes
    WHERE object_id = OBJECT_ID('dbo.Audit')
      AND name = 'IX_Audit_GroupActive_AuditID'
)
BEGIN
    CREATE NONCLUSTERED INDEX IX_Audit_GroupActive_AuditID
        ON dbo.Audit
        (
            AuditGroupID,
            Active,
            AuditID
        )
        INCLUDE
        (
            AuditTitle,
            TotalAuditScore,
            Passmark,
            ApprovedID,
            Author,
            ReportProfileID
        );
END
GO

/* ==========================================================
   Optional lookup covering indexes (only when base table exists)
   These help reduce key lookups for projected name fields.
   ========================================================== */
IF OBJECT_ID('dbo.Account', 'U') IS NOT NULL
AND COL_LENGTH('dbo.Account', 'AccountID') IS NOT NULL
AND COL_LENGTH('dbo.Account', 'AccountName') IS NOT NULL
AND NOT EXISTS (
    SELECT 1
    FROM sys.indexes
    WHERE object_id = OBJECT_ID('dbo.Account')
      AND name = 'IX_Account_AccountID_AccountName'
)
BEGIN
    CREATE NONCLUSTERED INDEX IX_Account_AccountID_AccountName
        ON dbo.Account (AccountID)
        INCLUDE (AccountName);
END
GO

IF OBJECT_ID('dbo.Site', 'U') IS NOT NULL
AND COL_LENGTH('dbo.Site', 'SiteID') IS NOT NULL
AND COL_LENGTH('dbo.Site', 'SiteName') IS NOT NULL
AND NOT EXISTS (
    SELECT 1
    FROM sys.indexes
    WHERE object_id = OBJECT_ID('dbo.Site')
      AND name = 'IX_Site_SiteID_SiteName'
)
BEGIN
    CREATE NONCLUSTERED INDEX IX_Site_SiteID_SiteName
        ON dbo.Site (SiteID)
        INCLUDE (SiteName);
END
GO

IF OBJECT_ID('dbo.AuditGroup', 'U') IS NOT NULL
AND COL_LENGTH('dbo.AuditGroup', 'AuditGroupID') IS NOT NULL
AND COL_LENGTH('dbo.AuditGroup', 'AuditGroup') IS NOT NULL
AND NOT EXISTS (
    SELECT 1
    FROM sys.indexes
    WHERE object_id = OBJECT_ID('dbo.AuditGroup')
      AND name = 'IX_AuditGroup_AuditGroupID_AuditGroup'
)
BEGIN
    CREATE NONCLUSTERED INDEX IX_AuditGroup_AuditGroupID_AuditGroup
        ON dbo.AuditGroup (AuditGroupID)
        INCLUDE (AuditGroup);
END
GO

IF OBJECT_ID('dbo.[User]', 'U') IS NOT NULL
AND COL_LENGTH('dbo.[User]', 'UserID') IS NOT NULL
AND COL_LENGTH('dbo.[User]', 'FirstName') IS NOT NULL
AND COL_LENGTH('dbo.[User]', 'LastName') IS NOT NULL
AND NOT EXISTS (
    SELECT 1
    FROM sys.indexes
    WHERE object_id = OBJECT_ID('dbo.[User]')
      AND name = 'IX_User_UserID_FirstName_LastName'
)
BEGIN
    CREATE NONCLUSTERED INDEX IX_User_UserID_FirstName_LastName
        ON dbo.[User] (UserID)
        INCLUDE (FirstName, LastName);
END
GO

/*
    Validation helper (optional manual run):
    SELECT i.name, OBJECT_NAME(i.object_id) AS TableName
    FROM sys.indexes i
    WHERE i.name IN
    (
        'IX_SiteAudit_FilterSort_ActiveCompleteStartDate',
        'IX_SiteAudit_FilterDims_AccountSiteAuditUserDate',
        'IX_Audit_GroupActive_AuditID',
        'IX_Account_AccountID_AccountName',
        'IX_Site_SiteID_SiteName',
        'IX_AuditGroup_AuditGroupID_AuditGroup',
        'IX_User_UserID_FirstName_LastName'
    );
*/
