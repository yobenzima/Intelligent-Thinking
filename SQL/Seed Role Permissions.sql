-- =========================
-- ROLE PERMISSIONS (IDEMPOTENT)
-- =========================

DECLARE @AdminId UNIQUEIDENTIFIER = (SELECT Id FROM AspNetRoles WHERE NormalizedName = 'ADMINISTRATOR');
DECLARE @ManagerId UNIQUEIDENTIFIER = (SELECT Id FROM AspNetRoles WHERE NormalizedName = 'MANAGER');
DECLARE @SupervisorId UNIQUEIDENTIFIER = (SELECT Id FROM AspNetRoles WHERE NormalizedName = 'SUPERVISOR');
DECLARE @AuditorId UNIQUEIDENTIFIER = (SELECT Id FROM AspNetRoles WHERE NormalizedName = 'AUDITOR');
DECLARE @UserId UNIQUEIDENTIFIER = (SELECT Id FROM AspNetRoles WHERE NormalizedName = 'USER');

-- =========================
-- ADMIN → FULL ACCESS
-- =========================
BEGIN TRAN
INSERT INTO RolePermissions (Id, RoleId, PermissionsId)
SELECT NEWID(), @AdminId, p.Id
FROM Permissions p
WHERE NOT EXISTS (
    SELECT 1 
    FROM RolePermissions rp
    WHERE rp.RoleId = @AdminId 
      AND rp.PermissionsId = p.Id
);

-- =========================
-- MANAGER → ALL EXCEPT DELETE
-- =========================
INSERT INTO RolePermissions (Id, RoleId, PermissionsId)
SELECT NEWID(), @ManagerId, p.Id
FROM Permissions p
WHERE p.Code NOT LIKE '%.Delete'
AND NOT EXISTS (
    SELECT 1 
    FROM RolePermissions rp
    WHERE rp.RoleId = @ManagerId 
      AND rp.PermissionsId = p.Id
);

-- =========================
-- SUPERVISOR → VIEW + EDIT
-- =========================
INSERT INTO RolePermissions (Id, RoleId, PermissionsId)
SELECT NEWID(), @SupervisorId, p.Id
FROM Permissions p
WHERE p.Code LIKE '%.View'
   OR p.Code LIKE '%.Edit'
AND NOT EXISTS (
    SELECT 1 
    FROM RolePermissions rp
    WHERE rp.RoleId = @SupervisorId 
      AND rp.PermissionsId = p.Id
);

-- =========================
-- AUDITOR → VIEW ONLY
-- =========================
INSERT INTO RolePermissions (Id, RoleId, PermissionsId)
SELECT NEWID(), @AuditorId, p.Id
FROM Permissions p
WHERE p.Code LIKE '%.View'
AND NOT EXISTS (
    SELECT 1 
    FROM RolePermissions rp
    WHERE rp.RoleId = @AuditorId 
      AND rp.PermissionsId = p.Id
);

-- =========================
-- USER → VIEW + CREATE (LIMITED)
-- =========================
INSERT INTO RolePermissions (Id, RoleId, PermissionsId)
SELECT NEWID(), @UserId, p.Id
FROM Permissions p
WHERE p.Code LIKE '%.View'
   OR p.Code LIKE '%.Create'
AND NOT EXISTS (
    SELECT 1 
    FROM RolePermissions rp
    WHERE rp.RoleId = @UserId 
      AND rp.PermissionsId = p.Id
);

-- COMMIT TRAN
-- ROLLBACK TRAN

-- SANITY CHECK
SELECT r.Name, p.Code
FROM RolePermissions rp
JOIN AspNetRoles r ON r.Id = rp.RoleId
JOIN Permissions p ON p.Id = rp.PermissionsId
ORDER BY r.Name, p.Code;