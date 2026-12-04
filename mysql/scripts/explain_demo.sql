-- EXPLAIN demo — appraisal_portal
-- Real-life use: check the quarterly report actually uses the
-- date index instead of scanning the whole contribution table.
-- Author: dhairya

USE appraisal_portal;

-- use: EXPLAIN SELECT ...;   -- read type / key / rows in the grid
-- Look for type: range/ref (good) vs ALL (full scan, bad),
-- and key: idxContributionDate when filtering by workDate.
EXPLAIN  -- expect range + idxContributionDate
SELECT developerId, SUM(effort)
FROM contribution
WHERE workDate BETWEEN '2026-04-01' AND '2026-06-30'
GROUP BY developerId;

-- Same check for the employee → manager self-join.
EXPLAIN
SELECT e.name, m.name AS manager
FROM employee e
LEFT JOIN employee m ON e.managerId = m.id;
