-- 08_Unions / union_vs_union_all.sql
-- UNION stacks two result sets. UNION dedupes (slower), UNION ALL
-- keeps duplicates (faster). Same columns, same order, both sides.
-- Real-life use: one combined people list for a dropdown, one activity feed.
-- Author: dhairya

USE appraisal_portal;

-- UNION: Sr + Jr developers in one list, duplicates removed.
SELECT name FROM employee WHERE role = 'SrDeveloper'
UNION  -- dedupes
SELECT name FROM employee WHERE role = 'JrDeveloper'
ORDER BY name;

-- UNION ALL: same list, duplicates kept (faster when you know there are none).
SELECT name FROM employee WHERE role = 'SrDeveloper'
UNION ALL  -- keeps duplicates
SELECT name FROM employee WHERE role = 'JrDeveloper'
ORDER BY name;

-- Row-count proof on workType: UNION collapses, UNION ALL doubles.
SELECT COUNT(workType) AS unionCount FROM (
    SELECT workType FROM contribution WHERE periodId = 4
    UNION
    SELECT workType FROM contribution WHERE periodId = 4
) AS merged;

SELECT COUNT(workType) AS unionAllCount FROM (
    SELECT workType FROM contribution WHERE periodId = 4
    UNION ALL
    SELECT workType FROM contribution WHERE periodId = 4
) AS stacked;
