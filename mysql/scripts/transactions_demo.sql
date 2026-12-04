-- Transactions demo — appraisal_portal
-- Real-life use: log a contribution AND its review together —
-- either both save or neither does, so the report never sees
-- half-written data.
-- Author: dhairya

USE appraisal_portal;

-- use: START TRANSACTION; ... COMMIT;   (or ROLLBACK; to undo)
-- Happy path: both rows save.
-- periodId 4 = Q1 FY27, the open quarter. A locked period (1-3)
-- cannot be used here: trg_no_locked_period_insert rejects the insert.
START TRANSACTION;  -- all or nothing

INSERT INTO contribution (developerId, workType, effort, workDate, periodId)
VALUES (3, 'Documentation', 2.0, '2026-05-21', 4);

INSERT INTO review (fromEmployeeId, toEmployeeId, direction, comment, rating, periodId)
VALUES (2, 3, 'Downward', 'solid docs', 4, 4);

COMMIT;

-- Verify both landed.
SELECT id, workType, effort, workDate
FROM contribution
WHERE developerId = 3 AND workDate = '2026-05-21'
LIMIT 1;

-- Cleanup so the demo is rerunnable.
DELETE FROM review
WHERE fromEmployeeId = 2 AND toEmployeeId = 3 AND comment = 'solid docs'
LIMIT 1;

DELETE FROM contribution
WHERE developerId = 3 AND workDate = '2026-05-21'
LIMIT 1;

-- Something went wrong: undo everything since START TRANSACTION.
-- START TRANSACTION;
-- INSERT INTO contribution (developerId, workType, effort, workDate, periodId)
-- VALUES (3, 'Testing', 1.0, '2026-05-22', 4);
-- ROLLBACK;
