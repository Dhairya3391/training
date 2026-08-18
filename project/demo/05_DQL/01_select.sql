-- ===========================================================
-- 05_DQL : 01_select.sql
-- SELECT basics : specific columns, DISTINCT. no SELECT * here
-- on purpose - the query rules doc says avoid it (if a column
-- gets added to the table later, every SELECT * caller quietly
-- gets it too, which isn't always what you want), so every
-- column actually used gets listed out instead.
-- ===========================================================

USE appraisal_portal;

SELECT id, name, email, role, managerId
FROM employee;

SELECT name, email, role
FROM employee;

-- no alias here - managerId already says what it is, an alias would just
-- be extra without adding anything (query rules : alias only when necessary)
SELECT name, role, managerId
FROM employee;

SELECT DISTINCT role
FROM employee;

SELECT DISTINCT workType
FROM contribution;
