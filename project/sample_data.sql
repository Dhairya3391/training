-- sample data 03/08

use appraisal_portal;

-- No appUser rows here yet : auth is built later in training (JWT module),
-- so users get created when login is wired up. Only the org chart and its
-- data are seeded for now.

insert into employee (name, email, role, managerId) values
    ('dhairya', 'dhairya@mail.com', 'ProjectLead', null),
    ('hardd',   'hardd@mail.com',   'TeamLead',      1),
    ('ajay',    'ajay@mail.com',    'SrDeveloper',   2),
    ('mansi',   'mansi@mail.com',   'SrDeveloper',   2),
    ('khushi',  'khushi@mail.com',  'JrDeveloper',   3),
    ('dhruvil', 'dhruvil@mail.com', 'JrDeveloper',   4);

insert into reviewPeriod (quarterLabel, startDate, endDate, isLocked) values
    ('Q1 FY27', '2026-04-01', '2026-06-30', 0);

insert into contribution (developerId, workType, effort, workDate, evidenceLink, periodId) values
    (3, 'Development', 4.5, '2026-05-12', 'https://picsum.photos/seed/contrib42/600/300', 1),
    (5, 'Testing',     3.0, '2026-05-14', 'https://picsum.photos/seed/contrib43/600/300', 1);

insert into review (fromEmployeeId, toEmployeeId, direction, comment, rating, periodId) values
    (5, 3, 'Upward', 'ajay helped me a lot with joins', 4, 1);