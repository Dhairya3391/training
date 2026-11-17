-- 02_max.sql (06_Aggr_Function)
-- MAX(): largest value in a column.
-- Author: dhairya

USE appraisal_portal;

SELECT MAX(effort) AS biggestEffortLogged
FROM contribution;

SELECT MAX(workDate) AS mostRecentContribution
FROM contribution;

SELECT MAX(rating) AS highestRatingGiven
FROM review;
