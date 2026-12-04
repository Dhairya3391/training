-- 04_DQL / select_where_orderby_groupby_having.sql
-- DQL = reading. One file, five clauses in the order you learn them.
-- Real-life use: contributions grid (filter + sort) and the per-developer
-- totals behind the appraisal report.
-- Author: dhairya

USE appraisal_portal;

-- SELECT: always list columns, never SELECT *.
SELECT id, name, role
FROM employee
ORDER BY id
LIMIT 5;

-- WHERE: server-side filter the grid (one developer, one quarter).
SELECT workType, effort, workDate
FROM contribution
WHERE developerId = 4 AND periodId = 4  -- one dev, one quarter
ORDER BY workDate;

-- ORDER BY: newest work last (grid default sort).
SELECT developerId, workType, effort, workDate
FROM contribution
WHERE periodId = 4
ORDER BY workDate DESC
LIMIT 5;

-- GROUP BY: collapse rows per developer (total effort each).
SELECT developerId, SUM(effort) AS totalEffort
FROM contribution
WHERE periodId = 4
GROUP BY developerId
ORDER BY totalEffort DESC;

-- HAVING: filter AFTER aggregating (WHERE cannot see SUM, it runs before GROUP BY).
SELECT developerId, SUM(effort) AS totalEffort
FROM contribution
WHERE periodId = 4
GROUP BY developerId
HAVING SUM(effort) > 5
ORDER BY totalEffort DESC;
