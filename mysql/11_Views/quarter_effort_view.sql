-- 11_Views / quarter_effort_view.sql
-- View = saved query that behaves like a table.
-- Real-life use: appraisal page runs one simple SELECT instead of the
-- GROUP BY; grants can also expose the view without the base table.
-- Author: dhairya

USE appraisal_portal;

-- Per-developer quarterly totals (the report's building block).
CREATE OR REPLACE VIEW vQuarterEffort AS
SELECT developerId, periodId, SUM(effort) AS totalEffort
FROM contribution
GROUP BY developerId, periodId;

-- use: SELECT developerId, periodId, totalEffort FROM vQuarterEffort WHERE periodId = 4;
-- App code then just does this (no GROUP BY in the app).
SELECT developerId, periodId, totalEffort
FROM vQuarterEffort  -- read like a table (GROUP BY is inside)
WHERE periodId = 4
ORDER BY totalEffort DESC;

-- Joined view with names, ready for the grid.
CREATE OR REPLACE VIEW vAppraisalSummary AS
SELECT e.id AS employeeId, e.name AS developerName,
       v.periodId, v.totalEffort
FROM vQuarterEffort v
INNER JOIN employee e ON e.id = v.developerId;

SELECT employeeId, developerName, totalEffort
FROM vAppraisalSummary
WHERE periodId = 4
ORDER BY totalEffort DESC;

-- Cleanup note: DROP VIEW vAppraisalSummary; DROP VIEW vQuarterEffort;
