  -- ReadOnly (Minimal)
 --Application Data
 --Locations
 --Status

INSERT INTO RoleMenuItems (Id, RoleId, MenuItemId)
SELECT NEWID(), r.Id, m.Id
FROM AspNetRoles r
JOIN MenuItems m ON m.DisplayName IN (
    'Application Data',
    'Locations',
    'Status'
)
WHERE r.Name = 'ReadOnly'
AND NOT EXISTS (
    SELECT 1 FROM RoleMenuItems rm
    WHERE rm.RoleId = r.Id
    AND rm.MenuItemId = m.Id
);
