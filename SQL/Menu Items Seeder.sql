-- =========================
-- MENU ITEMS SEED (CORRECTED)
-- =========================

-- Root Level
DECLARE @Dashboard UNIQUEIDENTIFIER = NEWID();
DECLARE @Admin UNIQUEIDENTIFIER = NEWID();
DECLARE @Accounts UNIQUEIDENTIFIER = NEWID();
DECLARE @Audits UNIQUEIDENTIFIER = NEWID();
DECLARE @SystemSettings UNIQUEIDENTIFIER = NEWID();
DECLARE @Reports UNIQUEIDENTIFIER = NEWID();

-- Admin Level 1
DECLARE @AppSettings UNIQUEIDENTIFIER = NEWID();
DECLARE @AppData UNIQUEIDENTIFIER = NEWID();
DECLARE @DbUtilities UNIQUEIDENTIFIER = NEWID();

-- Level 2
DECLARE @EmailTemplate UNIQUEIDENTIFIER = NEWID();
DECLARE @CategoryDefs UNIQUEIDENTIFIER = NEWID();
DECLARE @Incidents UNIQUEIDENTIFIER = NEWID();
DECLARE @ProfileDefs UNIQUEIDENTIFIER = NEWID();
DECLARE @TypeDefs UNIQUEIDENTIFIER = NEWID();

-- =========================
-- ROOT MENUS
-- =========================
BEGIN TRAN
INSERT INTO MenuItems (Id, ParentId, DisplayName, Controller, Action, Area, IconClass, SortOrder, IsEnabled)
VALUES
(@Dashboard, NULL, 'Dashboard', 'Dashboard', 'Index', NULL, 'fa-solid fa-gauge-high', 1, 1),
(@Admin, NULL, 'Admin', NULL, NULL, NULL, 'fa-solid fa-user-gear', 2, 1),
(@Accounts, NULL, 'Accounts', NULL, NULL, NULL, 'fa-solid fa-sitemap', 3, 1),
(@Audits, NULL, 'Audits', NULL, NULL, NULL, 'fa-solid fa-list-check', 4, 1),
(@SystemSettings, NULL, 'System Settings', NULL, NULL, NULL, 'fa-solid fa-gears', 5, 1),
(@Reports, NULL, 'Reports', NULL, NULL, NULL, 'fa-solid fa-book', 6, 1);

-- =========================
-- ADMIN LEVEL 1
-- =========================

INSERT INTO MenuItems (Id, ParentId, DisplayName, Controller, Action, Area, IconClass, SortOrder, IsEnabled)
VALUES
(@AppSettings, @Admin, 'Application Settings', NULL, NULL, NULL, 'fa-solid fa-sliders-h', 1, 1),
(@AppData, @Admin, 'Application Data', NULL, NULL, NULL, 'fa-solid fa-dashcube', 2, 1),
(@DbUtilities, @Admin, 'Database Utilities', NULL, NULL, NULL, 'fa-solid fa-database', 3, 1);

-- =========================
-- APPLICATION SETTINGS
-- =========================

INSERT INTO MenuItems (Id, ParentId, DisplayName, Controller, Action, Area, IconClass, SortOrder, IsEnabled)
VALUES
(NEWID(), @AppSettings, 'Language Profiles', 'Profile', 'Index', NULL, 'fa fa-language', 1, 1),
(NEWID(), @AppSettings, 'User', 'User', 'Index', NULL, 'fa fa-users', 2, 1),
(NEWID(), @AppSettings, 'Contacts', 'Contact', 'Index', NULL, 'fa fa-contact-book', 3, 1),
(NEWID(), @AppSettings, 'Distribution Lists', 'DistributionList', 'Index', NULL, 'fa fa-list-check', 4, 1),
(NEWID(), @AppSettings, 'Handheld', 'Handheld', 'Index', NULL, 'fa fa-tablet-alt', 5, 1),
(NEWID(), @AppSettings, 'Merge Fields', 'MergeField', 'Index', NULL, 'fa fa-list-ol', 6, 1),
(NEWID(), @AppSettings, 'Cover Letter', 'CoverLetter', 'Index', NULL, 'fa fa-file-alt', 7, 1),
(@EmailTemplate, @AppSettings, 'Email Template', NULL, NULL, NULL, 'fa-solid fa-envelopes-bulk', 8, 1),
(NEWID(), @AppSettings, 'Audit Group', 'AuditGroup', 'Index', NULL, 'fas fa-stamp', 9, 1);

