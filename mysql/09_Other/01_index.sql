-- 09_Other / 01_index.sql
-- Index = fast lookup path. FK columns are indexed automatically;
-- these three extra ones cover what the report + treeview filter on.
-- Real-life use: quarterly report filters workDate, treeview joins managerId.
-- Author: dhairya

USE appraisal_portal;

-- use: SHOW INDEX FROM contribution;   -- list the indexes
-- What exists (from project/schema.sql, also project/demo/02_Tables/06_indexes.sql).
SHOW INDEX FROM contribution;
SHOW INDEX FROM employee;

-- The query this index serves: date-range filter on workDate.
-- Check with EXPLAIN in 13_Explain - expect key: idxContributionDate.
SELECT developerId, SUM(effort) AS totalEffort
FROM contribution
WHERE (workDate BETWEEN '2026-04-01' AND '2026-06-30')  -- uses idxContributionDate
GROUP BY developerId;

-- Re-apply safely if a fresh database missed them (fails only if
-- the index already exists - drop + re-add keeps the demo rerunnable).
-- ALTER TABLE contribution DROP INDEX idxContributionDate;
-- ALTER TABLE contribution ADD INDEX idxContributionDate (workDate);
