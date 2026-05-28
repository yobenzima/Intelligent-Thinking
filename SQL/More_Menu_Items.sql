-- MenuAccess permissions
INSERT INTO Permissions (Id, Code, Name, Description, Category)
VALUES
(NEWID(), 'MenuAccess.View',   'MenuAccess.View',   'View menu access matrix', 'MenuAccess'),
(NEWID(), 'MenuAccess.Edit',   'MenuAccess.Edit',   'Edit menu access assignments', 'MenuAccess'),
(NEWID(), 'MenuAccess.Create', 'MenuAccess.Create', 'Create menu access rules', 'MenuAccess'),
(NEWID(), 'MenuAccess.Delete', 'MenuAccess.Delete', 'Delete menu access rules', 'MenuAccess');