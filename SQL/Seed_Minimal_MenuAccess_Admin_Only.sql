SET NOCOUNT ON;
SET XACT_ABORT ON;

IF OBJECT_ID(N'dbo.MenuItems', N'U') IS NULL
    THROW 50001, 'MenuItems table not found. Run SQL/Identity_Permission_Tables_Create.sql first.', 1;

IF OBJECT_ID(N'dbo.Permissions', N'U') IS NULL
    THROW 50002, 'Permissions table not found. Run SQL/Identity_Permission_Tables_Create.sql first.', 1;

IF OBJECT_ID(N'dbo.RoleMenuItems', N'U') IS NULL
    THROW 50003, 'RoleMenuItems table not found. Run SQL/Identity_Permission_Tables_Create.sql first.', 1;

IF OBJECT_ID(N'dbo.RolePermissions', N'U') IS NULL
    THROW 50004, 'RolePermissions table not found. Run SQL/Identity_Permission_Tables_Create.sql first.', 1;

IF OBJECT_ID(N'dbo.AspNetRoles', N'U') IS NULL
    THROW 50006, 'AspNetRoles table not found. Ensure Identity base tables exist first.', 1;

-- Ensure base roles exist for a complete role dataset.
IF NOT EXISTS (SELECT 1 FROM dbo.AspNetRoles WHERE NormalizedName = N'ADMIN' OR Name = N'Admin')
BEGIN
    INSERT INTO dbo.AspNetRoles (Id, Name, NormalizedName, ConcurrencyStamp)
    VALUES (NEWID(), N'Admin', N'ADMIN', CONVERT(NVARCHAR(36), NEWID()));
END;

IF NOT EXISTS (SELECT 1 FROM dbo.AspNetRoles WHERE NormalizedName = N'SUPERVISOR' OR Name = N'Supervisor')
BEGIN
    INSERT INTO dbo.AspNetRoles (Id, Name, NormalizedName, ConcurrencyStamp)
    VALUES (NEWID(), N'Supervisor', N'SUPERVISOR', CONVERT(NVARCHAR(36), NEWID()));
END;

IF NOT EXISTS (SELECT 1 FROM dbo.AspNetRoles WHERE NormalizedName = N'MANAGER' OR Name = N'Manager')
BEGIN
    INSERT INTO dbo.AspNetRoles (Id, Name, NormalizedName, ConcurrencyStamp)
    VALUES (NEWID(), N'Manager', N'MANAGER', CONVERT(NVARCHAR(36), NEWID()));
END;

IF NOT EXISTS (SELECT 1 FROM dbo.AspNetRoles WHERE NormalizedName = N'AUDITOR' OR Name = N'Auditor')
BEGIN
    INSERT INTO dbo.AspNetRoles (Id, Name, NormalizedName, ConcurrencyStamp)
    VALUES (NEWID(), N'Auditor', N'AUDITOR', CONVERT(NVARCHAR(36), NEWID()));
END;

IF NOT EXISTS (SELECT 1 FROM dbo.AspNetRoles WHERE NormalizedName = N'USER' OR Name = N'User')
BEGIN
    INSERT INTO dbo.AspNetRoles (Id, Name, NormalizedName, ConcurrencyStamp)
    VALUES (NEWID(), N'User', N'USER', CONVERT(NVARCHAR(36), NEWID()));
END;

DECLARE @SystemSettingsMenuId UNIQUEIDENTIFIER = 'A5E7C27F-4016-44CC-B412-4C20B9B3A001';
DECLARE @SecurityMenuId UNIQUEIDENTIFIER = 'A5E7C27F-4016-44CC-B412-4C20B9B3A002';
DECLARE @UserRolesMenuId UNIQUEIDENTIFIER = 'A5E7C27F-4016-44CC-B412-4C20B9B3A003';
DECLARE @PermissionMenuId UNIQUEIDENTIFIER = 'A5E7C27F-4016-44CC-B412-4C20B9B3A004';

DECLARE @MenuAccessViewPermissionId UNIQUEIDENTIFIER = 'A5E7C27F-4016-44CC-B412-4C20B9B3A101';
DECLARE @MenuAccessEditPermissionId UNIQUEIDENTIFIER = 'A5E7C27F-4016-44CC-B412-4C20B9B3A102';

