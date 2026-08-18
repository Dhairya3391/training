-- ===========================================================
-- 08_JOINS : 02_left.sql
-- LEFT JOIN : every row on the left, matched row on the right
-- if one exists, NULLs otherwise. used to spot employees who
-- have not logged anything yet.
-- ===========================================================

USE appraisal_portal;

-- every employee, with contributions if any exist
SELECT e.name AS developerName, c.workType, c.effort
FROM employee e
LEFT JOIN contribution c ON c.developerId = e.id
ORDER BY e.name;

-- employees with zero contributions logged (the gap the LEFT JOIN reveals)
SELECT e.name AS developerName
FROM employee e
LEFT JOIN contribution c ON c.developerId = e.id
WHERE c.id IS NULL;
