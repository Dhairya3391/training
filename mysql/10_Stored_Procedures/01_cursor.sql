-- 10_Stored_Procedures / 01_cursor.sql
-- Cursor = row-by-row loop inside a procedure (used only where a plain
-- GROUP BY cannot do the job). Real-life use: per-developer walk for a
-- custom appraisal note; totals themselves stay set-based (SUM).
-- Author: dhairya

USE appraisal_portal;

DROP PROCEDURE IF EXISTS sp_CursorEffortTotal;

DELIMITER $$

CREATE PROCEDURE sp_CursorEffortTotal (IN p_periodId INT)
BEGIN
    DECLARE v_done INT DEFAULT FALSE;
    DECLARE v_effort DECIMAL(5,2);
    DECLARE v_total DECIMAL(10,2) DEFAULT 0;
    DECLARE cur CURSOR FOR
        SELECT effort FROM contribution WHERE periodId = p_periodId;
    DECLARE CONTINUE HANDLER FOR NOT FOUND SET v_done = TRUE;

    OPEN cur;
    read_loop: LOOP
        FETCH cur INTO v_effort;
        IF v_done THEN
            LEAVE read_loop; 
        END IF;
        SET v_total = v_total + v_effort;
    END LOOP;
    CLOSE cur;

    SELECT v_total AS totalEffortByCursor;
END$$

DELIMITER ;

-- use: CALL sp_CursorEffortTotal(4);   -- 4 = Q1 FY27
-- Q1 FY27 total via cursor (compare with SELECT SUM in 06_Aggregates).
CALL sp_CursorEffortTotal(4);  -- 4 = Q1 FY27
