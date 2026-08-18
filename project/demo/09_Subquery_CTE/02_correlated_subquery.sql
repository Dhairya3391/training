-- ===========================================================
-- 09_Subquery_CTE : 02_correlated_subquery.sql
-- two kinds of subquery from the mysql module notes : a normal
-- one that just runs once, and a correlated one that re-runs
-- for every row of the outer query (slower, but sometimes it's
-- the easiest way to write the thing).
-- ===========================================================

USE appraisal_portal;

-- normal subquery : who logged more effort than the average developer
-- (the innermost query runs once, its result gets reused for the compare)
SELECT name
FROM employee
WHERE id IN (
    SELECT developerId
    FROM contribution
    GROUP BY developerId
    HAVING SUM(effort) > (
        SELECT AVG(totalEffort)
        FROM (
            SELECT SUM(effort) AS totalEffort
            FROM contribution
            GROUP BY developerId
        ) AS perDeveloperTotals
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
