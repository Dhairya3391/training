-- 14_Transactions / commit_rollback.sql
-- Transaction = all-or-nothing. START TRANSACTION ... COMMIT saves,
-- ROLLBACK undoes everything since START.
-- Real-life use: log a contribution AND its review together - the report
-- must never see half-written data.
-- Author: dhairya

USE appraisal_portal;

-- use: START TRANSACTION; ... COMMIT;   (or ROLLBACK; to undo)
-- Happy path: both rows save together.
START TRANSACTION;  -- all or nothing

INSERT INTO contribution (developerId, workType, effort, workDate, evidenceLink, periodId)
VALUES (4, 'Documentation', 2.0, '2026-06-27', NULL, 4);

select * from contribution where workDate = '2026-06-27';

INSERT INTO review (fromEmployeeId, toEmployeeId, direction, comment, rating, periodId)
VALUES (2, 4, 'Downward', 'solid docs', 4, 4);

COMMIT;

-- Verify both landed.
SELECT developerId, workType, effort, workDate
FROM contribution
WHERE workDate = '2026-06-27'
LIMIT 1;

-- Cleanup so the demo is rerunnable.
DELETE FROM review
WHERE fromEmployeeId = 2 AND toEmployeeId = 4 AND comment = 'solid docs'
LIMIT 1;

DELETE FROM contribution
WHERE developerId = 4 AND workDate = '2026-06-27'
LIMIT 1;

-- Failure path (commented so it never runs by accident):
-- START TRANSACTION;
-- INSERT INTO contribution (developerId, workType, effort, workDate, periodId)
-- VALUES (4, 'Testing', 1.0, '2026-06-27', 4);
-- ROLLBACK;
-- the insert above is undone, nothing saved.