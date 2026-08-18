-- ===========================================================
-- 09_Subquery_CTE : 01_org_chain_recursive_cte.sql
-- recursive CTE, first time writing one of these. point is to
-- walk the managerId chain in employee (it points at itself)
-- without knowing ahead of time how many levels deep the org
-- goes. this is basically what feeds the treeview later.
--
-- how it works as I understand it : the top part picks the
-- people with no manager (managerId is null - just dhairya),
-- then the "union all" part keeps re-running against its own
-- output, joining on managerId = the id it already found, until
-- there's nobody left to add. depth just counts how many times
-- it looped for that row.
-- ===========================================================

USE appraisal_portal;

WITH RECURSIVE orgChain AS (
    -- starting point : whoever has no manager
    SELECT id, name, role, managerId, 0 AS depth,
           CAST(name AS CHAR(500)) AS pathFromTop
    FROM employee
    WHERE managerId IS NULL

    UNION ALL

    -- keeps adding whoever's manager we already found in a previous pass
    SELECT e.id, e.name, e.role, e.managerId, oc.depth + 1,
           CONCAT(oc.pathFromTop, ' -> ', e.name)
    FROM employee e
    INNER JOIN orgChain oc ON e.managerId = oc.id
)
SELECT id, name, role, depth, pathFromTop
FROM orgChain
ORDER BY depth, name;
