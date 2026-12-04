-- 01_Introduction / overview.sql
-- What to open in Workbench and what the programming rules look like
-- in a real query. Run this AFTER project/demo/04_DML (needs its rows).
-- Author: dhairya

-- Workbench overview (no query to run, just where to click):
--   Navigator (left)  = schemas + tables under appraisal_portal.
--   Query tab (center) = write one query from this file, press the
--     lightning bolt, read the result grid below it.
--   Server Status / Data Export = health check + backup buttons
--     (used again in 12_Backup_Restore).
-- Real-life use: every later folder is used the same way - open the
-- .sql, run ONE query, check the grid matches the comment above it.

USE appraisal_portal;

-- Programming guideline, shown on a real table:
--   keywords UPPERCASE, identifiers camelCase (developerId, workDate),
--   no SELECT *, COUNT(id) not COUNT(*), BETWEEN dates in brackets,
--   one-row lookups get LIMIT 1, procedure params p_ / locals v_.
-- use: SELECT id, name, role FROM employee WHERE id = 4 LIMIT 1;
SELECT id, name, role
FROM employee
WHERE id = 4
LIMIT 1;

-- Date range rule: BETWEEN brackets, indexed column workDate.
SELECT developerId, workType, effort, workDate
FROM contribution
WHERE (workDate BETWEEN '2026-04-01' AND '2026-06-30')
ORDER BY workDate
LIMIT 5;
