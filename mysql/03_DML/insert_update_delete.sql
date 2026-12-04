-- 03_DML / insert_update_delete.sql
-- DML = rows. This is the contribution form: log work, fix it,
-- remove a wrong entry. Rerunnable: cleans its own demo row first.
-- Author: dhairya

USE appraisal_portal;

-- Clean any previous run of this demo (same workDate = same demo row).
DELETE FROM contribution
WHERE developerId = 4 AND workDate = '2026-06-29';

-- INSERT: ajay logs one testing entry in the open quarter (periodId 4 = Q1 FY27).
INSERT INTO contribution (developerId, workType, effort, workDate, evidenceLink, periodId)
VALUES (4, 'Testing', 2.0, '2026-06-29', NULL, 4);  -- period 4 = open quarter

-- Verify: newest entry for ajay in Q1 FY27.
SELECT id, workType, effort, workDate
FROM contribution
WHERE developerId = 4 AND periodId = 4
ORDER BY workDate DESC
LIMIT 3;

-- UPDATE: he actually spent 3 hours, not 2.
UPDATE contribution
SET effort = 3.0
WHERE developerId = 4 AND workDate = '2026-06-29'
LIMIT 1;

-- DELETE: wrong entry, remove it (demo cleanup so re-runs match).
DELETE FROM contribution
WHERE developerId = 4 AND workDate = '2026-06-29'
LIMIT 1;
