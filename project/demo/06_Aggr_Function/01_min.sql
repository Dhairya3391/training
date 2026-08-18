-- ===========================================================
-- 06_Aggr_Function : 01_min.sql
-- MIN() : smallest value in a column.
-- ===========================================================

USE appraisal_portal;

SELECT MIN(effort) AS smallestEffortLogged
FROM contribution;

SELECT MIN(workDate) AS earliestContribution
FROM contribution;

SELECT MIN(rating) AS lowestRatingGiven
FROM review;
