-- =========================
-- STEP 1: DEPENDENT TABLES (FIRST)
-- =========================

DELETE FROM RolePermissions;
DELETE FROM RoleMenuItems;
DELETE FROM AspNetUserRoles;


-- =========================
-- STEP 2: PERMISSIONS
-- =========================

DELETE FROM Permissions;


-- =========================
-- STEP 3: MENU STRUCTURE
-- =========================

DELETE FROM MenuItems;


-- =========================
-- STEP 4: USERS & ROLES
-- =========================

DELETE FROM AspNetUsers;
DELETE FROM AspNetRoles;

-- =========================
-- STEP 5: CLAIMS, LOGINS, TOKENS
-- =========================
DELETE FROM AspNetUserClaims;
DELETE FROM AspNetUserLogins;
DELETE FROM AspNetUserTokens;

-- FORCE CLEAN 
EXEC sp_MSforeachtable "ALTER TABLE ? NOCHECK CONSTRAINT ALL";

DELETE FROM RolePermissions;
DELETE FROM RoleMenuItems;
DELETE FROM AspNetUserRoles;
DELETE FROM Permissions;
DELETE FROM MenuItems;
DELETE FROM AspNetUsers;
DELETE FROM AspNetRoles;
DELETE FROM AspNetUserClaims;
DELETE FROM AspNetUserLogins;
DELETE FROM AspNetUserTokens;

EXEC sp_MSforeachtable "ALTER TABLE ? WITH CHECK CHECK CONSTRAINT ALL";

-- VERIFY
SELECT COUNT(*) FROM AspNetRoles;
SELECT COUNT(*) FROM MenuItems;
SELECT COUNT(*) FROM Permissions;
SELECT COUNT(*) FROM RolePermissions;
SELECT COUNT(*) FROM RoleMenuItems;
SELECT COUNT(*) FROM AspNetUserClaims;
SELECT COUNT(*) FROM AspNetUserLogins;
SELECT COUNT(*) FROM AspNetUserTokens;
