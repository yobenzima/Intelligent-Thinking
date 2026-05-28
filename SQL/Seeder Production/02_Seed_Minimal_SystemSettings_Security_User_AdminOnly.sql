SET NOCOUNT ON;
SET XACT_ABORT ON;

-- Script 02 no longer seeds menu or permission paths.
-- It now only ensures the baseline roles exist so Script 03 can be the single source
-- for System Settings -> Security -> User Roles -> Permission seeding.

IF OBJECT_ID(N'dbo.AspNetRoles', N'U') IS NULL
    THROW 52005, 'AspNetRoles table not found. Ensure ASP.NET Identity base tables exist first.', 1;

BEGIN TRY
    BEGIN TRAN;

    IF NOT EXISTS (SELECT 1 FROM dbo.AspNetRoles WHERE NormalizedName = N'ADMIN' OR Name = N'Admin')
        INSERT INTO dbo.AspNetRoles (Id, Name, NormalizedName, ConcurrencyStamp)
        VALUES (NEWID(), N'Admin', N'ADMIN', CONVERT(NVARCHAR(36), NEWID()));

    IF NOT EXISTS (SELECT 1 FROM dbo.AspNetRoles WHERE NormalizedName = N'SUPERVISOR' OR Name = N'Supervisor')
        INSERT INTO dbo.AspNetRoles (Id, Name, NormalizedName, ConcurrencyStamp)
        VALUES (NEWID(), N'Supervisor', N'SUPERVISOR', CONVERT(NVARCHAR(36), NEWID()));

    IF NOT EXISTS (SELECT 1 FROM dbo.AspNetRoles WHERE NormalizedName = N'MANAGER' OR Name = N'Manager')
        INSERT INTO dbo.AspNetRoles (Id, Name, NormalizedName, ConcurrencyStamp)
        VALUES (NEWID(), N'Manager', N'MANAGER', CONVERT(NVARCHAR(36), NEWID()));

    IF NOT EXISTS (SELECT 1 FROM dbo.AspNetRoles WHERE NormalizedName = N'AUDITOR' OR Name = N'Auditor')
        INSERT INTO dbo.AspNetRoles (Id, Name, NormalizedName, ConcurrencyStamp)
        VALUES (NEWID(), N'Auditor', N'AUDITOR', CONVERT(NVARCHAR(36), NEWID()));

    IF NOT EXISTS (SELECT 1 FROM dbo.AspNetRoles WHERE NormalizedName = N'USER' OR Name = N'User')
        INSERT INTO dbo.AspNetRoles (Id, Name, NormalizedName, ConcurrencyStamp)
        VALUES (NEWID(), N'User', N'USER', CONVERT(NVARCHAR(36), NEWID()));

    COMMIT TRAN;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0
        ROLLBACK TRAN;

    THROW;
END CATCH;

SELECT Id, Name, NormalizedName
FROM dbo.AspNetRoles
WHERE NormalizedName IN (N'ADMIN', N'SUPERVISOR', N'MANAGER', N'AUDITOR', N'USER')
ORDER BY Name;
