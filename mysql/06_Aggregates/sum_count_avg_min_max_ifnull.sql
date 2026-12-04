-- 06_Aggregates / sum_count_avg_min_max_ifnull.sql
-- All six aggregates on real portal data.
-- Real-life use: appraisal report totals + grid fallbacks for NULLs.
-- Author: dhairya

USE appraisal_portal;

-- SUM: total effort in the open quarter (Q1 FY27 = periodId 4).
SELECT SUM(effort) AS q1fy27TotalEffort  -- total for periodId 4
FROM contribution
WHERE periodId = 4;

-- COUNT(id): how many contribution rows in Q1 FY27 (COUNT(id), not COUNT(*)).
SELECT COUNT(id) AS q1fy27EntryCount
FROM contribution
WHERE periodId = 4;

-- AVG: average rating given in Q1 FY27.
SELECT ROUND(AVG(rating), 2) AS q1fy27AvgRating
FROM review
WHERE periodId = 4;

-- MIN / MAX: smallest + largest single effort entries.
SELECT MIN(effort) AS smallestEffort, MAX(effort) AS biggestEffort
FROM contribution
WHERE periodId = 4;

-- Per-developer rollup: all four in one query (the report's building block).
SELECT developerId,
       SUM(effort) AS totalEffort,
       COUNT(id)   AS entryCount,
       AVG(effort) AS avgEffort,
       MIN(effort) AS minEffort,
       MAX(effort) AS maxEffort
FROM contribution
WHERE periodId = 4
GROUP BY developerId
ORDER BY totalEffort DESC;

-- IFNULL: nullable columns render fallback text so grids never show "null".
SELECT id, developerId, workType,
       IFNULL(evidenceLink, 'no evidence attached') AS evidenceLink
FROM contribution
WHERE periodId = 4
LIMIT 5;

SELECT id, fromEmployeeId, toEmployeeId,
       IFNULL(comment, '(no comment left)') AS comment, rating
FROM review
WHERE periodId = 4
LIMIT 5;
