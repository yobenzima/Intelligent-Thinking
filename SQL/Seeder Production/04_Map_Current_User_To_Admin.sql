SET NOCOUNT ON;
SET XACT_ABORT ON;

IF OBJECT_ID(N'dbo.AspNetUsers', N'U') IS NULL
    THROW 54001, 'AspNetUsers table not found. Ensure ASP.NET Identity base tables exist first.', 1;

IF OBJECT_ID(N'dbo.AspNetRoles', N'U') IS NULL
    THROW 54002, 'AspNetRoles table not found. Ensure ASP.NET Identity base tables exist first.', 1;

IF OBJECT_ID(N'dbo.AspNetUserRoles', N'U') IS NULL
    THROW 54003, 'AspNetUserRoles table not found. Ensure ASP.NET Identity base tables exist first.', 1;

BEGIN TRY
    BEGIN TRAN;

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
    BEGIN
        SET @AdminRoleId = NEWID();

        INSERT INTO dbo.AspNetRoles (Id, Name, NormalizedName, ConcurrencyStamp)
        VALUES (@AdminRoleId, N'Admin', N'ADMIN', CONVERT(NVARCHAR(36), NEWID()));
    END;

    DECLARE @CurrentUserId UNIQUEIDENTIFIER = NULL;

    IF OBJECT_ID(N'dbo.RefreshTokens', N'U') IS NOT NULL
    BEGIN
        SELECT TOP (1) @CurrentUserId = rt.UserId
        FROM dbo.RefreshTokens rt
        INNER JOIN dbo.AspNetUsers u ON u.Id = rt.UserId
        ORDER BY rt.CreationDate DESC, rt.Id DESC;
    END;

    IF @CurrentUserId IS NULL
    BEGIN
        SELECT TOP (1) @CurrentUserId = u.Id
        FROM dbo.AspNetUsers u
        ORDER BY
            CASE WHEN u.LegacyUserId > 0 THEN 0 ELSE 1 END,
            u.LegacyUserId DESC,
            CASE WHEN u.EmailConfirmed = 1 THEN 0 ELSE 1 END,
            u.Email,
            u.UserName,
            u.Id DESC;
    END;

    IF @CurrentUserId IS NULL
        THROW 54004, 'No user found in AspNetUsers to map to Admin.', 1;

    IF NOT EXISTS
    (
        SELECT 1
        FROM dbo.AspNetUserRoles ur
        WHERE ur.UserId = @CurrentUserId
          AND ur.RoleId = @AdminRoleId
    )
    BEGIN
        INSERT INTO dbo.AspNetUserRoles (UserId, RoleId)
        VALUES (@CurrentUserId, @AdminRoleId);
    END;

    COMMIT TRAN;

    SELECT
        u.Id AS UserId,
        u.UserName,
        u.Email,
        r.Id AS RoleId,
        r.Name AS RoleName,
        r.NormalizedName,
        CAST(1 AS BIT) AS IsMappedToAdmin
    FROM dbo.AspNetUsers u
    INNER JOIN dbo.AspNetUserRoles ur ON ur.UserId = u.Id
    INNER JOIN dbo.AspNetRoles r ON r.Id = ur.RoleId
    WHERE u.Id = @CurrentUserId
      AND r.Id = @AdminRoleId;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0
        ROLLBACK TRAN;

    THROW;
END CATCH;
