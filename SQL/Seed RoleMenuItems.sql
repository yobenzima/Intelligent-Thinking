--

--| Role              | Access                                    |
--| ----------------- | ----------------------------------------- |
--| **Administrator** | All menus                                 |
--| **Manager**       | Most menus (no low-level admin utilities) |
--| **Supervisor**    | Operational + reports                     |
--| **Auditor**       | Read-only (Dashboard, Reports, Audits)    |
--| **User**          | Basic (Dashboard + limited features)      |

-- =========================
-- ROLE MENU ASSIGNMENTS (IDEMPOTENT)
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
INSERT INTO RoleMenuItems (Id, RoleId, MenuItemId)
SELECT NEWID(), @AdminId, m.Id
FROM MenuItems m
WHERE NOT EXISTS (
    SELECT 1 
    FROM RoleMenuItems rm
    WHERE rm.RoleId = @AdminId 
      AND rm.MenuItemId = m.Id
);

-- =========================
-- MANAGER → MOST MENUS
-- =========================
INSERT INTO RoleMenuItems (Id, RoleId, MenuItemId)
SELECT NEWID(), @ManagerId, m.Id
FROM MenuItems m
WHERE m.DisplayName NOT IN (
    'Database Utilities',
    'Data Cleaning'
)
AND NOT EXISTS (
    SELECT 1 
    FROM RoleMenuItems rm
    WHERE rm.RoleId = @ManagerId 
      AND rm.MenuItemId = m.Id
);

-- =========================
-- SUPERVISOR → OPERATIONS + REPORTS
-- =========================
INSERT INTO RoleMenuItems (Id, RoleId, MenuItemId)
SELECT NEWID(), @SupervisorId, m.Id
FROM MenuItems m
WHERE (
    m.DisplayName IN (
        'Dashboard',
        'Audits',
        'New Audit',
        'Reports',
        'Summary Report',
        'Detailed Report'
    )
    OR m.ParentId IN (
        SELECT Id FROM MenuItems 
        WHERE DisplayName IN ('Audits', 'Reports')
    )
)
AND NOT EXISTS (
    SELECT 1 
    FROM RoleMenuItems rm
    WHERE rm.RoleId = @SupervisorId 
      AND rm.MenuItemId = m.Id
);

-- =========================
-- AUDITOR → READ ONLY
-- =========================
INSERT INTO RoleMenuItems (Id, RoleId, MenuItemId)
SELECT NEWID(), @AuditorId, m.Id
FROM MenuItems m
WHERE (
    m.DisplayName IN (
        'Dashboard',
        'Audits',
        'Reports',
        'Summary Report',
        'Detailed Report'
    )
    OR m.ParentId IN (
        SELECT Id FROM MenuItems 
        WHERE DisplayName IN ('Audits', 'Reports')
    )
)
AND NOT EXISTS (
    SELECT 1 
    FROM RoleMenuItems rm
    WHERE rm.RoleId = @AuditorId 
      AND rm.MenuItemId = m.Id
);

-- =========================
-- USER → BASIC ACCESS
-- =========================
INSERT INTO RoleMenuItems (Id, RoleId, MenuItemId)
SELECT NEWID(), @UserId, m.Id
FROM MenuItems m
WHERE m.DisplayName IN (
    'Dashboard',
    'Audits',
    'New Audit'
)
AND NOT EXISTS (
    SELECT 1 
    FROM RoleMenuItems rm
    WHERE rm.RoleId = @UserId 
      AND rm.MenuItemId = m.Id
);

--ROLLBACK TRAN
--COMMIT TRAN

-- SANITY CHECK
SELECT * FROM RoleMenuItems