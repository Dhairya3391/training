-- ===========================================================
-- 05_DQL : 03_orderby.sql
-- ORDER BY : single column asc/desc, multiple columns. only
-- the columns actually needed for the sort/display are listed.
-- ===========================================================

USE appraisal_portal;

SELECT name, role
FROM employee
ORDER BY name ASC;

SELECT developerId, workType, effort
FROM contribution
ORDER BY effort DESC;

-- multi-column : group visually by period, highest effort first
SELECT periodId, developerId, effort
FROM contribution
ORDER BY periodId ASC, effort DESC;
