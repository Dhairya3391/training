-- 13_Explain / explain_plan.sql
-- EXPLAIN = query plan. type: ALL = full scan (bad), range/ref = index
-- used (good); key shows which index, rows is the estimate.
-- Real-life use: prove the quarterly report hits idxContributionDate.
-- Author: dhairya

USE appraisal_portal;

-- use: EXPLAIN SELECT ...;   -- read type / key / rows in the grid
-- Good plan: date-range filter uses idxContributionDate (type: range).

-- added format attribute to get traditional table format
EXPLAIN FORMAT=TRADITIONAL  -- want range + key, not ALL + NULL
SELECT developerId, SUM(effort)
FROM contribution
WHERE workDate BETWEEN '2026-04-01' AND '2026-06-30'
GROUP BY developerId;

-- Self-join plan: employee -> manager via idxEmployeeManager.
EXPLAIN format=traditional
SELECT e.name, m.name AS manager
FROM employee e
LEFT JOIN employee m ON m.id = e.managerId;

-- What to say: "type ALL with key NULL on a big table means add an
-- index on the filtered/joined column, then re-run EXPLAIN to confirm
-- the key appears and rows drops."
