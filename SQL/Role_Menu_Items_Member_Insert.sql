-- Member (Curated Access)
-- Actions
-- Affected Party
-- Locations
-- Product Group
-- Responsible Person
-- Status

INSERT INTO RoleMenuItems (Id, RoleId, MenuItemId)
SELECT NEWID(), r.Id, m.Id
FROM AspNetRoles r
JOIN MenuItems m ON m.DisplayName IN (
    'Application Data',
    'Actions',
    'Affected Party',
    'Locations',
    'Product Group',
    'Responsible Person',
    'Status'
)
WHERE r.Name = 'Member'
AND NOT EXISTS (
    SELECT 1 FROM RoleMenuItems rm
    WHERE rm.RoleId = r.Id
    AND rm.MenuItemId = m.Id
);
