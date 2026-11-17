-- 03_right.sql (08_JOINS)
-- RIGHT JOIN: mirror of LEFT JOIN, every row on the right,
-- matched row on the left if one exists. same result as
-- 02_left.sql's first query, table order flipped, to show the
-- syntax difference.
-- Author: dhairya

USE appraisal_portal;

SELECT e.name AS developerName, c.workType, c.effort
FROM contribution c
RIGHT JOIN employee e ON c.developerId = e.id
ORDER BY e.name;
