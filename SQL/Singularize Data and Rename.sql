-- Update Name and Description based on Code
UPDATE p
SET 
    -- Name = action (Edit, View, etc.)
    Name = ActionPart,

    -- Description = "Edit contact"
    Description = CONCAT(ActionPart, ' ', LOWER(SingularEntity))
FROM Permissions p
CROSS APPLY
(
    SELECT 
        -- Split Code into parts
        LEFT(p.Code, CHARINDEX('.', p.Code) - 1) AS EntityPart,
        RIGHT(p.Code, LEN(p.Code) - CHARINDEX('.', p.Code)) AS ActionPart
) parts
CROSS APPLY
(
    SELECT 
        -- Basic singularization (remove trailing 's')
        CASE 
            WHEN RIGHT(parts.EntityPart, 1) = 's' 
                THEN LEFT(parts.EntityPart, LEN(parts.EntityPart) - 1)
            ELSE parts.EntityPart
        END AS SingularEntity
) s;