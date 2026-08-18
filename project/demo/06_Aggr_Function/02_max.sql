-- ===========================================================
-- 06_Aggr_Function : 02_max.sql
-- MAX() : largest value in a column.
-- ===========================================================

USE appraisal_portal;

SELECT MAX(effort) AS biggestEffortLogged
FROM contribution;

SELECT MAX(workDate) AS mostRecentContribution
FROM contribution;

SELECT MAX(rating) AS highestRatingGiven
FROM review;
