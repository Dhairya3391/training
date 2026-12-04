-- Role permissions — appraisal_portal
-- Reconciler feedback: roles and what each role may do must be
-- manageable data, not hardcoded logic. These three tables do that:
-- add a permission with one INSERT, grant/revoke with one
-- INSERT/DELETE — no schema change, no code change.
--
-- employee.role (ENUM) is left untouched on purpose, so every
-- existing seed and demo query keeps working. appRole.name holds
-- the same 6 values as the ENUM text, and the auth check joins
-- on e.role = arp.roleName. (An ENUM cannot be a foreign key —
-- if roles ever need renaming, migrate employee.role to a roleId
-- FK then. Until that day this is enough.)
-- Table names use the app- prefix like appUser: bare `role` would
-- clash with the MySQL 8 ROLE keyword.
-- Author: dhairya

USE appraisal_portal;

DROP TABLE IF EXISTS appRolePermission;
DROP TABLE IF EXISTS permission;
DROP TABLE IF EXISTS appRole;

-- One row per title, matches the employee.role ENUM text.
CREATE TABLE appRole (
    name        VARCHAR(50) PRIMARY KEY,
    description VARCHAR(255) NULL
);

-- One row per thing the portal can allow or deny.
CREATE TABLE permission (
    id          INT AUTO_INCREMENT PRIMARY KEY,
    code        VARCHAR(50) NOT NULL UNIQUE,
    description VARCHAR(255) NULL
);

-- Which role may do what. Grant = INSERT a row, revoke = DELETE it.
CREATE TABLE appRolePermission (
    roleName     VARCHAR(50) NOT NULL,
    permissionId INT NOT NULL,
    PRIMARY KEY (roleName, permissionId),
    FOREIGN KEY (roleName) REFERENCES appRole (name),
    FOREIGN KEY (permissionId) REFERENCES permission (id)
);

-- The 6 titles from the org chart.
INSERT INTO appRole (name, description) VALUES
    ('JrDeveloper',          'entry level, no direct reports'),
    ('SrDeveloper',          'experienced individual contributor'),
    ('TeamLead',             'manages a small group of developers'),
    ('AssistantProjectLead', 'one level under ProjectLead'),
    ('ProjectLead',          'owns the project, top of the org chart'),
    ('ProjectArchitect',     'technical authority, not a manager');

-- Everything the portal gates on a role.
INSERT INTO permission (code, description) VALUES
    ('contribution.create',    'log own contributions'),
    ('contribution.view.team', 'see the team contributions grid'),
    ('review.give',            'submit a review about someone'),
    ('review.view.own',        'see reviews written about me'),
    ('review.view.team',       'see reviews inside my team'),
    ('review.view.all',        'see every review in the company'),
    ('period.lock',            'lock or unlock a quarter'),
    ('user.manage',            'create logins and assign roles');

-- Grants. TeamLead intentionally matches SrDeveloper: same
-- capabilities, wider scope via the org tree (managerId), not the role.
INSERT INTO appRolePermission (roleName, permissionId) VALUES
    ('JrDeveloper',          1),
    ('JrDeveloper',          3),
    ('JrDeveloper',          4),
    ('SrDeveloper',          1),
    ('SrDeveloper',          2),
    ('SrDeveloper',          3),
    ('SrDeveloper',          4),
    ('SrDeveloper',          5),
    ('TeamLead',             1),
    ('TeamLead',             2),
    ('TeamLead',             3),
    ('TeamLead',             4),
    ('TeamLead',             5),
    ('AssistantProjectLead', 1),
    ('AssistantProjectLead', 2),
    ('AssistantProjectLead', 3),
    ('AssistantProjectLead', 4),
    ('AssistantProjectLead', 5),
    ('AssistantProjectLead', 7),
    ('ProjectLead',          1),
    ('ProjectLead',          2),
    ('ProjectLead',          3),
    ('ProjectLead',          4),
    ('ProjectLead',          5),
    ('ProjectLead',          6),
    ('ProjectLead',          7),
    ('ProjectLead',          8),
    ('ProjectArchitect',     1),
    ('ProjectArchitect',     2),
    ('ProjectArchitect',     3),
    ('ProjectArchitect',     4),
    ('ProjectArchitect',     5),
    ('ProjectArchitect',     6);

-- What may a TeamLead do?
SELECT p.code, p.description
FROM appRolePermission arp
JOIN permission p ON p.id = arp.permissionId
WHERE arp.roleName = 'TeamLead'
ORDER BY p.code;

-- The auth check the API runs: may ajay (SrDeveloper) lock a period?
-- Returns 1 row (allowed) or 0 rows (denied).
SELECT e.name, p.code
FROM employee e
JOIN appRolePermission arp ON arp.roleName = e.role
JOIN permission p ON p.id = arp.permissionId
WHERE e.email = 'ajay@mail.com'
  AND p.code = 'period.lock'
LIMIT 1;

-- Full matrix: how many permissions each role holds.
SELECT arp.roleName, COUNT(arp.permissionId) AS permissionCount
FROM appRolePermission arp
GROUP BY arp.roleName
ORDER BY permissionCount, arp.roleName;

-- use: INSERT INTO appRolePermission ... = grant; DELETE ... = revoke.
-- Manage without schema changes: grant period.lock to TeamLead,
-- verify, then revoke it again to leave the seed untouched.
INSERT INTO appRolePermission (roleName, permissionId) VALUES ('TeamLead', 7);  -- grant

SELECT arp.roleName, COUNT(arp.permissionId) AS permissionCount
FROM appRolePermission arp
WHERE arp.roleName = 'TeamLead'
GROUP BY arp.roleName;

DELETE FROM appRolePermission  -- revoke
WHERE roleName = 'TeamLead' AND permissionId = 7;
