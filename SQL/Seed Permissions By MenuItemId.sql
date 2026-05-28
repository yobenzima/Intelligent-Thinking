-- =========================
-- PERMISSIONS SEED
-- =========================

-- Create / View / Edit / Delete for each actionable menu
BEGIN TRAN
INSERT INTO Permissions (Id, Code, [Name], [Description], Category, MenuItemId)
SELECT 
    NEWID(),
    CONCAT(REPLACE(m.DisplayName, ' ', ''), '.', p.ActionName) AS Code,
    p.ActionName AS Name,
    CONCAT(p.ActionName, ' ', LOWER(
        CASE 
            WHEN RIGHT(m.DisplayName, 1) = 's'
                THEN LEFT(m.DisplayName, LEN(m.DisplayName) - 1)
            ELSE m.DisplayName
        END
    )) AS Description,
    m.DisplayName AS Category,
    m.Id
FROM MenuItems m
CROSS JOIN (
    SELECT 'Create' AS ActionName UNION ALL
    SELECT 'View' UNION ALL
    SELECT 'Edit' UNION ALL
    SELECT 'Delete'
) p
WHERE 
    m.Controller IS NOT NULL
    AND m.Action IS NOT NULL;
     

--ROLLBACK TRAN
--COMMIT TRAN

-- SANITY CHECK
SELECT TOP 50 * FROM Permissions
ORDER BY Category, Code;

-- CHECK FOR DUPLICATES
SELECT Code, COUNT(*)
FROM Permissions
GROUP BY Code
HAVING COUNT(*) > 1;
