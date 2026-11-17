-- 01_min.sql (06_Aggr_Function)
-- MIN(): smallest value in a column.
-- Author: dhairya

USE appraisal_portal;

SELECT MIN(effort) AS smallestEffortLogged
FROM contribution;

SELECT MIN(workDate) AS earliestContribution
FROM contribution;

SELECT MIN(rating) AS lowestRatingGiven
FROM review;
