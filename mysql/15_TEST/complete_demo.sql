-- 15_TEST / complete_demo.sql
-- TEST: one end-to-end pass over the whole module on Q1 FY27 (periodId 4).
-- Setup: run project/schema.sql, then project/demo/04_DML/01_insert_sample_data.sql,
-- then 09_Other/02_function.sql + 09_Other/03_trigger.sql once each.
-- Each block prints its own proof row - all five must look right.
-- Author: dhairya

USE appraisal_portal;

-- 1. Appraisal report: effort + ratings summed separately, then joined
-- (joining both raw tables at once would multiply rows and double SUM).
SELECT e.name AS developerName,
       IFNULL(t.totalEffort, 0) AS totalEffort,
       IFNULL(r.avgRating, 0)   AS avgRating
FROM employee e
LEFT JOIN (SELECT developerId, SUM(effort) AS totalEffort
           FROM contribution WHERE periodId = 4 GROUP BY developerId) t
       ON t.developerId = e.id
LEFT JOIN (SELECT toEmployeeId, ROUND(AVG(rating), 2) AS avgRating
           FROM review WHERE periodId = 4 GROUP BY toEmployeeId) r
       ON r.toEmployeeId = e.id
ORDER BY e.name;

-- 2. View matches the report (needs 11_Views run once): same totals, simpler query.
SELECT developerName, totalEffort
FROM vAppraisalSummary  -- view from 11_Views
WHERE periodId = 4
ORDER BY developerName;

-- 3. Org chain (recursive CTE from 09_Other): team under hardd (id 2).
WITH RECURSIVE OrgChain(id, name, role, managerId, orgLevel) AS (
    SELECT id, name, role, managerId, 0 FROM employee WHERE id = 2
    UNION ALL
    SELECT e.id, e.name, e.role, e.managerId, o.orgLevel + 1
    FROM employee e INNER JOIN OrgChain o ON e.managerId = o.id
)
SELECT id, name, role, orgLevel FROM OrgChain ORDER BY orgLevel, name;

-- 4. Locked-quarter guard (trigger from 09_Other): this MUST raise
-- 'Period is locked, insert blocked.' and insert nothing (periodId 1 is locked).
-- INSERT INTO contribution (developerId, workType, effort, workDate, periodId)
-- VALUES (4, 'Testing', 1.0, '2025-08-20', 1);

-- 5. Index proof: expect type range + key idxContributionDate (not ALL).
EXPLAIN
SELECT developerId, SUM(effort)
FROM contribution
WHERE (workDate BETWEEN '2026-04-01' AND '2026-06-30')
GROUP BY developerId;

-- 6. Auth check (role tables from mysql/scripts/role_permission.sql):
-- 1 row = may lock, 0 rows = denied.
SELECT e.name, p.code
FROM employee e
JOIN appRolePermission arp ON arp.roleName = e.role
JOIN permission p ON p.id = arp.permissionId
WHERE e.email = 'ajay@mail.com' AND p.code = 'period.lock'
LIMIT 1;
