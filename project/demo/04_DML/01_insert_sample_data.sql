-- ===========================================================
-- 04_DML : 01_insert_sample_data.sql
-- a year of realistic-looking history rather than one or two
-- toy rows : 4 quarters (3 closed, 1 open), an 8-person org
-- chart, and contributions that vary by developer and quarter
-- (new joiners show up partway through, leads log far less than
-- ICs) - enough shape for later folders (aggregates, joins,
-- group by, stored procedures, the appraisal report) to be
-- worth running.
--
-- no appUser rows : auth is wired up later in the .NET modules,
-- so login rows get created once that lands.
-- ===========================================================

USE appraisal_portal;

-- 1 dhairya, 2 hardd, 3 priya, 4 ajay, 5 mansi, 6 khushi, 7 dhruvil, 8 rohan
INSERT INTO employee (name, email, role, managerId) VALUES
    ('dhairya', 'dhairya@mail.com', 'ProjectLead',           NULL),
    ('hardd',   'hardd@mail.com',   'TeamLead',               1),
    ('priya',   'priya@mail.com',   'AssistantProjectLead',   1),
    ('ajay',    'ajay@mail.com',    'SrDeveloper',            2),
    ('mansi',   'mansi@mail.com',   'SrDeveloper',            2),
    ('khushi',  'khushi@mail.com',  'JrDeveloper',            4),
    ('dhruvil', 'dhruvil@mail.com', 'JrDeveloper',            5),
    ('rohan',   'rohan@mail.com',   'JrDeveloper',            3);

-- 1 Q2 FY26 .. 3 Q4 FY26 are closed history, 4 Q1 FY27 is the open quarter
INSERT INTO reviewPeriod (quarterLabel, startDate, endDate, isLocked) VALUES
    ('Q2 FY26', '2025-07-01', '2025-09-30', TRUE),
    ('Q3 FY26', '2025-10-01', '2025-12-31', TRUE),
    ('Q4 FY26', '2026-01-01', '2026-03-31', TRUE),
    ('Q1 FY27', '2026-04-01', '2026-06-30', FALSE);

INSERT INTO contribution (developerId, workType, effort, workDate, evidenceLink, periodId) VALUES
    -- ajay (id 4) : contributes every quarter
    (4, 'Development',   5.5, '2025-08-10', 'https://picsum.photos/seed/c01/600/300', 1),
    (4, 'Testing',       2.0, '2025-09-05', NULL,                                     1),
    (4, 'Development',   6.0, '2025-11-02', 'https://picsum.photos/seed/c02/600/300', 2),
    (4, 'Documentation', 1.5, '2025-12-10', NULL,                                     2),
    (4, 'Development',   6.0, '2026-02-10', 'https://picsum.photos/seed/c03/600/300', 3),
    (4, 'Testing',       2.5, '2026-02-20', 'https://picsum.photos/seed/c04/600/300', 3),
    (4, 'Development',   4.5, '2026-05-12', 'https://picsum.photos/seed/c05/600/300', 4),
    (4, 'Design',        2.0, '2026-06-02', NULL,                                     4),

    -- mansi (id 5) : contributes every quarter
    (5, 'Design',        4.0, '2025-08-15', 'https://picsum.photos/seed/c06/600/300', 1),
    (5, 'Development',   5.0, '2025-11-20', 'https://picsum.photos/seed/c07/600/300', 2),
    (5, 'Testing',       3.0, '2025-12-05', NULL,                                     2),
    (5, 'Development',   5.0, '2026-02-15', NULL,                                     3),
    (5, 'Design',        3.5, '2026-05-18', 'https://picsum.photos/seed/c08/600/300', 4),
    (5, 'Development',   3.0, '2026-06-20', 'https://picsum.photos/seed/c09/600/300', 4),

    -- khushi (id 6) : joined during Q3 FY26
    (6, 'Documentation', 2.0, '2025-11-25', 'https://picsum.photos/seed/c10/600/300', 2),
    (6, 'Documentation', 3.0, '2026-03-01', 'https://picsum.photos/seed/c11/600/300', 3),
    (6, 'Testing',       3.0, '2026-05-14', 'https://picsum.photos/seed/c12/600/300', 4),
    (6, 'Development',   2.0, '2026-06-01', NULL,                                     4),

    -- dhruvil (id 7) : joined during Q4 FY26
    (7, 'Development',   4.0, '2026-03-05', 'https://picsum.photos/seed/c13/600/300', 3),
    (7, 'Documentation', 1.0, '2026-06-05', 'https://picsum.photos/seed/c14/600/300', 4),
    (7, 'Testing',       2.5, '2026-06-20', NULL,                                     4),

    -- rohan (id 8) : joined during Q3 FY26
    (8, 'Testing',       2.0, '2025-12-01', NULL,                                     2),
    (8, 'Testing',       1.5, '2026-03-10', NULL,                                     3),
    (8, 'Development',   5.5, '2026-06-10', 'https://picsum.photos/seed/c15/600/300', 4),
    (8, 'Other',         0.5, '2026-06-15', NULL,                                     4),

    -- hardd (id 2, TeamLead) and priya (id 3, APL) : occasional, not every quarter
    (2, 'Documentation', 1.0, '2025-11-10', NULL,                                     2),
    (2, 'Design',        1.5, '2026-05-05', 'https://picsum.photos/seed/c16/600/300', 4),
    (3, 'Documentation', 1.5, '2026-02-01', 'https://picsum.photos/seed/c17/600/300', 3);
    -- dhairya (id 1, ProjectLead) : oversees the quarter, logs no contributions of his own

INSERT INTO review (fromEmployeeId, toEmployeeId, direction, comment, rating, periodId) VALUES
    -- Q2 FY26
    (2, 4, 'Downward', 'good start to the year',                       4, 1),
    (2, 5, 'Downward', 'design work is solid',                         4, 1),

    -- Q3 FY26
    (6, 4, 'Upward',   'ajay onboarded me well',                       5, 2),
    (2, 4, 'Downward', 'steady quarter',                               4, 2),
    (4, 5, 'Peer',     'mansi paired well on the design review',       4, 2),
    (3, 8, 'Downward', 'rohan is ramping up nicely',                   3, 2),

    -- Q4 FY26
    (6, 4, 'Upward',   'ajay helped debug the API integration',        5, 3),
    (2, 4, 'Downward', 'solid quarter, keep documenting decisions',    4, 3),
    (4, 5, 'Peer',     'mansi paired well on the design review',       4, 3),
    (7, 5, 'Upward',   'mansi explained the ORM setup clearly',        5, 3),
    (3, 6, 'Downward', NULL,                                           3, 3),

    -- Q1 FY27
    (6, 4, 'Upward',   'ajay helped me a lot with joins',              4, 4),
    (8, 5, 'Upward',   'mansi reviewed my PRs promptly',               4, 4),
    (2, 4, 'Downward', 'good pace, work on test coverage',             3, 4),
    (3, 6, 'Downward', 'khushi is improving fast',                     4, 4),
    (5, 4, 'Peer',     'ajay is reliable on shared modules',           5, 4),
    (2, 8, 'Downward', NULL,                                           3, 4),
    (7, 4, 'Upward',   'ajay is always available to unblock me',       5, 4);
