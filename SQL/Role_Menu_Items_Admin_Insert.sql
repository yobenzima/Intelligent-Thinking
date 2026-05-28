
--Step 1 — Recursive CTE for Application Data Tree
WITH MenuTree AS
(
    SELECT Id, ParentId, DisplayName
    FROM MenuItems
    WHERE DisplayName = 'Application Data'

    UNION ALL

    SELECT m.Id, m.ParentId, m.DisplayName
    FROM MenuItems m
    INNER JOIN MenuTree mt ON m.ParentId = mt.Id
)
--Step 2 — Admin (Full Access)
INSERT INTO RoleMenuItems (Id, RoleId, MenuItemId)
SELECT NEWID(), r.Id, mt.Id
FROM AspNetRoles r
CROSS JOIN MenuTree mt
WHERE r.Name = 'Admin'
AND NOT EXISTS (
    SELECT 1 FROM RoleMenuItems rm
    WHERE rm.RoleId = r.Id
    AND rm.MenuItemId = mt.Id
);

-- Menu Access - Admin
INSERT INTO RolePermissions (Id, RoleId, PermissionsId)
SELECT 
    NEWID(),
    r.Id,
    p.Id
FROM AspNetRoles r
CROSS JOIN Permissions p
WHERE r.Name = 'Admin'
AND p.Code LIKE 'MenuAccess.%';