-- Email Template children
INSERT INTO MenuItems (Id, ParentId, DisplayName, Controller, Action, Area, IconClass, SortOrder, IsEnabled)
VALUES
(NEWID(), @EmailTemplate, 'Type', 'TemplateType', 'Index', NULL, 'fa-solid fa-envelope-open-text', 1, 1),
(NEWID(), @EmailTemplate, 'Template', 'EmailTemplate', 'Index', NULL, 'fa-regular fa-paper-plane', 2, 1);

-- =========================
-- APPLICATION DATA
-- =========================

INSERT INTO MenuItems (Id, ParentId, DisplayName, Controller, Action, Area, IconClass, SortOrder, IsEnabled)
VALUES
(NEWID(), @AppData, 'Actions', 'Actions', 'Index', NULL, 'fa-solid fa-bolt', 1, 1),
(NEWID(), @AppData, 'Affected Party', 'AffectedParty', 'Index', NULL, 'fa-solid fa-tags', 2, 1),
(@CategoryDefs, @AppData, 'Category Definitions', NULL, NULL, NULL, 'fa-solid fa-sliders-h', 3, 1),
(NEWID(), @AppData, 'Delay Reason', 'DelayReason', 'Index', NULL, 'fa-solid fa-question-circle', 4, 1),
(@Incidents, @AppData, 'Incidents', NULL, NULL, NULL, 'fa-solid fa-sliders-h', 5, 1),
(NEWID(), @AppData, 'Locations', 'Location', 'Index', NULL, 'fa-solid fa-location-pin', 6, 1),
(NEWID(), @AppData, 'Product Group', 'ProductGroup', 'Index', NULL, 'fa-solid fa-boxes-stacked', 7, 1),
(@ProfileDefs, @AppData, 'Profile Definitions', NULL, NULL, NULL, 'fa-solid fa-sliders-h', 8, 1),
(NEWID(), @AppData, 'Responsible Person', 'ResponsiblePerson', 'Index', NULL, 'fa-solid fa-tasks', 9, 1),
(NEWID(), @AppData, 'Risk & Priority', 'RiskPriority', 'Index', NULL, 'fa-solid fa-arrow-up', 10, 1),
(NEWID(), @AppData, 'Root Cause', 'RootCause', 'Index', NULL, 'fa-solid fa-magnifying-glass', 11, 1),
(@TypeDefs, @AppData, 'Type Definitions', NULL, NULL, NULL, 'fa-solid fa-sliders-h', 12, 1),
(NEWID(), @AppData, 'Status', 'Status', 'Index', NULL, 'fa-solid fa-spinner', 13, 1),
(NEWID(), @AppData, 'Title Alignment', 'TitleAlignment', 'Index', NULL, 'fa-solid fa-align-right', 14, 1);

-- Category Definitions
INSERT INTO MenuItems (Id, ParentId, DisplayName, Controller, Action, Area, IconClass, SortOrder, IsEnabled)
VALUES
(NEWID(), @CategoryDefs, 'Department', 'DepartmentCategory', 'Index', NULL, 'fa-solid fa-grip', 1, 1),
(NEWID(), @CategoryDefs, 'Question', 'QuestionCategory', 'Index', NULL, 'fa fa-file-import', 2, 1),
(NEWID(), @CategoryDefs, 'Actions Question Category', 'ActionsQuestionCategory', 'Index', NULL, 'fa fa-database', 3, 1);

-- Incidents
INSERT INTO MenuItems VALUES
(NEWID(), @Incidents, 'Incident Source', 'IncidentSource', 'Index', NULL, 'fa-solid fa-exclamation-triangle', 1, 1),
(NEWID(), @Incidents, 'Incident Title', 'IncidentTitle', 'Index', NULL, 'fa-solid fa-heading', 2, 1);

