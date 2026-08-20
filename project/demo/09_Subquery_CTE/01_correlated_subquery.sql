-- ===========================================================
-- 09_Subquery_CTE : 02_correlated_subquery.sql
-- two kinds of subquery from the mysql module notes : a normal
-- one that just runs once, and a correlated one that re-runs
-- for every row of the outer query (slower, but sometimes it's
-- the easiest way to write the thing).
-- ===========================================================

USE appraisal_portal;

-- normal subquery : who logged more total effort than khushi (id 6, a
-- newer joiner) - the innermost SELECT runs once, its result gets reused
-- by HAVING for every group in the outer query
SELECT name
FROM employee
WHERE id IN (
    SELECT developerId
    FROM contribution
    GROUP BY developerId
    HAVING SUM(effort) > (
        SELECT SUM(effort) FROM contribution WHERE developerId = 6
    )
);

-- correlated subquery : the inner select references r1 from the outer
-- query (r2.toEmployeeId = r1.toEmployeeId), so it has to re-run once
-- per row instead of just once
SELECT toEmployeeId,
       (SELECT ROUND(AVG(r2.rating), 2)
        FROM review r2
        WHERE r2.toEmployeeId = r1.toEmployeeId) AS averageRatingReceived
FROM review r1
GROUP BY toEmployeeId;
