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

BEGIN TRY
    BEGIN TRAN;

    -- Ensure base roles exist.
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

    DECLARE @AdminRoleId UNIQUEIDENTIFIER =
    (
        SELECT TOP (1) RoleId
        FROM @Roles
        WHERE IsAdmin = 1
        ORDER BY CASE
            WHEN NormalizedName = N'ADMIN' THEN 1
            WHEN NormalizedName = N'ADMINISTRATOR' THEN 2
            WHEN RoleName = N'Admin' THEN 3
            ELSE 4
        END
    );

    IF @AdminRoleId IS NULL
        THROW 50005, 'Admin role not found in AspNetRoles. Seed roles first.', 1;

    -- Seed map from Menu Items Seeder.sql.
    -- Intentionally excludes System Settings and its descendants.
    DECLARE @Seed TABLE
    (
        MenuKey NVARCHAR(100) NOT NULL PRIMARY KEY,
        ParentKey NVARCHAR(100) NULL,
        DisplayName NVARCHAR(256) NOT NULL,
        Controller NVARCHAR(128) NULL,
        Action NVARCHAR(128) NULL,
        Area NVARCHAR(128) NULL,
        IconClass NVARCHAR(256) NULL,
        SortOrder INT NOT NULL,
        IsEnabled BIT NOT NULL,
        IsRoot BIT NOT NULL,
        MenuId UNIQUEIDENTIFIER NULL
    );

    INSERT INTO @Seed (MenuKey, ParentKey, DisplayName, Controller, Action, Area, IconClass, SortOrder, IsEnabled, IsRoot)
    VALUES
    -- Root
    (N'Dashboard', NULL, N'Dashboard', N'Dashboard', N'Index', NULL, N'fa-solid fa-gauge-high', 1, 1, 1),
    (N'Admin', NULL, N'Admin', NULL, NULL, NULL, N'fa-solid fa-user-gear', 2, 1, 1),
    (N'Accounts', NULL, N'Accounts', NULL, NULL, NULL, N'fa-solid fa-sitemap', 3, 1, 1),
    (N'Audits', NULL, N'Audits', NULL, NULL, NULL, N'fa-solid fa-list-check', 4, 1, 1),
    (N'Reports', NULL, N'Reports', NULL, NULL, NULL, N'fa-solid fa-book', 6, 1, 1),
    (N'Home', NULL, N'Home', N'Home', N'Index', NULL, N'fa-solid fa-house', 7, 1, 1),

    -- Admin level 1
    (N'Admin.ApplicationSettings', N'Admin', N'Application Settings', NULL, NULL, NULL, N'fa-solid fa-sliders-h', 1, 1, 0),
    (N'Admin.ApplicationData', N'Admin', N'Application Data', NULL, NULL, NULL, N'fa-solid fa-dashcube', 2, 1, 0),
    (N'Admin.DatabaseUtilities', N'Admin', N'Database Utilities', NULL, NULL, NULL, N'fa-solid fa-database', 3, 1, 0),

    -- Application Settings leaves
    (N'Admin.ApplicationSettings.LanguageProfiles', N'Admin.ApplicationSettings', N'Language Profiles', N'Profile', N'Index', NULL, N'fa fa-language', 1, 1, 0),
    (N'Admin.ApplicationSettings.User', N'Admin.ApplicationSettings', N'User', N'User', N'Index', NULL, N'fa fa-users', 2, 1, 0),
    (N'Admin.ApplicationSettings.Contacts', N'Admin.ApplicationSettings', N'Contacts', N'Contact', N'Index', NULL, N'fa fa-contact-book', 3, 1, 0),
    (N'Admin.ApplicationSettings.DistributionLists', N'Admin.ApplicationSettings', N'Distribution Lists', N'DistributionList', N'Index', NULL, N'fa fa-list-check', 4, 1, 0),
    (N'Admin.ApplicationSettings.Handheld', N'Admin.ApplicationSettings', N'Handheld', N'Handheld', N'Index', NULL, N'fa fa-tablet-alt', 5, 1, 0),
    (N'Admin.ApplicationSettings.MergeFields', N'Admin.ApplicationSettings', N'Merge Fields', N'MergeField', N'Index', NULL, N'fa fa-list-ol', 6, 1, 0),
    (N'Admin.ApplicationSettings.CoverLetter', N'Admin.ApplicationSettings', N'Cover Letter', N'CoverLetter', N'Index', NULL, N'fa fa-file-alt', 7, 1, 0),
    (N'Admin.ApplicationSettings.EmailTemplate', N'Admin.ApplicationSettings', N'Email Template', NULL, NULL, NULL, N'fa-solid fa-envelopes-bulk', 8, 1, 0),
    (N'Admin.ApplicationSettings.AuditGroup', N'Admin.ApplicationSettings', N'Audit Group', N'AuditGroup', N'Index', NULL, N'fas fa-stamp', 9, 1, 0),

    -- Email Template children
    (N'Admin.ApplicationSettings.EmailTemplate.Type', N'Admin.ApplicationSettings.EmailTemplate', N'Type', N'TemplateType', N'Index', NULL, N'fa-solid fa-envelope-open-text', 1, 1, 0),
    (N'Admin.ApplicationSettings.EmailTemplate.Template', N'Admin.ApplicationSettings.EmailTemplate', N'Template', N'EmailTemplate', N'Index', NULL, N'fa-regular fa-paper-plane', 2, 1, 0),

    -- Application Data level 2
    (N'Admin.ApplicationData.Actions', N'Admin.ApplicationData', N'Actions', N'Actions', N'Index', NULL, N'fa-solid fa-bolt', 1, 1, 0),
    (N'Admin.ApplicationData.AffectedParty', N'Admin.ApplicationData', N'Affected Party', N'AffectedParty', N'Index', NULL, N'fa-solid fa-tags', 2, 1, 0),
    (N'Admin.ApplicationData.CategoryDefinitions', N'Admin.ApplicationData', N'Category Definitions', NULL, NULL, NULL, N'fa-solid fa-sliders-h', 3, 1, 0),
    (N'Admin.ApplicationData.DelayReason', N'Admin.ApplicationData', N'Delay Reason', N'DelayReason', N'Index', NULL, N'fa-solid fa-question-circle', 4, 1, 0),
    (N'Admin.ApplicationData.Incidents', N'Admin.ApplicationData', N'Incidents', NULL, NULL, NULL, N'fa-solid fa-sliders-h', 5, 1, 0),
    (N'Admin.ApplicationData.Locations', N'Admin.ApplicationData', N'Locations', N'Location', N'Index', NULL, N'fa-solid fa-location-pin', 6, 1, 0),
    (N'Admin.ApplicationData.ProductGroup', N'Admin.ApplicationData', N'Product Group', N'ProductGroup', N'Index', NULL, N'fa-solid fa-boxes-stacked', 7, 1, 0),
    (N'Admin.ApplicationData.ProfileDefinitions', N'Admin.ApplicationData', N'Profile Definitions', NULL, NULL, NULL, N'fa-solid fa-sliders-h', 8, 1, 0),
    (N'Admin.ApplicationData.ResponsiblePerson', N'Admin.ApplicationData', N'Responsible Person', N'ResponsiblePerson', N'Index', NULL, N'fa-solid fa-tasks', 9, 1, 0),
    (N'Admin.ApplicationData.RiskPriority', N'Admin.ApplicationData', N'Risk & Priority', N'RiskPriority', N'Index', NULL, N'fa-solid fa-arrow-up', 10, 1, 0),
    (N'Admin.ApplicationData.RootCause', N'Admin.ApplicationData', N'Root Cause', N'RootCause', N'Index', NULL, N'fa-solid fa-magnifying-glass', 11, 1, 0),
    (N'Admin.ApplicationData.TypeDefinitions', N'Admin.ApplicationData', N'Type Definitions', NULL, NULL, NULL, N'fa-solid fa-sliders-h', 12, 1, 0),
    (N'Admin.ApplicationData.Status', N'Admin.ApplicationData', N'Status', N'Status', N'Index', NULL, N'fa-solid fa-spinner', 13, 1, 0),
    (N'Admin.ApplicationData.TitleAlignment', N'Admin.ApplicationData', N'Title Alignment', N'TitleAlignment', N'Index', NULL, N'fa-solid fa-align-right', 14, 1, 0),

    -- Category Definitions children
    (N'Admin.ApplicationData.CategoryDefinitions.Department', N'Admin.ApplicationData.CategoryDefinitions', N'Department', N'DepartmentCategory', N'Index', NULL, N'fa-solid fa-grip', 1, 1, 0),
    (N'Admin.ApplicationData.CategoryDefinitions.Question', N'Admin.ApplicationData.CategoryDefinitions', N'Question', N'QuestionCategory', N'Index', NULL, N'fa fa-file-import', 2, 1, 0),
    (N'Admin.ApplicationData.CategoryDefinitions.ActionsQuestionCategory', N'Admin.ApplicationData.CategoryDefinitions', N'Actions Question Category', N'ActionsQuestionCategory', N'Index', NULL, N'fa fa-database', 3, 1, 0),

    -- Incidents children
    (N'Admin.ApplicationData.Incidents.IncidentSource', N'Admin.ApplicationData.Incidents', N'Incident Source', N'IncidentSource', N'Index', NULL, N'fa-solid fa-exclamation-triangle', 1, 1, 0),
    (N'Admin.ApplicationData.Incidents.IncidentTitle', N'Admin.ApplicationData.Incidents', N'Incident Title', N'IncidentTitle', N'Index', NULL, N'fa-solid fa-heading', 2, 1, 0),

    -- Profile Definitions children
    (N'Admin.ApplicationData.ProfileDefinitions.HandheldProfile', N'Admin.ApplicationData.ProfileDefinitions', N'Handheld Profile', N'HandheldProfile', N'Index', NULL, N'fa-solid fa-tablet-screen-button', 1, 1, 0),
    (N'Admin.ApplicationData.ProfileDefinitions.ReportProfile', N'Admin.ApplicationData.ProfileDefinitions', N'Report Profile', N'ReportProfile', N'Index', NULL, N'fa-solid fa-book', 2, 1, 0),
    (N'Admin.ApplicationData.ProfileDefinitions.UserProfile', N'Admin.ApplicationData.ProfileDefinitions', N'User Profile', N'UserProfile', N'Index', NULL, N'fa-solid fa-user-cog', 3, 1, 0),

    -- Type Definitions children
    (N'Admin.ApplicationData.TypeDefinitions.BusinessTypes', N'Admin.ApplicationData.TypeDefinitions', N'Business Types', N'BusinessType', N'Index', NULL, N'fa-solid fa-briefcase', 1, 1, 0),
    (N'Admin.ApplicationData.TypeDefinitions.IncidentTypes', N'Admin.ApplicationData.TypeDefinitions', N'Incident Types', N'IncidentType', N'Index', NULL, N'fa-solid fa-indent', 2, 1, 0),
    (N'Admin.ApplicationData.TypeDefinitions.QuestionTypes', N'Admin.ApplicationData.TypeDefinitions', N'Question Types', N'QuestionType', N'Index', NULL, N'fa-solid fa-question', 3, 1, 0),
    (N'Admin.ApplicationData.TypeDefinitions.NonConformanceTypes', N'Admin.ApplicationData.TypeDefinitions', N'Non Conformance Types', N'NonConformanceType', N'Index', NULL, N'fa-solid fa-circle-xmark', 4, 1, 0),

    -- Database Utilities leaves
    (N'Admin.DatabaseUtilities.ImportAudits', N'Admin.DatabaseUtilities', N'Import Audits', N'Audit', N'ImportAudits', NULL, N'fa fa-file-import', 1, 1, 0),
    (N'Admin.DatabaseUtilities.DataCleaning', N'Admin.DatabaseUtilities', N'Data Cleaning', N'Settings', N'DataCleaning', NULL, N'fa fa-database', 2, 1, 0),

    -- Accounts leaves
    (N'Accounts.ViewAccounts', N'Accounts', N'View Accounts', N'Accounts', N'Index', NULL, N'fa-solid fa-users', 1, 1, 0),
    (N'Accounts.AddNewUserAccount', N'Accounts', N'Add New UserAccount', N'Accounts', N'Create', NULL, N'fa-solid fa-user-plus', 2, 1, 0),

    -- Audits leaves
    (N'Audits.Audits', N'Audits', N'Audits', N'Audit', N'Index', NULL, N'fa-solid fa-clipboard-list', 1, 1, 0),
    (N'Audits.NewAudit', N'Audits', N'New Audit', N'AuditWizard', N'Wizard', NULL, N'fa-solid fa-plus-circle', 2, 1, 0),

    -- Reports leaves
    (N'Reports.SummaryReport', N'Reports', N'Summary Report', N'Reports', N'Summary', NULL, N'fa-solid fa-chart-pie', 1, 1, 0),
    (N'Reports.DetailedReport', N'Reports', N'Detailed Report', N'Reports', N'Detailed', NULL, N'fa-solid fa-chart-line', 2, 1, 0);

    DECLARE @k NVARCHAR(100),
            @pk NVARCHAR(100),
            @name NVARCHAR(256),
            @controller NVARCHAR(128),
            @action NVARCHAR(128),
            @area NVARCHAR(128),
            @icon NVARCHAR(256),
            @sort INT,
            @enabled BIT,
            @root BIT,
            @parentId UNIQUEIDENTIFIER,
            @menuId UNIQUEIDENTIFIER;

        -- Remove old My Account branch if it exists from previous seeds.
        DECLARE @MyAccountDelete TABLE (MenuItemId UNIQUEIDENTIFIER PRIMARY KEY);

        ;WITH ToDelete AS
        (
                SELECT Id, ParentId
                FROM dbo.MenuItems
                WHERE DisplayName = N'My Account'
                    AND ParentId IS NULL

                UNION ALL

                SELECT m.Id, m.ParentId
                FROM dbo.MenuItems m
                INNER JOIN ToDelete td ON m.ParentId = td.Id
        )
        INSERT INTO @MyAccountDelete (MenuItemId)
        SELECT td.Id
        FROM ToDelete td;

        -- FK cleanup order:
        -- RolePermissions -> Permissions -> RoleMenuItems -> MenuItems
        DELETE rp
        FROM dbo.RolePermissions rp
        INNER JOIN dbo.Permissions p ON p.Id = rp.PermissionsId
        INNER JOIN @MyAccountDelete d ON d.MenuItemId = p.MenuItemId;

        DELETE p
        FROM dbo.Permissions p
        INNER JOIN @MyAccountDelete d ON d.MenuItemId = p.MenuItemId;

        DELETE rm
        FROM dbo.RoleMenuItems rm
        INNER JOIN @MyAccountDelete d ON d.MenuItemId = rm.MenuItemId;

        DELETE m
        FROM dbo.MenuItems m
        INNER JOIN @MyAccountDelete d ON d.MenuItemId = m.Id;

    DECLARE seed_cursor CURSOR LOCAL FAST_FORWARD FOR
        SELECT MenuKey, ParentKey, DisplayName, Controller, Action, Area, IconClass, SortOrder, IsEnabled, IsRoot
        FROM @Seed
        ORDER BY
            CASE WHEN ParentKey IS NULL THEN 0 ELSE 1 END,
            LEN(MenuKey),
            MenuKey;

    OPEN seed_cursor;
    FETCH NEXT FROM seed_cursor INTO @k, @pk, @name, @controller, @action, @area, @icon, @sort, @enabled, @root;

    WHILE @@FETCH_STATUS = 0
    BEGIN
        SELECT @parentId = MenuId FROM @Seed WHERE MenuKey = @pk;

        -- Controller/Action only allowed on final level.
        IF EXISTS (SELECT 1 FROM @Seed c WHERE c.ParentKey = @k)
        BEGIN
            SET @controller = NULL;
            SET @action = NULL;
        END;

        SELECT TOP (1) @menuId = m.Id
        FROM dbo.MenuItems m
        WHERE m.DisplayName = @name
          AND ((m.ParentId = @parentId) OR (m.ParentId IS NULL AND @parentId IS NULL));

        IF @menuId IS NULL
        BEGIN
            SET @menuId = NEWID();
            INSERT INTO dbo.MenuItems (Id, ParentId, DisplayName, Controller, Action, Area, IconClass, SortOrder, IsEnabled)
            VALUES (@menuId, @parentId, @name, @controller, @action, @area, @icon, @sort, @enabled);
        END
        ELSE
        BEGIN
            UPDATE dbo.MenuItems
            SET ParentId = @parentId,
                DisplayName = @name,
                Controller = @controller,
                Action = @action,
                Area = @area,
                IconClass = @icon,
                SortOrder = @sort,
                IsEnabled = @enabled
            WHERE Id = @menuId;
        END;

        UPDATE @Seed SET MenuId = @menuId WHERE MenuKey = @k;

        SET @menuId = NULL;
        FETCH NEXT FROM seed_cursor INTO @k, @pk, @name, @controller, @action, @area, @icon, @sort, @enabled, @root;
    END;

    CLOSE seed_cursor;
    DEALLOCATE seed_cursor;

    -- Permission actions by menu rule:
    -- 1) Root OR parent menu (has children): View only
    -- 2) Final non-root leaves: Create/View/Edit/Delete
    DECLARE @Actions TABLE (ActionName NVARCHAR(20) NOT NULL);
    INSERT INTO @Actions (ActionName) VALUES (N'Create'), (N'View'), (N'Edit'), (N'Delete');

    ;WITH SeedWithShape AS
    (
        SELECT
            s.MenuKey,
            s.MenuId,
            s.DisplayName,
            s.IsRoot,
            CASE WHEN EXISTS (SELECT 1 FROM @Seed c WHERE c.ParentKey = s.MenuKey) THEN 1 ELSE 0 END AS HasChildren
        FROM @Seed s
        WHERE s.MenuId IS NOT NULL
    ),
    TargetPermissions AS
    (
        SELECT
            sws.MenuId,
            sws.MenuKey,
            sws.DisplayName,
            CASE
                WHEN sws.IsRoot = 1 OR sws.HasChildren = 1 THEN N'View'
                ELSE a.ActionName
            END AS ActionName
        FROM SeedWithShape sws
        LEFT JOIN @Actions a
            ON sws.IsRoot = 0
           AND sws.HasChildren = 0
    )
    MERGE dbo.Permissions AS tgt
    USING
    (
        SELECT
            NEWID() AS Id,
            tp.MenuId,
            tp.ActionName,
            CONCAT(tp.MenuKey, N'.', tp.ActionName) AS Code,
            CONCAT(tp.ActionName, N' ', tp.DisplayName) AS Name,
            CONCAT(tp.ActionName, N' access for ', tp.DisplayName) AS Description,
            tp.DisplayName AS Category
        FROM TargetPermissions tp
    ) AS src
    ON tgt.Code = src.Code
    WHEN MATCHED THEN
        UPDATE SET
            tgt.Name = src.Name,
            tgt.Description = src.Description,
            tgt.Category = src.Category,
            tgt.MenuItemId = src.MenuId
    WHEN NOT MATCHED BY TARGET THEN
        INSERT (Id, Code, Name, Description, Category, MenuItemId)
        VALUES (src.Id, src.Code, src.Name, src.Description, src.Category, src.MenuId);

    -- Remove obsolete permission actions for seeded menus where they violate the new rule.
    DELETE p
    FROM dbo.Permissions p
    INNER JOIN @Seed s ON s.MenuId = p.MenuItemId
    WHERE p.Code NOT IN
    (
        SELECT CONCAT(tp.MenuKey, N'.', tp.ActionName)
        FROM
        (
            SELECT
                sws.MenuKey,
                CASE
                    WHEN sws.IsRoot = 1 OR sws.HasChildren = 1 THEN N'View'
                    ELSE a.ActionName
                END AS ActionName
            FROM
            (
                SELECT
                    s1.MenuKey,
                    s1.IsRoot,
                    CASE WHEN EXISTS (SELECT 1 FROM @Seed c1 WHERE c1.ParentKey = s1.MenuKey) THEN 1 ELSE 0 END AS HasChildren
                FROM @Seed s1
            ) sws
            LEFT JOIN @Actions a
                ON sws.IsRoot = 0
               AND sws.HasChildren = 0
        ) tp
    );

    -- Admin-only access model for testing:
    -- grant Admin all menu rows in identity db and clear others.
    DELETE rm
    FROM dbo.RoleMenuItems rm
    WHERE rm.RoleId <> @AdminRoleId;

    INSERT INTO dbo.RoleMenuItems (Id, RoleId, MenuItemId)
    SELECT NEWID(), @AdminRoleId, m.Id
    FROM dbo.MenuItems m
    WHERE m.IsEnabled = 1
      AND NOT EXISTS
      (
          SELECT 1
          FROM dbo.RoleMenuItems rm
          WHERE rm.RoleId = @AdminRoleId
            AND rm.MenuItemId = m.Id
      );

    -- Admin-only menu permissions (only for menu-bound permissions).
    DELETE rp
    FROM dbo.RolePermissions rp
    INNER JOIN dbo.Permissions p ON p.Id = rp.PermissionsId
    WHERE rp.RoleId <> @AdminRoleId
      AND p.MenuItemId IS NOT NULL;

    INSERT INTO dbo.RolePermissions (Id, RoleId, PermissionsId)
    SELECT NEWID(), @AdminRoleId, p.Id
    FROM dbo.Permissions p
    WHERE p.MenuItemId IS NOT NULL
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