-- Profile Definitions
INSERT INTO MenuItems VALUES
(NEWID(), @ProfileDefs, 'Handheld Profile', 'HandheldProfile', 'Index', NULL, 'fa-solid fa-tablet-screen-button', 1, 1),
(NEWID(), @ProfileDefs, 'Report Profile', 'ReportProfile', 'Index', NULL, 'fa-solid fa-book', 2, 1),
(NEWID(), @ProfileDefs, 'User Profile', 'UserProfile', 'Index', NULL, 'fa-solid fa-user-cog', 3, 1);

-- Type Definitions
INSERT INTO MenuItems VALUES
(NEWID(), @TypeDefs, 'Business Types', 'BusinessType', 'Index', NULL, 'fa-solid fa-briefcase', 1, 1),
(NEWID(), @TypeDefs, 'Incident Types', 'IncidentType', 'Index', NULL, 'fa-solid fa-indent', 2, 1),
(NEWID(), @TypeDefs, 'Question Types', 'QuestionType', 'Index', NULL, 'fa-solid fa-question', 3, 1),
(NEWID(), @TypeDefs, 'Non Conformance Types', 'NonConformanceType', 'Index', NULL, 'fa-solid fa-circle-xmark', 4, 1);

-- =========================
-- DATABASE UTILITIES
-- =========================

INSERT INTO MenuItems (Id, ParentId, DisplayName, Controller, Action, Area, IconClass, SortOrder, IsEnabled)
VALUES
(NEWID(), @DbUtilities, 'Import Audits', 'Audit', 'ImportAudits', NULL, 'fa fa-file-import', 1, 1),
(NEWID(), @DbUtilities, 'Data Cleaning', 'Settings', 'DataCleaning', NULL, 'fa fa-database', 2, 1);

-- =========================
-- OTHER ROOT MENUS
-- =========================

-- =========================
-- Accounts
-- =========================
INSERT INTO MenuItems (Id, ParentId, DisplayName, Controller, Action, Area, IconClass, SortOrder, IsEnabled)
VALUES
(NEWID(), @Accounts, 'View Accounts', 'Accounts', 'Index', NULL, 'fa-solid fa-users', 1, 1),
(NEWID(), @Accounts, 'Add New UserAccount', 'Accounts', 'Create', NULL, 'fa-solid fa-user-plus', 2, 1);

-- =========================
-- Audits
-- =========================
INSERT INTO MenuItems (Id, ParentId, DisplayName, Controller, Action, Area, IconClass, SortOrder, IsEnabled)
VALUES
(NEWID(), @Audits, 'Audits', 'Audit', 'Index', NULL, 'fa-solid fa-clipboard-list', 1, 1),
(NEWID(), @Audits, 'New Audit', 'AuditWizard', 'Wizard', NULL, 'fa-solid fa-plus-circle', 2, 1);

-- =========================
-- System Settings
-- =========================
INSERT INTO MenuItems (Id, ParentId, DisplayName, Controller, Action, Area, IconClass, SortOrder, IsEnabled)
VALUES
(NEWID(), @SystemSettings, 'General', 'SystemSettings', 'General', NULL, 'fa-solid fa-sliders', 1, 1),
(NEWID(), @SystemSettings, 'Security', 'SystemSettings', 'Security', NULL, 'fa-solid fa-shield-halved', 2, 1);

-- =========================
-- Reports
-- =========================
INSERT INTO MenuItems (Id, ParentId, DisplayName, Controller, Action, Area, IconClass, SortOrder, IsEnabled)
VALUES
(NEWID(), @Reports, 'Summary Report', 'Reports', 'Summary', NULL, 'fa-solid fa-chart-pie', 1, 1),
(NEWID(), @Reports, 'Detailed Report', 'Reports', 'Detailed', NULL, 'fa-solid fa-chart-line', 2, 1);

--COMMIT TRAN
--ROLLBACK TRAN

-- SANITY CHECK
SELECT * FROM MenuItems ORDER BY ParentId, SortOrder;
