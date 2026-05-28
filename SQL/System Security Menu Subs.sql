-- =========================
-- SYSTEM SETTINGS → SECURITY SUB MENUS
-- =========================

-- SYSTEM SETTINGS --> SECURITY
--                        --> User Roles
--                        --> Permission

DECLARE @SecurityId UNIQUEIDENTIFIER = '94A875F8-44B6-44CD-AD0C-21DB166E676C';

DECLARE @ConfigurationId UNIQUEIDENTIFIER = NEWID();
DECLARE @UserRolesId UNIQUEIDENTIFIER = NEWID();
DECLARE @PermissionsId UNIQUEIDENTIFIER = NEWID();

-- =========================
-- LEVEL 1 → Configuration
-- =========================
INSERT INTO MenuItems (
    Id, ParentId, DisplayName, Controller, Action, Area, IconClass, SortOrder, IsEnabled
)
VALUES
(@ConfigurationId, @SecurityId, 'Configuration', NULL, NULL, NULL, 'fa-solid fa-gear', 1, 1);

-- =========================
-- LEVEL 2 → Children of Configuration
-- =========================
INSERT INTO MenuItems (
    Id, ParentId, DisplayName, Controller, Action, Area, IconClass, SortOrder, IsEnabled
)
VALUES
(@UserRolesId, @ConfigurationId, 'User Roles', 'UserRole', 'Index', NULL, 'fa-solid fa-user-shield', 1, 1),
(@PermissionsId, @ConfigurationId, 'Permissions', 'Permission', 'Index', NULL, 'fa-solid fa-key', 2, 1);

-- UPDATE
UPDATE MenuItems
SET Controller = NULL,
    Action = NULL
WHERE Id IN (@UserRolesId, @PermissionsId);

-- =========================
-- CREATE PERMISSIONS FOR NEW MENUS
-- =========================

DECLARE @UserRolesMenuId UNIQUEIDENTIFIER =
(
    SELECT Id FROM MenuItems WHERE DisplayName = 'User Roles'
);

DECLARE @PermissionsMenuId UNIQUEIDENTIFIER =
(
    SELECT Id FROM MenuItems WHERE DisplayName = 'Permissions'
);

-- Helper table
DECLARE @Actions TABLE (Name NVARCHAR(20));
INSERT INTO @Actions VALUES ('Create'), ('View'), ('Edit'), ('Delete');

-- =========================
-- USER ROLES PERMISSIONS
-- =========================
INSERT INTO Permissions (Id, Code, Name, Description, Category, MenuItemId)
SELECT 
    NEWID(),
    CONCAT('UserRoles.', a.Name),
    a.Name,
    CONCAT(a.Name, ' user role'),
    'User Roles',
    @UserRolesMenuId
FROM @Actions a
WHERE NOT EXISTS (
    SELECT 1 FROM Permissions p
    WHERE p.Code = CONCAT('UserRoles.', a.Name)
);

-- =========================
-- PERMISSIONS MENU PERMISSIONS
-- =========================
INSERT INTO Permissions (Id, Code, Name, Description, Category, MenuItemId)
SELECT 
    NEWID(),
    CONCAT('Permissions.', a.Name),
    a.Name,
    CONCAT(a.Name, ' permission'),
    'Permissions',
    @PermissionsMenuId
FROM @Actions a
WHERE NOT EXISTS (
    SELECT 1 FROM Permissions p
    WHERE p.Code = CONCAT('Permissions.', a.Name)
);


 -- =========================
 -- --LINK MENUS TO ROLES
 -- =========================

DECLARE @AdminId UNIQUEIDENTIFIER =
(
    SELECT Id FROM AspNetRoles WHERE NormalizedName = 'ADMIN'
);

--DECLARE @SecurityId UNIQUEIDENTIFIER = '94A875F8-44B6-44CD-AD0C-21DB166E676C';

-- Get children
--DECLARE @ConfigurationId UNIQUEIDENTIFIER =
--(
--    SELECT Id FROM MenuItems WHERE ParentId = @SecurityId AND DisplayName = 'Configuration'
--);

-- Admin gets full hierarchy
INSERT INTO RoleMenuItems (Id, RoleId, MenuItemId)
SELECT NEWID(), @AdminId, m.Id
FROM MenuItems m
WHERE m.Id IN (
    @SecurityId,
    @ConfigurationId,
    (SELECT Id FROM MenuItems WHERE ParentId = @ConfigurationId AND DisplayName = 'User Roles'),
    (SELECT Id FROM MenuItems WHERE ParentId = @ConfigurationId AND DisplayName = 'Permissions')
)
AND NOT EXISTS (
    SELECT 1 FROM RoleMenuItems rm
    WHERE rm.RoleId = @AdminId
      AND rm.MenuItemId = m.Id
);

 -- =========================
 -- ADMIN → FULL PERMISSIONS FOR NEW MENUS
 -- =========================

--DECLARE @AdminId UNIQUEIDENTIFIER =
--(
--    SELECT Id FROM AspNetRoles WHERE NormalizedName = 'ADMIN'
--);

INSERT INTO RolePermissions (Id, RoleId, PermissionsId)
SELECT NEWID(), @AdminId, p.Id
FROM Permissions p
WHERE p.MenuItemId IN (
    SELECT Id FROM MenuItems 
    WHERE DisplayName IN ('User Roles', 'Permissions')
)
AND NOT EXISTS (
    SELECT 1 FROM RolePermissions rp
    WHERE rp.RoleId = @AdminId
      AND rp.PermissionsId = p.Id
);

SELECT * 
FROM Permissions
WHERE Code LIKE 'UserRoles.%'
   OR Code LIKE 'Permissions.%';

SELECT p.Code
FROM RolePermissions rp
JOIN Permissions p ON p.Id = rp.PermissionsId
JOIN AspNetRoles r ON r.Id = rp.RoleId
WHERE r.NormalizedName = 'ADMIN'
AND p.Code LIKE 'Permissions.%';