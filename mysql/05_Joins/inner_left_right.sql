-- 05_Joins / inner_left_right.sql
-- JOINs on the portal tables. Every join is on PK/FK columns.
-- Real-life use: grids show names not ids (join), managers scope the
-- team grid (self-join), the report finds people with no work (LEFT JOIN).
-- Author: dhairya

USE appraisal_portal;

-- INNER JOIN: only rows that match both sides.
-- Every contribution with the developer's name.
SELECT e.name AS developerName, c.workType, c.effort, c.workDate
FROM contribution c
INNER JOIN employee e ON e.id = c.developerId  -- names, not ids
ORDER BY c.workDate
LIMIT 5;

-- Self-join: every employee with their manager's name
-- (this is how the DevExtreme treeview gets parent rows).
SELECT emp.name AS employeeName, mgr.name AS managerName
FROM employee emp
INNER JOIN employee mgr ON mgr.id = emp.managerId
ORDER BY emp.name;

-- LEFT JOIN: every employee, contributions if any (NULL = logged nothing).
SELECT e.name AS developerName, c.workType, c.effort
FROM employee e
LEFT JOIN contribution c ON c.developerId = e.id AND c.periodId = 4
ORDER BY e.name;

-- Same LEFT JOIN to find the gap: who logged nothing in Q1 FY27.
SELECT e.name AS developerName
FROM employee e
LEFT JOIN contribution c ON c.developerId = e.id AND c.periodId = 4
WHERE c.id IS NULL;

-- RIGHT JOIN: mirror of LEFT JOIN (same result, tables flipped).
SELECT e.name AS developerName, c.workType, c.effort
FROM contribution c
RIGHT JOIN employee e ON e.id = c.developerId
ORDER BY e.name
LIMIT 8;
