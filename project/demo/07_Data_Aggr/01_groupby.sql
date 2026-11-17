-- 01_groupby.sql (07_Data_Aggr)
-- GROUP BY: collapse rows per developer / per work type.
-- Author: dhairya

USE appraisal_portal;

SELECT developerId, SUM(effort) AS totalEffort
FROM contribution
GROUP BY developerId;

-- COUNT(id) not COUNT(*) - counting the key column, per query rules
SELECT workType, COUNT(id) AS entryCount, SUM(effort) AS totalEffort
FROM contribution
GROUP BY workType;

SELECT role, COUNT(id) AS headcount
FROM employee
GROUP BY role;
