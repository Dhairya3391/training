-- 09_Other / 04_cte.sql
-- CTE = named temp result with WITH. Non-recursive simplifies a query;
-- recursive (WITH RECURSIVE) walks the org chart.
-- Real-life use: quarterly totals without a view, manager chain for
-- "my whole team" scoping.
-- Author: dhairya

USE appraisal_portal;

-- use: WITH QuarterEffort AS (...) SELECT ... FROM QuarterEffort;
-- Non-recursive CTE: Q1 FY27 effort per developer, then filter it.
WITH QuarterEffort AS (  -- named temp result
    SELECT developerId, SUM(effort) AS totalEffort
    FROM contribution
    WHERE periodId = 4
    GROUP BY developerId
)
SELECT e.name AS developerName, q.totalEffort
FROM QuarterEffort q
INNER JOIN employee e ON e.id = q.developerId
ORDER BY q.totalEffort DESC;

-- use: WITH RECURSIVE OrgChain AS (anchor UNION ALL step) SELECT ... FROM OrgChain;
-- Recursive CTE: full reporting chain under hardd (id 2).
-- Anchor = hardd herself, recursive step = direct reports, UNION ALL grows it.
WITH RECURSIVE OrgChain(id, name, role, managerId, orgLevel) AS (  -- walks managerId
    SELECT id, name, role, managerId, 0
    FROM employee
    WHERE id = 2
    UNION ALL
    SELECT e.id, e.name, e.role, e.managerId, o.orgLevel + 1
    FROM employee e
    INNER JOIN OrgChain o ON e.managerId = o.id
)
SELECT id, name, role, orgLevel
FROM OrgChain
ORDER BY orgLevel, name;

-- Same pattern for one chain upward: who does khushi (id 6) report through?
WITH RECURSIVE ManagerChain(id, name, managerId, orgLevel) AS (
    SELECT id, name, managerId, 0
    FROM employee
    WHERE id = 6
    UNION ALL
    SELECT m.id, m.name, m.managerId, c.orgLevel + 1
    FROM employee m
    INNER JOIN ManagerChain c ON m.id = c.managerId
)
SELECT id, name, orgLevel
FROM ManagerChain
ORDER BY orgLevel;
