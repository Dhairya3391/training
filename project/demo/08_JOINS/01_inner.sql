-- ===========================================================
-- 08_JOINS : 01_inner.sql
-- INNER JOIN : only rows that match on both sides. every join
-- below is on a primary/foreign key column, per query rules.
-- ===========================================================

USE appraisal_portal;

-- every contribution with the developer's name
SELECT e.name AS developerName, c.workType, c.effort, c.workDate
FROM contribution c
INNER JOIN employee e ON e.id = c.developerId;

-- self join : every employee with their manager's name
SELECT emp.name AS employeeName, mgr.name AS managerName
FROM employee emp
INNER JOIN employee mgr ON mgr.id = emp.managerId;

-- three-way join : reviews with both employees' names
SELECT fromEmp.name AS reviewer, toEmp.name AS reviewee,
       r.direction, r.rating
FROM review r
INNER JOIN employee fromEmp ON fromEmp.id = r.fromEmployeeId
INNER JOIN employee toEmp   ON toEmp.id   = r.toEmployeeId;
