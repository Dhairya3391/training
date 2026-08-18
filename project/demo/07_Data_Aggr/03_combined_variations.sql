-- ===========================================================
-- 07_Data_Aggr : 03_combined_variations.sql
-- GROUP BY + HAVING + ORDER BY + LIMIT together, and a group
-- by two columns at once.
-- ===========================================================

USE appraisal_portal;

-- top 3 developers by total effort logged
SELECT developerId, SUM(effort) AS totalEffort
FROM contribution
GROUP BY developerId
ORDER BY totalEffort DESC
LIMIT 3;

-- effort per developer per period (group by two columns)
SELECT developerId, periodId, SUM(effort) AS totalEffort
FROM contribution
GROUP BY developerId, periodId
ORDER BY periodId, totalEffort DESC;

-- periods where more than 10 hours were logged in total
SELECT periodId, SUM(effort) AS totalEffort
FROM contribution
GROUP BY periodId
HAVING SUM(effort) > 10
ORDER BY totalEffort DESC;
