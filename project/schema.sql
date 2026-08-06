-- ===========================================================
-- Project 6 : Developer Contribution & 360° Appraisal Portal
-- Base schema draft : 31/07
--
-- How it maps to the portal:
--   employee      -> org chart (devextreme treeview), hierarchy roles
--   reviewPeriod  -> quarter filter for every grid
--   contribution  -> contributions grid, appraisal report
--   review        -> review entry form, appraisal report
--   appUser       -> login on top of the hierarchy (jwt auth)
--
-- Notes:
--   camelCase names everywhere (company rule, no underscores).
--   Fixed lists are enums, not lookup tables - six roles will
--   not change, a table would just add joins for nothing.
--   Indexes added at the end, after the tables are ready.
-- ===========================================================

use appraisal_portal;


-- -----------------------------------------------------------
-- employee : one row per person.
-- ManagerId points at the manager's row in this same table,
-- so the whole reporting chain is just self joins.
-- -----------------------------------------------------------
create table employee (
    id        int auto_increment primary key,
    name      varchar(100) not null,
    email     varchar(100) not null unique,
    role      enum ('JrDeveloper', 'SrDeveloper', 'TeamLead',
                    'AssistantProjectLead', 'ProjectLead',
                    'ProjectArchitect') not null,
    managerId int null,
    foreign key (managerId) references employee (id)
);


-- -----------------------------------------------------------
-- appUser : login separate from the org chart, because auth
-- concerns (username, password) are not the same as a person.
-- A row exists here only if the employee can log in.
-- -----------------------------------------------------------
create table appUser (
    id           int auto_increment primary key,
    employeeId   int not null,
    username     varchar(50) not null unique,
    passwordHash varchar(255) not null,
    foreign key (employeeId) references employee (id)
);


-- -----------------------------------------------------------
-- reviewPeriod : one quarter, the filter for all the grids.
-- IsLocked stops edits once the appraisal is finalised.
-- isLocked is boolean (maps to tinyint(1) in mysql) not int :
-- it only ever holds a true/false flag, an int would just be
-- wasted space.
-- -----------------------------------------------------------
create table reviewPeriod (
    id           int auto_increment primary key,
    quarterLabel varchar(20) not null,
    startDate    date not null,
    endDate      date not null,
    isLocked     boolean not null default false
);


-- -----------------------------------------------------------
-- contribution : what a dev did, logged as it happens.
-- WorkDate is the real date; periodId is filled by the app at
-- insert time (date -> quarter). Keeping periodId saves a date
-- range join on every period report - a little duplication,
-- but the report queries stay fast.
-- -----------------------------------------------------------
create table contribution (
    id           int auto_increment primary key,
    developerId  int not null,
    workType     enum ('Development', 'Testing', 'Documentation',
                       'Design', 'Other') not null,
    effort       decimal (5,2) not null default 0 check (effort >= 0),
    workDate     date not null,
    evidenceLink varchar(255) null,
    periodId     int not null,
    createdAt    timestamp not null default current_timestamp,
    foreign key (developerId) references employee (id),
    foreign key (periodId) references reviewPeriod (id)
);


-- -----------------------------------------------------------
-- review : feedback between two people in a quarter.
-- Direction is what makes it 360 : a jr can review the sr who
-- helped them (upward), and the report weights by direction.
-- rating is tinyint (1-5) not int : was int before, changed it
-- while reviewing optimizations (got the tip from ai). a 1-to-5
-- scale, an int would just hold more than we ever store.
-- -----------------------------------------------------------
create table review (
    id             int auto_increment primary key,
    fromEmployeeId int not null,
    toEmployeeId   int not null,
    direction      enum ('Upward', 'Downward', 'Peer') not null,
    comment        text null,
    rating         tinyint not null check (rating between 1 and 5),
    periodId       int not null,
    createdAt      timestamp not null default current_timestamp,
    foreign key (fromEmployeeId) references employee (id),
    foreign key (toEmployeeId) references employee (id),
    foreign key (periodId) references reviewPeriod (id)
);


-- -----------------------------------------------------------
-- Indexes : added after creation, on columns the report and
-- treeview queries actually filter / join on. Foreign key
-- columns get their own index automatically, so only the
-- extra lookups are added here.
-- -----------------------------------------------------------
alter table employee
    add index idxEmployeeManager (managerId);

alter table reviewPeriod
    add index idxReviewPeriodDates (startDate, endDate);

alter table contribution
    add index idxContributionDate (workDate);