DECLARE @ApplicationDataId UNIQUEIDENTIFIER;

IF NOT EXISTS (
    SELECT 1 FROM MenuItems WHERE DisplayName = 'Application Data'
)
BEGIN
    SET @ApplicationDataId = NEWID();

    INSERT INTO MenuItems
    (Id, ParentId, DisplayName, Controller, Action, Area, IconClass, SortOrder, IsEnabled)
    VALUES
    (@ApplicationDataId, NULL, 'Application Data', NULL, NULL, NULL, 'fa fa-dashcube', 2, 1);
END
ELSE
BEGIN
    SELECT @ApplicationDataId = Id
    FROM MenuItems
    WHERE DisplayName = 'Application Data';
END

INSERT INTO MenuItems (Id, ParentId, DisplayName, Controller, Action, Area, IconClass, SortOrder, IsEnabled)
SELECT NEWID(), @ApplicationDataId, v.DisplayName, v.Controller, v.Action, NULL, v.Icon, v.SortOrder, 1
FROM (VALUES
    ('Actions', 'Actions', 'Index', 'fa fa-bolt', 1),
    ('Affected Party', 'AffectedParty', 'Index', 'fa fa-tags', 2),
    ('Category Definitions', NULL, NULL, 'fa fa-sliders-h', 3),
    ('Delay Reason', 'DelayReason', 'Index', 'fa fa-question-circle', 4),
    ('Incidents', NULL, NULL, 'fa fa-sliders-h', 5),
    ('Locations', 'Location', 'Index', 'fa fa-location-pin', 6),
    ('Product Group', 'ProductGroup', 'Index', 'fa fa-boxes-stacked', 7),
    ('Profile Definitions', NULL, NULL, 'fa fa-sliders-h', 8),
    ('Responsible Person', 'ResponsiblePerson', 'Index', 'fa fa-tasks', 9),
    ('Risk & Priority', 'RiskPriority', 'Index', 'fa fa-arrow-up', 10),
    ('Root Cause', 'RootCause', 'Index', 'fa fa-magnifying-glass', 11),
    ('Type Definitions', NULL, NULL, 'fa fa-sliders-h', 12),
    ('Status', 'Status', 'Index', 'fa fa-spinner', 13),
    ('Title Alignment', 'TitleAlignment', 'Index', 'fa fa-align-right', 14)
) v(DisplayName, Controller, Action, Icon, SortOrder)
WHERE NOT EXISTS (
    SELECT 1 FROM MenuItems m WHERE m.DisplayName = v.DisplayName
);

DECLARE @IncidentsId UNIQUEIDENTIFIER;

SELECT @IncidentsId = Id
FROM MenuItems
WHERE DisplayName = 'Incidents';

INSERT INTO MenuItems (Id, ParentId, DisplayName, Controller, Action, Area, IconClass, SortOrder, IsEnabled)
SELECT NEWID(), @IncidentsId, v.DisplayName, v.Controller, v.Action, NULL, v.Icon, v.SortOrder, 1
FROM (VALUES
    ('Incident Source', 'IncidentSource', 'Index', 'fa fa-exclamation-triangle', 1),
    ('Incident Title', 'IncidentTitle', 'Index', 'fa fa-heading', 2)
) v(DisplayName, Controller, Action, Icon, SortOrder)
WHERE NOT EXISTS (
    SELECT 1 FROM MenuItems m WHERE m.DisplayName = v.DisplayName
);

DECLARE @ProfileDefId UNIQUEIDENTIFIER;

SELECT @ProfileDefId = Id
FROM MenuItems
WHERE DisplayName = 'Profile Definitions';

INSERT INTO MenuItems (Id, ParentId, DisplayName, Controller, Action, Area, IconClass, SortOrder, IsEnabled)
SELECT NEWID(), @ProfileDefId, v.DisplayName, v.Controller, v.Action, NULL, v.Icon, v.SortOrder, 1
FROM (VALUES
    ('Handheld Profile', 'HandheldProfile', 'Index', 'fa fa-tablet-screen-button', 1),
    ('Report Profile', 'ReportProfile', 'Index', 'fa fa-book', 2),
    ('User Profile', 'UserProfile', 'Index', 'fa fa-user-cog', 3)
) v(DisplayName, Controller, Action, Icon, SortOrder)
WHERE NOT EXISTS (
    SELECT 1 FROM MenuItems m WHERE m.DisplayName = v.DisplayName
);

DECLARE @TypeDefId UNIQUEIDENTIFIER;

SELECT @TypeDefId = Id
FROM MenuItems
WHERE DisplayName = 'Type Definitions';

INSERT INTO MenuItems (Id, ParentId, DisplayName, Controller, Action, Area, IconClass, SortOrder, IsEnabled)
SELECT NEWID(), @TypeDefId, v.DisplayName, v.Controller, v.Action, NULL, v.Icon, v.SortOrder, 1
FROM (VALUES
    ('Business Types', 'BusinessType', 'Index', 'fa fa-briefcase', 1),
    ('Incident Types', 'IncidentType', 'Index', 'fa fa-indent', 2),
    ('Question Types', 'QuestionType', 'Index', 'fa fa-question', 3),
    ('Non Conformance Types', 'NonConformanceType', 'Index', 'fa fa-circle-xmark', 4)
) v(DisplayName, Controller, Action, Icon, SortOrder)
WHERE NOT EXISTS (
    SELECT 1 FROM MenuItems m WHERE m.DisplayName = v.DisplayName
);
