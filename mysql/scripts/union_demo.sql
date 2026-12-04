-- UNION demo — appraisal_portal
-- Run after project/demo/04_DML (needs employee + contribution rows).
-- Real-life use: one combined "people" list for a dropdown
-- (developers + reviewers), or one activity feed.
-- Author: dhairya

USE appraisal_portal;

-- UNION: merges two lists, removes duplicates.
SELECT name FROM employee WHERE role = 'SrDeveloper'
UNION  -- dedupes
SELECT name FROM employee WHERE role = 'JrDeveloper';

-- UNION ALL: keeps duplicates, so it is faster when you know
-- there are none (or want them). Compare row counts:
SELECT workType FROM contribution
UNION
SELECT workType FROM contribution;

SELECT workType FROM contribution
UNION ALL
SELECT workType FROM contribution;
