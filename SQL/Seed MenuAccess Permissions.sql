-- Idempotent seed for MenuAccess permissions and Admin grants
-- Safe to run multiple times.

SET NOCOUNT ON;

DECLARE @MenuAccessMenuId UNIQUEIDENTIFIER = (
    SELECT TOP 1 Id
    FROM MenuItems
    WHERE Controller IN ('MenuAccess', 'MenuAdmin')
       OR DisplayName IN ('Permissions', 'Menu Access')
    ORDER BY SortOrder
);

-- Ensure MenuAccess.View exists
IF NOT EXISTS (
    SELECT 1 FROM Permissions WHERE Code = 'MenuAccess.View'
)
BEGIN
    INSERT INTO Permissions (Id, Code, Name, Description, Category, MenuItemId)
    VALUES (
        NEWID(),
        'MenuAccess.View',
        'MenuAccess.View',
        'View menu access matrix',
        'MenuAccess',
        @MenuAccessMenuId
    );
END;

-- Ensure MenuAccess.Edit exists
IF NOT EXISTS (
    SELECT 1 FROM Permissions WHERE Code = 'MenuAccess.Edit'
)
BEGIN
    INSERT INTO Permissions (Id, Code, Name, Description, Category, MenuItemId)
    VALUES (
        NEWID(),
        'MenuAccess.Edit',
        'MenuAccess.Edit',
        'Edit menu access assignments',
        'MenuAccess',
        @MenuAccessMenuId
    );
END;

-- Resolve Admin role (supports either ADMIN or ADMINISTRATOR normalization)
DECLARE @AdminRoleId UNIQUEIDENTIFIER = (
    SELECT TOP 1 Id
    FROM AspNetRoles
    WHERE NormalizedName IN ('ADMIN', 'ADMINISTRATOR')
       OR Name = 'Admin'
    ORDER BY CASE
        WHEN NormalizedName = 'ADMIN' THEN 1
        WHEN NormalizedName = 'ADMINISTRATOR' THEN 2
        ELSE 3
    END
);

IF @AdminRoleId IS NOT NULL
BEGIN
    -- Grant MenuAccess.View
    INSERT INTO RolePermissions (Id, RoleId, PermissionsId)
    SELECT NEWID(), @AdminRoleId, p.Id
    FROM Permissions p
    WHERE p.Code = 'MenuAccess.View'
      AND NOT EXISTS (
          SELECT 1
          FROM RolePermissions rp
          WHERE rp.RoleId = @AdminRoleId
            AND rp.PermissionsId = p.Id
      );

    -- Grant MenuAccess.Edit
    INSERT INTO RolePermissions (Id, RoleId, PermissionsId)
    SELECT NEWID(), @AdminRoleId, p.Id
    FROM Permissions p
    WHERE p.Code = 'MenuAccess.Edit'
      AND NOT EXISTS (
          SELECT 1
          FROM RolePermissions rp
          WHERE rp.RoleId = @AdminRoleId
            AND rp.PermissionsId = p.Id
      );
END;

-- Verification
SELECT p.Id, p.Code, p.Name, p.Category, p.MenuItemId
FROM Permissions p
WHERE p.Code IN ('MenuAccess.View', 'MenuAccess.Edit')
ORDER BY p.Code;

SELECT r.Name AS RoleName, r.NormalizedName, p.Code
FROM RolePermissions rp
JOIN AspNetRoles r ON r.Id = rp.RoleId
JOIN Permissions p ON p.Id = rp.PermissionsId
WHERE p.Code IN ('MenuAccess.View', 'MenuAccess.Edit')
ORDER BY r.Name, p.Code;