DECLARE @Roles TABLE
(
    RoleId UNIQUEIDENTIFIER NOT NULL,
    RoleName NVARCHAR(256) NULL,
    NormalizedName NVARCHAR(256) NULL,
    IsAdmin BIT NOT NULL
);

INSERT INTO @Roles (RoleId, RoleName, NormalizedName, IsAdmin)
SELECT
    r.Id,
    r.Name,
    r.NormalizedName,
    CASE
        WHEN r.NormalizedName IN (N'ADMIN', N'ADMINISTRATOR') OR r.Name = N'Admin' THEN 1
        ELSE 0
    END AS IsAdmin
FROM dbo.AspNetRoles r;

DECLARE @AdminRoleId UNIQUEIDENTIFIER = (
    SELECT TOP (1) r.RoleId
    FROM @Roles r
    WHERE r.IsAdmin = 1
    ORDER BY CASE
        WHEN r.NormalizedName = N'ADMIN' THEN 1
        WHEN r.NormalizedName = N'ADMINISTRATOR' THEN 2
        WHEN r.RoleName = N'Admin' THEN 3
        ELSE 4
    END
);

IF @AdminRoleId IS NULL
    THROW 50005, 'Admin role not found in AspNetRoles. Seed roles first.', 1;

BEGIN TRY
    BEGIN TRAN;

    IF EXISTS (SELECT 1 FROM dbo.MenuItems WHERE Id = @SystemSettingsMenuId)
        UPDATE dbo.MenuItems
           SET ParentId = NULL,
               DisplayName = N'System Settings',
               Controller = NULL,
               Action = NULL,
               Area = NULL,
               IconClass = N'fa-solid fa-gears',
               SortOrder = 900,
               IsEnabled = 1
         WHERE Id = @SystemSettingsMenuId;
    ELSE
        INSERT INTO dbo.MenuItems (Id, ParentId, DisplayName, Controller, Action, Area, IconClass, SortOrder, IsEnabled)
        VALUES (@SystemSettingsMenuId, NULL, N'System Settings', NULL, NULL, NULL, N'fa-solid fa-gears', 900, 1);

    IF EXISTS (SELECT 1 FROM dbo.MenuItems WHERE Id = @SecurityMenuId)
        UPDATE dbo.MenuItems
           SET ParentId = @SystemSettingsMenuId,
               DisplayName = N'Security',
               Controller = NULL,
               Action = NULL,
               Area = NULL,
               IconClass = N'fa-solid fa-shield-halved',
               SortOrder = 10,
               IsEnabled = 1
         WHERE Id = @SecurityMenuId;
    ELSE
        INSERT INTO dbo.MenuItems (Id, ParentId, DisplayName, Controller, Action, Area, IconClass, SortOrder, IsEnabled)
        VALUES (@SecurityMenuId, @SystemSettingsMenuId, N'Security', NULL, NULL, NULL, N'fa-solid fa-shield-halved', 10, 1);

    IF EXISTS (SELECT 1 FROM dbo.MenuItems WHERE Id = @UserRolesMenuId)
        UPDATE dbo.MenuItems
           SET ParentId = @SecurityMenuId,
               DisplayName = N'User Roles',
               Controller = N'UserRole',
               Action = N'Index',
               Area = NULL,
               IconClass = N'fa-solid fa-user-shield',
               SortOrder = 10,
               IsEnabled = 1
         WHERE Id = @UserRolesMenuId;
    ELSE
        INSERT INTO dbo.MenuItems (Id, ParentId, DisplayName, Controller, Action, Area, IconClass, SortOrder, IsEnabled)
        VALUES (@UserRolesMenuId, @SecurityMenuId, N'User Roles', N'UserRole', N'Index', NULL, N'fa-solid fa-user-shield', 10, 1);

    IF EXISTS (SELECT 1 FROM dbo.MenuItems WHERE Id = @PermissionMenuId)
        UPDATE dbo.MenuItems
           SET ParentId = @UserRolesMenuId,
               DisplayName = N'Permission',
               Controller = N'MenuAccess',
               Action = N'Index',
               Area = NULL,
               IconClass = N'fa-solid fa-key',
               SortOrder = 20,
               IsEnabled = 1
         WHERE Id = @PermissionMenuId;
    ELSE
        INSERT INTO dbo.MenuItems (Id, ParentId, DisplayName, Controller, Action, Area, IconClass, SortOrder, IsEnabled)
        VALUES (@PermissionMenuId, @UserRolesMenuId, N'Permission', N'MenuAccess', N'Index', NULL, N'fa-solid fa-key', 20, 1);

    IF EXISTS (SELECT 1 FROM dbo.Permissions WHERE Id = @MenuAccessViewPermissionId)
        UPDATE dbo.Permissions
           SET Code = N'MenuAccess.View',
               Name = N'View Menu Access',
               Description = N'View menu access matrix',
               Category = N'MenuAccess',
               MenuItemId = @PermissionMenuId
         WHERE Id = @MenuAccessViewPermissionId;
    ELSE IF EXISTS (SELECT 1 FROM dbo.Permissions WHERE Code = N'MenuAccess.View')
        UPDATE dbo.Permissions
           SET Name = N'View Menu Access',
               Description = N'View menu access matrix',
               Category = N'MenuAccess',
               MenuItemId = @PermissionMenuId
         WHERE Code = N'MenuAccess.View';
    ELSE
        INSERT INTO dbo.Permissions (Id, Code, Name, Description, Category, MenuItemId)
        VALUES (@MenuAccessViewPermissionId, N'MenuAccess.View', N'View Menu Access', N'View menu access matrix', N'MenuAccess', @PermissionMenuId);

    IF EXISTS (SELECT 1 FROM dbo.Permissions WHERE Id = @MenuAccessEditPermissionId)
        UPDATE dbo.Permissions
           SET Code = N'MenuAccess.Edit',
               Name = N'Edit Menu Access',
               Description = N'Edit menu access assignments',
               Category = N'MenuAccess',
               MenuItemId = @PermissionMenuId
         WHERE Id = @MenuAccessEditPermissionId;
    ELSE IF EXISTS (SELECT 1 FROM dbo.Permissions WHERE Code = N'MenuAccess.Edit')
        UPDATE dbo.Permissions
           SET Name = N'Edit Menu Access',
               Description = N'Edit menu access assignments',
               Category = N'MenuAccess',
               MenuItemId = @PermissionMenuId
         WHERE Code = N'MenuAccess.Edit';
    ELSE
        INSERT INTO dbo.Permissions (Id, Code, Name, Description, Category, MenuItemId)
        VALUES (@MenuAccessEditPermissionId, N'MenuAccess.Edit', N'Edit Menu Access', N'Edit menu access assignments', N'MenuAccess', @PermissionMenuId);

        -- Keep this dataset complete for all roles by mapping the top-level menus
        -- from AspNetRoles into RoleMenuItems.
        INSERT INTO dbo.RoleMenuItems (Id, RoleId, MenuItemId)
        SELECT NEWID(), r.RoleId, @SystemSettingsMenuId
        FROM @Roles r
        WHERE NOT EXISTS
        (
                SELECT 1
                FROM dbo.RoleMenuItems rm
                WHERE rm.RoleId = r.RoleId
                    AND rm.MenuItemId = @SystemSettingsMenuId
        );

        INSERT INTO dbo.RoleMenuItems (Id, RoleId, MenuItemId)
        SELECT NEWID(), r.RoleId, @SecurityMenuId
        FROM @Roles r
        WHERE NOT EXISTS
        (
                SELECT 1
                FROM dbo.RoleMenuItems rm
                WHERE rm.RoleId = r.RoleId
                    AND rm.MenuItemId = @SecurityMenuId
        );

        -- Keep User Roles and Permission menus Admin-only.
        DELETE rm
        FROM dbo.RoleMenuItems rm
        WHERE rm.MenuItemId IN (@UserRolesMenuId, @PermissionMenuId)
            AND rm.RoleId <> @AdminRoleId;

    DELETE rp
    FROM dbo.RolePermissions rp
    INNER JOIN dbo.Permissions p ON p.Id = rp.PermissionsId
    WHERE p.Code IN (N'MenuAccess.View', N'MenuAccess.Edit')
      AND rp.RoleId <> @AdminRoleId;

    IF NOT EXISTS (
        SELECT 1
        FROM dbo.RoleMenuItems rm
        WHERE rm.RoleId = @AdminRoleId
          AND rm.MenuItemId = @UserRolesMenuId
    )
        INSERT INTO dbo.RoleMenuItems (Id, RoleId, MenuItemId)
        VALUES (NEWID(), @AdminRoleId, @UserRolesMenuId);

    IF NOT EXISTS (
        SELECT 1
        FROM dbo.RoleMenuItems rm
        WHERE rm.RoleId = @AdminRoleId
          AND rm.MenuItemId = @PermissionMenuId
    )
        INSERT INTO dbo.RoleMenuItems (Id, RoleId, MenuItemId)
        VALUES (NEWID(), @AdminRoleId, @PermissionMenuId);

    INSERT INTO dbo.RolePermissions (Id, RoleId, PermissionsId)
    SELECT NEWID(), @AdminRoleId, p.Id
    FROM dbo.Permissions p
    WHERE p.Code IN (N'MenuAccess.View', N'MenuAccess.Edit')
      AND NOT EXISTS
      (
          SELECT 1
          FROM dbo.RolePermissions rp
          WHERE rp.RoleId = @AdminRoleId
            AND rp.PermissionsId = p.Id
      );

    COMMIT TRAN;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0
        ROLLBACK TRAN;

    THROW;
