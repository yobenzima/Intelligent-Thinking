-- DUMMY ROLES
--1. Administrator  → Full system control
--2. Manager        → Operational control (can manage data/users in scope)
--3. Supervisor     → Review/approve workflows
--4. Auditor        → Read-only, compliance visibility
--5. User           → Standard end-user access

INSERT INTO AspNetRoles (
    Id,
    Name,
    NormalizedName,
    ConcurrencyStamp
)
VALUES
-- Administrator (full access)
(NEWID(), 'Administrator', 'ADMINISTRATOR', NEWID()),

-- Manager (business operations)
(NEWID(), 'Manager', 'MANAGER', NEWID()),

-- Supervisor (approval / oversight)
(NEWID(), 'Supervisor', 'SUPERVISOR', NEWID()),

-- Auditor (read-only compliance)
(NEWID(), 'Auditor', 'AUDITOR', NEWID()),

-- Standard user
(NEWID(), 'User', 'USER', NEWID());

--VERIFY
SELECT Id, Name, NormalizedName
FROM AspNetRoles;