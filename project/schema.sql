-- Project 6: Developer Contribution & 360° Appraisal Portal
-- Base schema draft: 31/07
-- (13/08 - reformatted keywords to uppercase, matches the query
-- rules doc from the guidelines pack. no logic changed.)
--
-- How it maps to the portal:
--   employee is the org chart (devextreme treeview), hierarchy roles
--   reviewPeriod is the quarter filter for every grid
--   contribution is the contributions grid, appraisal report
--   review is the review entry form, appraisal report
--   appUser is the login on top of the hierarchy (jwt auth)
--   appRole, permission and appRolePermission say which role may do
--   what (reconciler feedback - permissions must be manageable
--   data, not hardcoded logic)
--
-- Notes:
--   camelCase names everywhere (company rule, no underscores).
--   Fixed lists are enums, not lookup tables - six roles will
--   not change, a table would just add joins for nothing.
--   Exception: role capabilities live in permission tables
--   (appRolePermission), because granting/revoking must be a
--   data change (INSERT/DELETE), not a schema or code change.
--   appRole.name repeats the employee.role ENUM text so existing
--   rows keep working; an ENUM cannot be a foreign key.
--   Indexes added at the end, after the tables are ready.
-- Author: dhairya

USE appraisal_portal;


-- -----------------------------------------------------------
-- employee: one row per person.
-- ManagerId points at the manager's row in this same table,
-- so the whole reporting chain is just self joins.
-- -----------------------------------------------------------
CREATE TABLE employee (
    id        INT AUTO_INCREMENT PRIMARY KEY,
    name      VARCHAR(100) NOT NULL,
    email     VARCHAR(100) NOT NULL UNIQUE,
    role      ENUM ('JrDeveloper', 'SrDeveloper', 'TeamLead',
                    'AssistantProjectLead', 'ProjectLead',
                    'ProjectArchitect') NOT NULL,
    managerId INT NULL,
    FOREIGN KEY (managerId) REFERENCES employee (id)
);


-- -----------------------------------------------------------
-- appUser: login separate from the org chart, because auth
-- concerns (username, password) are not the same as a person.
-- A row exists here only if the employee can log in.
-- -----------------------------------------------------------
CREATE TABLE appUser (
    id           INT AUTO_INCREMENT PRIMARY KEY,
    employeeId   INT NOT NULL,
    username     VARCHAR(50) NOT NULL UNIQUE,
    passwordHash VARCHAR(255) NOT NULL,
    FOREIGN KEY (employeeId) REFERENCES employee (id)
);


-- -----------------------------------------------------------
-- reviewPeriod: one quarter, the filter for all the grids.
-- IsLocked stops edits once the appraisal is finalised.
-- isLocked is boolean (maps to tinyint(1) in mysql) not int :
-- it only ever holds a true/false flag, an int would just be
-- wasted space.
-- -----------------------------------------------------------
CREATE TABLE reviewPeriod (
    id           INT AUTO_INCREMENT PRIMARY KEY,
    quarterLabel VARCHAR(20) NOT NULL,
    startDate    DATE NOT NULL,
    endDate      DATE NOT NULL,
    isLocked     BOOLEAN NOT NULL DEFAULT FALSE
);


-- -----------------------------------------------------------
-- contribution: what a dev did, logged as it happens.
-- WorkDate is the real date; periodId is filled by the app at
-- insert time (the date decides the quarter). Keeping periodId saves a date
-- range join on every period report - a little duplication,
-- but the report queries stay fast.
-- -----------------------------------------------------------
CREATE TABLE contribution (
    id           INT AUTO_INCREMENT PRIMARY KEY,
    developerId  INT NOT NULL,
    workType     ENUM ('Development', 'Testing', 'Documentation',
                       'Design', 'Other') NOT NULL,
    effort       DECIMAL (5,2) NOT NULL DEFAULT 0 CHECK (effort >= 0),
    workDate     DATE NOT NULL,
    evidenceLink VARCHAR(255) NULL,
    periodId     INT NOT NULL,
    createdAt    TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (developerId) REFERENCES employee (id),
    FOREIGN KEY (periodId) REFERENCES reviewPeriod (id)
);


-- -----------------------------------------------------------
-- review: feedback between two people in a quarter.
-- Direction is what makes it 360: a jr can review the sr who
-- helped them (upward), and the report weights by direction.
-- rating is tinyint (1-5) not int: was int before, changed it
-- while reviewing optimizations (got the tip from ai). a 1-to-5
-- scale, an int would just hold more than we ever store.
-- -----------------------------------------------------------
CREATE TABLE review (
    id             INT AUTO_INCREMENT PRIMARY KEY,
    fromEmployeeId INT NOT NULL,
    toEmployeeId   INT NOT NULL,
    direction      ENUM ('Upward', 'Downward', 'Peer') NOT NULL,
    comment        TEXT NULL,
    rating         TINYINT NOT NULL CHECK (rating BETWEEN 1 AND 5),
    periodId       INT NOT NULL,
    createdAt      TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (fromEmployeeId) REFERENCES employee (id),
    FOREIGN KEY (toEmployeeId) REFERENCES employee (id),
    FOREIGN KEY (periodId) REFERENCES reviewPeriod (id)
);


-- -----------------------------------------------------------
-- appRole / permission / appRolePermission: which role may do
-- what (reconciler feedback). Granting or revoking is a data
-- change (INSERT/DELETE), not a schema or code change.
-- appRole.name repeats the employee.role ENUM text so existing
-- rows keep working (an ENUM cannot be a foreign key).
-- Full seed + example queries: mysql/scripts/role_permission.sql.
-- -----------------------------------------------------------
CREATE TABLE appRole (
    name        VARCHAR(50) PRIMARY KEY,
    description VARCHAR(255) NULL
);

CREATE TABLE permission (
    id          INT AUTO_INCREMENT PRIMARY KEY,
    code        VARCHAR(50) NOT NULL UNIQUE,
    description VARCHAR(255) NULL
);

CREATE TABLE appRolePermission (
    roleName     VARCHAR(50) NOT NULL,
    permissionId INT NOT NULL,
    PRIMARY KEY (roleName, permissionId),
    FOREIGN KEY (roleName) REFERENCES appRole (name),
    FOREIGN KEY (permissionId) REFERENCES permission (id)
);


-- -----------------------------------------------------------
-- Indexes: added after creation, on columns the report and
-- treeview queries actually filter / join on. Foreign key
-- columns get their own index automatically, so only the
-- extra lookups are added here.
-- -----------------------------------------------------------
ALTER TABLE employee
    ADD INDEX idxEmployeeManager (managerId);

ALTER TABLE reviewPeriod
    ADD INDEX idxReviewPeriodDates (startDate, endDate);

ALTER TABLE contribution
    ADD INDEX idxContributionDate (workDate);
