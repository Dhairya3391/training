-- Views demo — appraisal_portal
-- Real-life use: the per-developer quarterly summary the appraisal
-- page shows. A view hides the GROUP BY so the app runs one
-- simple SELECT instead of the full aggregation.
-- Author: dhairya

USE appraisal_portal;

CREATE OR REPLACE VIEW vQuarterEffort AS
SELECT developerId, periodId, SUM(effort) AS totalEffort
FROM contribution
GROUP BY developerId, periodId;

-- use: SELECT developerId, periodId, totalEffort FROM vQuarterEffort;
-- App code then just does:
SELECT developerId, periodId, totalEffort
FROM vQuarterEffort  -- behaves like a table
ORDER BY periodId, developerId;
