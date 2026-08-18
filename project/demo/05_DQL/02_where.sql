-- ===========================================================
-- 05_DQL : 02_where.sql
-- WHERE : comparison, logical (AND/OR), BETWEEN, IN, LIKE,
-- and IS NULL. no SELECT * - explicit columns instead.
-- ===========================================================

USE appraisal_portal;

-- comparison
SELECT name, role
FROM employee
WHERE role = 'SrDeveloper';

-- logical AND / OR - periodId (indexed, FK) checked before effort
SELECT id, developerId, workType, effort, workDate
FROM contribution
WHERE periodId = (SELECT id FROM reviewPeriod WHERE quarterLabel = 'Q1 FY27' LIMIT 1)
  AND effort >= 3.0;

SELECT id, developerId, workType, effort
FROM contribution
WHERE workType = 'Testing' OR workType = 'Documentation';

-- BETWEEN - date range wrapped in brackets per query rules
SELECT developerId, workDate, effort
FROM contribution
WHERE (workDate BETWEEN '2026-05-01' AND '2026-06-30');

-- IN
SELECT name, role
FROM employee
WHERE role IN ('JrDeveloper', 'SrDeveloper');

-- LIKE
SELECT name, email
FROM employee
WHERE name LIKE 'dh%';

-- IS NULL / IS NOT NULL
SELECT id, developerId, workType, evidenceLink
FROM contribution
WHERE evidenceLink IS NULL;
