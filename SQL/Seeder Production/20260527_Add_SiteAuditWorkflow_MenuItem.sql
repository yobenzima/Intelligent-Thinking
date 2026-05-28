-- ============================================================
-- Site Audit Workflow Configuration – Menu Item + Role Access
-- Date   : 2026-05-27
-- Feature: /SiteAuditWorkflow (SiteAuditWorkflowController.Index)
-- Parent : System Settings (A5E7C27F-4016-44CC-B412-4C20B9B3A001)
-- Roles  : Administrator, Manager
-- ============================================================

DECLARE @NewMenuItemId UNIQUEIDENTIFIER = NEWID();

-- ── 1. Insert the menu item ──────────────────────────────────
IF NOT EXISTS (
    SELECT 1 FROM MenuItems
    WHERE DisplayName = 'Site Audit Workflow'
      AND ParentId     = 'A5E7C27F-4016-44CC-B412-4C20B9B3A001'
)
BEGIN
    INSERT INTO MenuItems
        (Id, ParentId, DisplayName, Controller, Action, Area, IconClass, SortOrder, IsEnabled)
    VALUES
        (
            @NewMenuItemId,
            'A5E7C27F-4016-44CC-B412-4C20B9B3A001',   -- System Settings parent
            'Site Audit Workflow',
            'SiteAuditWorkflow',
            'Index',
            NULL,
            'fa-solid fa-diagram-project',
            10,          -- appended after existing System Settings children (General=1, Security=2); adjust as needed
            1
        );
END
ELSE
BEGIN
    -- Already exists – retrieve its Id so the role assignments below still run
    SELECT @NewMenuItemId = Id
    FROM MenuItems
    WHERE DisplayName = 'Site Audit Workflow'
      AND ParentId     = 'A5E7C27F-4016-44CC-B412-4C20B9B3A001';
END

-- ── 2. Resolve role IDs ──────────────────────────────────────
DECLARE @AdminRoleId   UNIQUEIDENTIFIER = (SELECT Id FROM AspNetRoles WHERE NormalizedName = 'ADMIN');
DECLARE @ManagerRoleId UNIQUEIDENTIFIER = (SELECT Id FROM AspNetRoles WHERE NormalizedName = 'MANAGER');

-- ── 3. Grant access – idempotent (skip if already assigned) ──
INSERT INTO RoleMenuItems (Id, RoleId, MenuItemId)
SELECT NEWID(), r.RoleId, @NewMenuItemId
FROM (VALUES
    (@AdminRoleId),
    (@ManagerRoleId)
) r(RoleId)
WHERE r.RoleId IS NOT NULL
  AND NOT EXISTS (
    SELECT 1
    FROM RoleMenuItems rmi
    WHERE rmi.RoleId    = r.RoleId
      AND rmi.MenuItemId = @NewMenuItemId
  );

-- ── 4. Verify ────────────────────────────────────────────────
SELECT
    mi.Id,
    mi.DisplayName,
    mi.Controller,
    mi.Action,
    mi.IconClass,
    mi.SortOrder,
    r.NormalizedName AS GrantedRole
FROM MenuItems mi
JOIN RoleMenuItems rmi ON rmi.MenuItemId = mi.Id
JOIN AspNetRoles   r   ON r.Id = rmi.RoleId
WHERE mi.Id = @NewMenuItemId;