-- Verification snapshots
SELECT m.Id, m.ParentId, m.DisplayName, m.Controller, m.Action, m.SortOrder, m.IsEnabled
FROM dbo.MenuItems m
ORDER BY
    CASE WHEN m.ParentId IS NULL THEN 0 ELSE 1 END,
    m.ParentId,
    m.SortOrder,
    m.DisplayName;

SELECT p.Code, p.Name, p.Category, p.MenuItemId
FROM dbo.Permissions p
WHERE p.MenuItemId IS NOT NULL
ORDER BY p.Code;

SELECT r.Name AS RoleName, r.NormalizedName, COUNT(*) AS MenuCount
FROM dbo.RoleMenuItems rm
INNER JOIN dbo.AspNetRoles r ON r.Id = rm.RoleId
GROUP BY r.Name, r.NormalizedName
ORDER BY r.Name;

SELECT r.Name AS RoleName, r.NormalizedName, COUNT(*) AS PermissionCount
FROM dbo.RolePermissions rp
INNER JOIN dbo.AspNetRoles r ON r.Id = rp.RoleId
INNER JOIN dbo.Permissions p ON p.Id = rp.PermissionsId
WHERE p.MenuItemId IS NOT NULL
GROUP BY r.Name, r.NormalizedName
ORDER BY r.Name;

