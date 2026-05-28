SET NOCOUNT ON;
SET XACT_ABORT ON;

IF OBJECT_ID(N'dbo.MenuItems', N'U') IS NULL
    THROW 53001, 'MenuItems table not found. Run SQL/Identity_Permission_Tables_Create.sql first.', 1;

IF OBJECT_ID(N'dbo.Permissions', N'U') IS NULL
    THROW 53002, 'Permissions table not found. Run SQL/Identity_Permission_Tables_Create.sql first.', 1;

IF OBJECT_ID(N'dbo.RoleMenuItems', N'U') IS NULL
    THROW 53003, 'RoleMenuItems table not found. Run SQL/Identity_Permission_Tables_Create.sql first.', 1;

IF OBJECT_ID(N'dbo.RolePermissions', N'U') IS NULL
    THROW 53004, 'RolePermissions table not found. Run SQL/Identity_Permission_Tables_Create.sql first.', 1;

IF OBJECT_ID(N'dbo.AspNetRoles', N'U') IS NULL
    THROW 53005, 'AspNetRoles table not found. Ensure ASP.NET Identity base tables exist first.', 1;

DECLARE @SystemSettingsMenuId UNIQUEIDENTIFIER = 'C1A57C63-EC72-47D2-9E8E-5CC2D9769001';
DECLARE @SecurityMenuId UNIQUEIDENTIFIER = 'C1A57C63-EC72-47D2-9E8E-5CC2D9769002';
DECLARE @UserRolesMenuId UNIQUEIDENTIFIER = 'C1A57C63-EC72-47D2-9E8E-5CC2D9769003';
DECLARE @PermissionMenuId UNIQUEIDENTIFIER = 'C1A57C63-EC72-47D2-9E8E-5CC2D9769004';

DECLARE @MenuAccessViewPermissionId UNIQUEIDENTIFIER = 'C1A57C63-EC72-47D2-9E8E-5CC2D9769101';
DECLARE @MenuAccessEditPermissionId UNIQUEIDENTIFIER = 'C1A57C63-EC72-47D2-9E8E-5CC2D9769102';

