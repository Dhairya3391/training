-- Transactions demo — appraisal_portal
-- Real-life use: log a contribution AND its review together —
-- either both save or neither does, so the report never sees
-- half-written data.
-- Author: dhairya

USE appraisal_portal;

-- Happy path: both rows save.
START TRANSACTION;

INSERT INTO contribution (developerId, workType, effort, workDate, periodId)
VALUES (3, 'Documentation', 2.0, '2026-05-21', 1);

INSERT INTO review (fromEmployeeId, toEmployeeId, direction, comment, rating, periodId)
VALUES (2, 3, 'Downward', 'solid docs', 4, 1);

COMMIT;

-- Something went wrong: undo everything since START TRANSACTION.
-- START TRANSACTION;
-- INSERT INTO contribution (developerId, workType, effort, workDate, periodId)
-- VALUES (3, 'Testing', 1.0, '2026-05-22', 1);
-- ROLLBACK;
