-- 09_Other / 03_trigger.sql
-- Trigger = auto-runs on INSERT/UPDATE/DELETE.
-- Real-life use: block writes into a locked quarter even if app code
-- forgets to check reviewPeriod.isLocked first.
-- Author: dhairya

USE appraisal_portal;

DROP TRIGGER IF EXISTS trg_no_locked_period_insert;

DELIMITER $$

CREATE TRIGGER trg_no_locked_period_insert
BEFORE INSERT ON contribution
FOR EACH ROW
BEGIN
    DECLARE v_locked BOOLEAN;

    SELECT isLocked INTO v_locked
    FROM reviewPeriod
    WHERE id = NEW.periodId
    LIMIT 1;

    IF v_locked THEN
        SIGNAL SQLSTATE '45000'
            SET MESSAGE_TEXT = 'Period is locked, insert blocked.';
    END IF;
END$$

DELIMITER ;

-- use: INSERT INTO contribution (..., periodId) -> trigger checks it (no CALL).
-- Test while Q1 FY27 (id 4) is unlocked: succeeds, then clean up.
INSERT INTO contribution (developerId, workType, effort, workDate, periodId)
VALUES (4, 'Testing', 1.0, '2026-06-28', 4);  -- open period -> allowed

DELETE FROM contribution
WHERE developerId = 4 AND workDate = '2026-06-28' AND periodId = 4
LIMIT 1;

-- Locked-period proof (needs a locked row, e.g. periodId 1 = Q2 FY26):
-- raises 'Period is locked, insert blocked.' instead of inserting.
-- INSERT INTO contribution (developerId, workType, effort, workDate, periodId)
-- VALUES (4, 'Testing', 1.0, '2025-08-20', 1);
