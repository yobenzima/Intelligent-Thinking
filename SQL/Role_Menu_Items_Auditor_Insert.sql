WITH MenuTree AS
(
    SELECT Id, ParentId FROM MenuItems WHERE DisplayName = 'Application Data'
    UNION ALL
    SELECT m.Id, m.ParentId
    FROM MenuItems m
    INNER JOIN MenuTree mt ON m.ParentId = mt.Id
)
-- Step 4 — Auditor (Full Menu Visibility)
INSERT INTO RoleMenuItems (Id, RoleId, MenuItemId)
SELECT NEWID(), r.Id, mt.Id
FROM AspNetRoles r
CROSS JOIN MenuTree mt
WHERE r.Name = 'Auditor'
AND NOT EXISTS (
    SELECT 1 FROM RoleMenuItems rm
    WHERE rm.RoleId = r.Id
    AND rm.MenuItemId = mt.Id
);
