-- Trigger demo — appraisal_portal
-- Real-life use: block edits to a locked quarter automatically,
-- so no app code can accidentally write into a finalised period.
-- Author: dhairya

USE appraisal_portal;

DROP TRIGGER IF EXISTS trg_no_locked_period_insert;

DELIMITER $$

-- Stops a contribution insert when its period is locked.
CREATE TRIGGER trg_no_locked_period_insert
BEFORE INSERT ON contribution
FOR EACH ROW
BEGIN
    DECLARE v_locked BOOLEAN;
    SELECT isLocked INTO v_locked
    FROM reviewPeriod
    WHERE id = NEW.periodId;
    IF v_locked THEN
        SIGNAL SQLSTATE '45000'
            SET MESSAGE_TEXT = 'Period is locked, insert blocked.';
    END IF;
END $$

DELIMITER ;

-- use: INSERT INTO contribution (..., periodId) -> fires automatically.
-- Test: this succeeds while Q1 FY27 is unlocked.
-- INSERT INTO contribution (developerId, workType, effort, workDate, periodId)
-- VALUES (3, 'Testing', 1.0, '2026-05-20', 1);  -- locked period -> blocked
