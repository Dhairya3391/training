-- ===========================================================
-- 07_Data_Aggr : 02_groupby_having.sql
-- HAVING : filter on the aggregated value (WHERE can't see it,
-- since it runs before GROUP BY collapses the rows).
-- ===========================================================

USE appraisal_portal;

-- developers who logged more than 8 hours of effort total
SELECT developerId, SUM(effort) AS totalEffort
FROM contribution
GROUP BY developerId
HAVING SUM(effort) > 8;

-- work types used more than twice
SELECT workType, COUNT(id) AS entryCount
FROM contribution
GROUP BY workType
HAVING COUNT(id) > 2;