BEGIN TRY
    BEGIN TRAN;

    -- Ensure baseline role dataset exists.
    IF NOT EXISTS (SELECT 1 FROM dbo.AspNetRoles WHERE NormalizedName = N'ADMIN' OR Name = N'Admin')
        INSERT INTO dbo.AspNetRoles (Id, Name, NormalizedName, ConcurrencyStamp)
        VALUES (NEWID(), N'Admin', N'ADMIN', CONVERT(NVARCHAR(36), NEWID()));

    IF NOT EXISTS (SELECT 1 FROM dbo.AspNetRoles WHERE NormalizedName = N'SUPERVISOR' OR Name = N'Supervisor')
        INSERT INTO dbo.AspNetRoles (Id, Name, NormalizedName, ConcurrencyStamp)
        VALUES (NEWID(), N'Supervisor', N'SUPERVISOR', CONVERT(NVARCHAR(36), NEWID()));

    IF NOT EXISTS (SELECT 1 FROM dbo.AspNetRoles WHERE NormalizedName = N'MANAGER' OR Name = N'Manager')
        INSERT INTO dbo.AspNetRoles (Id, Name, NormalizedName, ConcurrencyStamp)
        VALUES (NEWID(), N'Manager', N'MANAGER', CONVERT(NVARCHAR(36), NEWID()));

    IF NOT EXISTS (SELECT 1 FROM dbo.AspNetRoles WHERE NormalizedName = N'AUDITOR' OR Name = N'Auditor')
        INSERT INTO dbo.AspNetRoles (Id, Name, NormalizedName, ConcurrencyStamp)
        VALUES (NEWID(), N'Auditor', N'AUDITOR', CONVERT(NVARCHAR(36), NEWID()));

    IF NOT EXISTS (SELECT 1 FROM dbo.AspNetRoles WHERE NormalizedName = N'USER' OR Name = N'User')
        INSERT INTO dbo.AspNetRoles (Id, Name, NormalizedName, ConcurrencyStamp)
        VALUES (NEWID(), N'User', N'USER', CONVERT(NVARCHAR(36), NEWID()));

    DECLARE @AdminRoleId UNIQUEIDENTIFIER =
    (
        SELECT TOP (1) r.Id
        FROM dbo.AspNetRoles r
        WHERE r.NormalizedName IN (N'ADMIN', N'ADMINISTRATOR')
           OR r.Name = N'Admin'
        ORDER BY CASE
            WHEN r.NormalizedName = N'ADMIN' THEN 1
            WHEN r.NormalizedName = N'ADMINISTRATOR' THEN 2
            WHEN r.Name = N'Admin' THEN 3
            ELSE 4
        END
    );

    IF @AdminRoleId IS NULL
        THROW 53006, 'Admin role not found in AspNetRoles.', 1;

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
            SortOrder = 20,
            IsEnabled = 1
        WHERE Id = @UserRolesMenuId;
    ELSE
        INSERT INTO dbo.MenuItems (Id, ParentId, DisplayName, Controller, Action, Area, IconClass, SortOrder, IsEnabled)
        VALUES (@UserRolesMenuId, @SecurityMenuId, N'User Roles', N'UserRole', N'Index', NULL, N'fa-solid fa-user-shield', 20, 1);

    IF EXISTS (SELECT 1 FROM dbo.MenuItems WHERE Id = @PermissionMenuId)
        UPDATE dbo.MenuItems
        SET ParentId = @SecurityMenuId,
            DisplayName = N'Permissions',
            Controller = N'MenuAccess',
            Action = N'Index',
            Area = NULL,
            IconClass = N'fa-solid fa-key',
            SortOrder = 10,
            IsEnabled = 1
        WHERE Id = @PermissionMenuId;
    ELSE
        INSERT INTO dbo.MenuItems (Id, ParentId, DisplayName, Controller, Action, Area, IconClass, SortOrder, IsEnabled)
        VALUES (@PermissionMenuId, @SecurityMenuId, N'Permissions', N'MenuAccess', N'Index', NULL, N'fa-solid fa-key', 10, 1);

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

        -- Keep all menus in this branch Admin-only.
    DELETE rm
    FROM dbo.RoleMenuItems rm
        WHERE rm.MenuItemId IN (@SystemSettingsMenuId, @SecurityMenuId, @UserRolesMenuId, @PermissionMenuId)
      AND rm.RoleId <> @AdminRoleId;

    DELETE rp
    FROM dbo.RolePermissions rp
    INNER JOIN dbo.Permissions p ON p.Id = rp.PermissionsId
    WHERE p.Code IN (N'MenuAccess.View', N'MenuAccess.Edit')
      AND rp.RoleId <> @AdminRoleId;

    IF NOT EXISTS
    (
        SELECT 1
        FROM dbo.RoleMenuItems rm
        WHERE rm.RoleId = @AdminRoleId
          AND rm.MenuItemId = @SystemSettingsMenuId
    )
        INSERT INTO dbo.RoleMenuItems (Id, RoleId, MenuItemId)
        VALUES (NEWID(), @AdminRoleId, @SystemSettingsMenuId);

    IF NOT EXISTS
    (
        SELECT 1
        FROM dbo.RoleMenuItems rm
        WHERE rm.RoleId = @AdminRoleId
          AND rm.MenuItemId = @SecurityMenuId
    )
        INSERT INTO dbo.RoleMenuItems (Id, RoleId, MenuItemId)
        VALUES (NEWID(), @AdminRoleId, @SecurityMenuId);

    IF NOT EXISTS
    (
        SELECT 1
        FROM dbo.RoleMenuItems rm
        WHERE rm.RoleId = @AdminRoleId
          AND rm.MenuItemId = @UserRolesMenuId
    )
        INSERT INTO dbo.RoleMenuItems (Id, RoleId, MenuItemId)
        VALUES (NEWID(), @AdminRoleId, @UserRolesMenuId);

    IF NOT EXISTS
    (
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
