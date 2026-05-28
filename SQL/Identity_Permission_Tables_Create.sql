SET NOCOUNT ON;
SET XACT_ABORT ON;

BEGIN TRY
    BEGIN TRAN;

    IF OBJECT_ID(N'dbo.MenuItems', N'U') IS NULL
    BEGIN
        CREATE TABLE dbo.MenuItems
        (
            Id UNIQUEIDENTIFIER NOT NULL,
            ParentId UNIQUEIDENTIFIER NULL,
            DisplayName NVARCHAR(256) NULL,
            Controller NVARCHAR(128) NULL,
            Action NVARCHAR(128) NULL,
            Area NVARCHAR(128) NULL,
            IconClass NVARCHAR(256) NULL,
            SortOrder INT NOT NULL CONSTRAINT DF_MenuItems_SortOrder DEFAULT (-1),
            IsEnabled BIT NOT NULL CONSTRAINT DF_MenuItems_IsEnabled DEFAULT (1),
            CONSTRAINT PK_MenuItems PRIMARY KEY CLUSTERED (Id)
        );
    END;

    IF OBJECT_ID(N'dbo.Permissions', N'U') IS NULL
    BEGIN
        CREATE TABLE dbo.Permissions
        (
            Id UNIQUEIDENTIFIER NOT NULL,
            Code NVARCHAR(256) NULL,
            Name NVARCHAR(256) NULL,
            Description NVARCHAR(1024) NULL,
            Category NVARCHAR(256) NULL,
            MenuItemId UNIQUEIDENTIFIER NULL,
            CONSTRAINT PK_Permissions PRIMARY KEY CLUSTERED (Id)
        );
    END;

    IF OBJECT_ID(N'dbo.RoleMenuItems', N'U') IS NULL
    BEGIN
        CREATE TABLE dbo.RoleMenuItems
        (
            Id UNIQUEIDENTIFIER NOT NULL,
            RoleId UNIQUEIDENTIFIER NOT NULL,
            MenuItemId UNIQUEIDENTIFIER NOT NULL,
            CONSTRAINT PK_RoleMenuItems PRIMARY KEY CLUSTERED (Id)
        );
    END;

    IF OBJECT_ID(N'dbo.RolePermissions', N'U') IS NULL
    BEGIN
        CREATE TABLE dbo.RolePermissions
        (
            Id UNIQUEIDENTIFIER NOT NULL,
            RoleId UNIQUEIDENTIFIER NOT NULL,
            PermissionsId UNIQUEIDENTIFIER NOT NULL,
            CONSTRAINT PK_RolePermissions PRIMARY KEY CLUSTERED (Id)
        );
    END;

    IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_MenuItems_MenuItems_ParentId')
       AND OBJECT_ID(N'dbo.MenuItems', N'U') IS NOT NULL
    BEGIN
        ALTER TABLE dbo.MenuItems
        ADD CONSTRAINT FK_MenuItems_MenuItems_ParentId
            FOREIGN KEY (ParentId) REFERENCES dbo.MenuItems(Id)
            ON DELETE NO ACTION;
    END;

    IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_Permissions_MenuItems_MenuItemId')
       AND OBJECT_ID(N'dbo.Permissions', N'U') IS NOT NULL
       AND OBJECT_ID(N'dbo.MenuItems', N'U') IS NOT NULL
    BEGIN
        ALTER TABLE dbo.Permissions
        ADD CONSTRAINT FK_Permissions_MenuItems_MenuItemId
            FOREIGN KEY (MenuItemId) REFERENCES dbo.MenuItems(Id)
            ON DELETE NO ACTION;
    END;

    IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_RoleMenuItems_MenuItems_MenuItemId')
       AND OBJECT_ID(N'dbo.RoleMenuItems', N'U') IS NOT NULL
       AND OBJECT_ID(N'dbo.MenuItems', N'U') IS NOT NULL
    BEGIN
        ALTER TABLE dbo.RoleMenuItems
        ADD CONSTRAINT FK_RoleMenuItems_MenuItems_MenuItemId
            FOREIGN KEY (MenuItemId) REFERENCES dbo.MenuItems(Id)
            ON DELETE CASCADE;
    END;

    IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_RoleMenuItems_AspNetRoles_RoleId')
       AND OBJECT_ID(N'dbo.RoleMenuItems', N'U') IS NOT NULL
       AND OBJECT_ID(N'dbo.AspNetRoles', N'U') IS NOT NULL
    BEGIN
        ALTER TABLE dbo.RoleMenuItems
        ADD CONSTRAINT FK_RoleMenuItems_AspNetRoles_RoleId
            FOREIGN KEY (RoleId) REFERENCES dbo.AspNetRoles(Id)
            ON DELETE CASCADE;
    END;

    IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_RolePermissions_Permissions_PermissionsId')
       AND OBJECT_ID(N'dbo.RolePermissions', N'U') IS NOT NULL
       AND OBJECT_ID(N'dbo.Permissions', N'U') IS NOT NULL
    BEGIN
        ALTER TABLE dbo.RolePermissions
        ADD CONSTRAINT FK_RolePermissions_Permissions_PermissionsId
            FOREIGN KEY (PermissionsId) REFERENCES dbo.Permissions(Id)
            ON DELETE CASCADE;
    END;

    IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_RolePermissions_AspNetRoles_RoleId')
       AND OBJECT_ID(N'dbo.RolePermissions', N'U') IS NOT NULL
       AND OBJECT_ID(N'dbo.AspNetRoles', N'U') IS NOT NULL
    BEGIN
        ALTER TABLE dbo.RolePermissions
        ADD CONSTRAINT FK_RolePermissions_AspNetRoles_RoleId
            FOREIGN KEY (RoleId) REFERENCES dbo.AspNetRoles(Id)
            ON DELETE CASCADE;
    END;

    IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_MenuItems_ParentId_SortOrder' AND object_id = OBJECT_ID(N'dbo.MenuItems'))
    BEGIN
        CREATE INDEX IX_MenuItems_ParentId_SortOrder
            ON dbo.MenuItems(ParentId, SortOrder);
    END;

    IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'UX_Permissions_Code' AND object_id = OBJECT_ID(N'dbo.Permissions'))
    BEGIN
        CREATE UNIQUE INDEX UX_Permissions_Code
            ON dbo.Permissions(Code)
            WHERE Code IS NOT NULL;
    END;

    IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Permissions_MenuItemId' AND object_id = OBJECT_ID(N'dbo.Permissions'))
    BEGIN
        CREATE INDEX IX_Permissions_MenuItemId
            ON dbo.Permissions(MenuItemId);
    END;

    IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'UX_RoleMenuItems_RoleId_MenuItemId' AND object_id = OBJECT_ID(N'dbo.RoleMenuItems'))
    BEGIN
        CREATE UNIQUE INDEX UX_RoleMenuItems_RoleId_MenuItemId
            ON dbo.RoleMenuItems(RoleId, MenuItemId);
    END;

    IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_RoleMenuItems_MenuItemId' AND object_id = OBJECT_ID(N'dbo.RoleMenuItems'))
    BEGIN
        CREATE INDEX IX_RoleMenuItems_MenuItemId
            ON dbo.RoleMenuItems(MenuItemId);
    END;

    IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'UX_RolePermissions_RoleId_PermissionsId' AND object_id = OBJECT_ID(N'dbo.RolePermissions'))
    BEGIN
        CREATE UNIQUE INDEX UX_RolePermissions_RoleId_PermissionsId
            ON dbo.RolePermissions(RoleId, PermissionsId);
    END;

    IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_RolePermissions_PermissionsId' AND object_id = OBJECT_ID(N'dbo.RolePermissions'))
    BEGIN
        CREATE INDEX IX_RolePermissions_PermissionsId
            ON dbo.RolePermissions(PermissionsId);
    END;

    COMMIT TRAN;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0
        ROLLBACK TRAN;

    THROW;
END CATCH;

SELECT [TableName] = t.name
FROM sys.tables t
WHERE t.name IN (N'MenuItems', N'Permissions', N'RoleMenuItems', N'RolePermissions')
ORDER BY t.name;
