-- ===========================================================
-- 06_Aggr_Function : 03_sum.sql
-- SUM() : total effort logged, overall and for one developer.
-- ===========================================================

USE appraisal_portal;

SELECT SUM(effort) AS totalEffortAllTime
FROM contribution;

SELECT SUM(effort) AS ajayTotalEffort
FROM contribution
WHERE developerId = 4;

SELECT SUM(effort) AS q1fy27TotalEffort
FROM contribution
WHERE periodId = (SELECT id FROM reviewPeriod WHERE quarterLabel = 'Q1 FY27' LIMIT 1);
