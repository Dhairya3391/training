-- 07_Subqueries / nested_and_correlated.sql
-- Subquery = query inside a query. Nested runs once, correlated runs
-- once per outer row. Real-life use: "above average" filters and
-- "has / has not logged" checks without extra app code.
-- Author: dhairya

USE appraisal_portal;

-- Nested: contributions above the Q1 FY27 average effort (inner query
-- computes one number, outer query filters on it).
SELECT developerId, workType, effort, workDate
FROM contribution
WHERE periodId = 4
  AND effort > (SELECT AVG(effort) FROM contribution WHERE periodId = 4)  -- inner runs once
ORDER BY effort DESC;

-- Nested with IN: developers who received a 5-star review in Q1 FY27.
SELECT id, name, role
FROM employee
WHERE id IN (SELECT toEmployeeId FROM review WHERE periodId = 4 AND rating = 5);

-- Correlated: employees who logged at least one contribution in Q1 FY27
-- (EXISTS checks per outer row, stops at the first match).
SELECT e.id, e.name
FROM employee e
WHERE EXISTS (SELECT 1 FROM contribution c
              WHERE c.developerId = e.id AND c.periodId = 4)
ORDER BY e.name;

-- Correlated: the gap - employees with NO contribution in Q1 FY27.
SELECT e.id, e.name
FROM employee e
WHERE NOT EXISTS (SELECT 1 FROM contribution c
                  WHERE c.developerId = e.id AND c.periodId = 4)
ORDER BY e.name;
