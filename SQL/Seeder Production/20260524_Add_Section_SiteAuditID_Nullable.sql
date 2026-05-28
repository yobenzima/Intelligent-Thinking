/*
    Migration: Add nullable SiteAuditID to Section for dual-read hierarchy support
    Date: 2026-05-24
    Notes:
    - Backward compatible: existing rows remain NULL and continue using AuditID
    - Forward path: new rows can bind directly to SiteAuditID
*/

SET NOCOUNT ON;

IF COL_LENGTH('dbo.Section', 'SiteAuditID') IS NULL
BEGIN
    ALTER TABLE dbo.Section
    ADD SiteAuditID INT NULL;
END
GO

IF NOT EXISTS (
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
END
GO

IF NOT EXISTS (
    SELECT 1
    FROM sys.indexes
    WHERE name = 'IX_Section_SiteAuditID_OrderWithinAudit_SectionID'
      AND object_id = OBJECT_ID('dbo.Section')
)
BEGIN
    CREATE NONCLUSTERED INDEX IX_Section_SiteAuditID_OrderWithinAudit_SectionID
        ON dbo.Section (SiteAuditID, OrderWithinAudit, SectionID)
        WHERE SiteAuditID IS NOT NULL;
END
GO

/*
Optional rollback (manual):
1) DROP INDEX IX_Section_SiteAuditID_OrderWithinAudit_SectionID ON dbo.Section;
2) ALTER TABLE dbo.Section DROP CONSTRAINT FK_Section_SiteAudit_SiteAuditID;
3) ALTER TABLE dbo.Section DROP COLUMN SiteAuditID;
*/
