DECLARE @ApplicationSettingsId UNIQUEIDENTIFIER = NEWID();

IF NOT EXISTS (
    SELECT 1 FROM MenuItems WHERE DisplayName = 'Application Settings'
)
BEGIN
    INSERT INTO MenuItems
    (Id, ParentId, DisplayName, Controller, Action, Area, IconClass, SortOrder, IsEnabled)
    VALUES
    (@ApplicationSettingsId, NULL, 'Application Settings', NULL, NULL, NULL, 'fa fa-sliders-h', 1, 1);
END
ELSE
BEGIN
    SELECT @ApplicationSettingsId = Id
    FROM MenuItems
    WHERE DisplayName = 'Application Settings';
END


INSERT INTO MenuItems (Id, ParentId, DisplayName, Controller, Action, Area, IconClass, SortOrder, IsEnabled)
SELECT NEWID(), @ApplicationSettingsId, v.DisplayName, v.Controller, v.Action, NULL, v.Icon, v.SortOrder, 1
FROM (VALUES
    ('Language Profiles', 'Profile', 'Index', 'fa fa-language', 1),
    ('User', 'User', 'Index', 'fa fa-users', 2),
    ('Contacts', 'Contact', 'Index', 'fa fa-contact-book', 3),
    ('Distribution Lists', 'DistributionList', 'Index', 'fa fa-list-check', 4),
    ('Handheld', 'Handheld', 'Index', 'fa fa-tablet-alt', 5),
    ('Merge Fields', 'MergeField', 'Index', 'fa fa-list-ol', 6),
    ('Cover Letter', 'CoverLetter', 'Index', 'fa fa-file-alt', 7),
    ('Email Template', NULL, NULL, 'fa fa-envelopes-bulk', 8),
    ('Audit Group', 'AuditGroup', 'Index', 'fa fa-stamp', 9)
) v(DisplayName, Controller, Action, Icon, SortOrder)
WHERE NOT EXISTS (
    SELECT 1 FROM MenuItems m
    WHERE m.DisplayName = v.DisplayName
);