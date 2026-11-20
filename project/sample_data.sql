-- sample data 03/08
-- (13/08 - reformatted keywords to uppercase, matches the query
-- rules doc from the guidelines pack. no logic changed.)
-- Author: dhairya

USE appraisal_portal;

-- No appUser rows here yet: auth is built later in training (JWT module),
-- so users get created when login is wired up. Only the org chart and its
-- data are seeded for now.

INSERT INTO employee (name, email, role, managerId) VALUES
    ('dhairya', 'dhairya@mail.com', 'ProjectLead', NULL),
    ('hardd',   'hardd@mail.com',   'TeamLead',      1),
    ('ajay',    'ajay@mail.com',    'SrDeveloper',   2),
    ('mansi',   'mansi@mail.com',   'SrDeveloper',   2),
    ('khushi',  'khushi@mail.com',  'JrDeveloper',   3),
    ('dhruvil', 'dhruvil@mail.com', 'JrDeveloper',   4);

INSERT INTO reviewPeriod (quarterLabel, startDate, endDate, isLocked) VALUES
    ('Q1 FY27', '2026-04-01', '2026-06-30', FALSE);

INSERT INTO contribution (developerId, workType, effort, workDate, evidenceLink, periodId) VALUES
    (3, 'Development', 4.5, '2026-05-12', 'https://picsum.photos/seed/contrib42/600/300', 1),
    (5, 'Testing',     3.0, '2026-05-14', 'https://picsum.photos/seed/contrib43/600/300', 1);

INSERT INTO review (fromEmployeeId, toEmployeeId, direction, comment, rating, periodId) VALUES
    (5, 3, 'Upward', 'ajay helped me a lot with joins', 4, 1);