END CATCH;

SELECT m.Id, m.ParentId, m.DisplayName, m.Controller, m.Action, m.SortOrder, m.IsEnabled
FROM dbo.MenuItems m
WHERE m.Id IN (@SystemSettingsMenuId, @SecurityMenuId, @UserRolesMenuId, @PermissionMenuId)
ORDER BY m.SortOrder;

SELECT r.Name AS RoleName, m.DisplayName
FROM dbo.RoleMenuItems rm
INNER JOIN dbo.AspNetRoles r ON r.Id = rm.RoleId
INNER JOIN dbo.MenuItems m ON m.Id = rm.MenuItemId
WHERE m.Id IN (@SystemSettingsMenuId, @SecurityMenuId, @UserRolesMenuId, @PermissionMenuId)
ORDER BY r.Name, m.DisplayName;

SELECT r.Name AS RoleName, p.Code
FROM dbo.RolePermissions rp
INNER JOIN dbo.AspNetRoles r ON r.Id = rp.RoleId
INNER JOIN dbo.Permissions p ON p.Id = rp.PermissionsId
WHERE p.Code IN (N'MenuAccess.View', N'MenuAccess.Edit')
ORDER BY r.Name, p.Code;

SELECT
        r.Name AS RoleName,
        CAST(CASE WHEN EXISTS
        (
                SELECT 1
                FROM dbo.RoleMenuItems rm
                WHERE rm.RoleId = r.Id
                    AND rm.MenuItemId = @SystemSettingsMenuId
        ) THEN 1 ELSE 0 END AS BIT) AS HasSystemSettings,
        CAST(CASE WHEN EXISTS
        (
                SELECT 1
                FROM dbo.RoleMenuItems rm
                WHERE rm.RoleId = r.Id
                    AND rm.MenuItemId = @SecurityMenuId
        ) THEN 1 ELSE 0 END AS BIT) AS HasSecurity,
        CAST(CASE WHEN EXISTS
        (
                SELECT 1
                FROM dbo.RoleMenuItems rm
                WHERE rm.RoleId = r.Id
                    AND rm.MenuItemId = @UserRolesMenuId
        ) THEN 1 ELSE 0 END AS BIT) AS HasUserRoles,
        CAST(CASE WHEN EXISTS
        (
                SELECT 1
                FROM dbo.RoleMenuItems rm
                WHERE rm.RoleId = r.Id
                    AND rm.MenuItemId = @PermissionMenuId
        ) THEN 1 ELSE 0 END AS BIT) AS HasPermissionMenu,
        CAST(CASE WHEN EXISTS
        (
                SELECT 1
                FROM dbo.RolePermissions rp
                INNER JOIN dbo.Permissions p ON p.Id = rp.PermissionsId
                WHERE rp.RoleId = r.Id
                    AND p.Code = N'MenuAccess.View'
        ) THEN 1 ELSE 0 END AS BIT) AS HasMenuAccessView,
        CAST(CASE WHEN EXISTS
        (
                SELECT 1
                FROM dbo.RolePermissions rp
                INNER JOIN dbo.Permissions p ON p.Id = rp.PermissionsId
                WHERE rp.RoleId = r.Id
                    AND p.Code = N'MenuAccess.Edit'
        ) THEN 1 ELSE 0 END AS BIT) AS HasMenuAccessEdit
FROM dbo.AspNetRoles r
ORDER BY r.Name;
