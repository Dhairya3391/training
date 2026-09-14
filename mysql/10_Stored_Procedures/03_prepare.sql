-- 10_Stored_Procedures / 03_prepare.sql
-- Prepare Statement = dynamic SQL built as a string, then executed.
-- Real-life use: grid filter where the quarter (or sort column) is only
-- known at runtime. Note: PREPARE only accepts a session @variable,
-- not a local v_ variable.
-- Author: dhairya

USE appraisal_portal;

DROP PROCEDURE IF EXISTS sp_DynamicPeriodEffort;

DELIMITER $$

CREATE PROCEDURE sp_DynamicPeriodEffort (IN p_periodId INT)
BEGIN
    SET @sql = 'SELECT developerId, SUM(effort) AS totalEffort FROM contribution WHERE periodId = ? GROUP BY developerId ORDER BY totalEffort DESC';
    SET @pid = p_periodId;

    PREPARE stmt FROM @sql;
    EXECUTE stmt USING @pid;
    DEALLOCATE PREPARE stmt;
END$$

DELIMITER ;

-- Same totals as 06_Aggregates, but the period arrives at runtime.
CALL sp_DynamicPeriodEffort(4);
