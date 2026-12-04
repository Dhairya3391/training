-- 10_Stored_Procedures / 03_prepare.sql
-- Prepared statement = run SQL text that is only known at runtime.
-- Real-life use: the appraisal grid passes the chosen quarter as a
-- filter, so the query is built when the request arrives instead of
-- having one hardcoded query per quarter.
-- Author: dhairya

USE appraisal_portal;

-- use: SET @v = ...; PREPARE stmt FROM @sql; EXECUTE stmt USING @v; DEALLOCATE PREPARE stmt;
-- 1. Plain SELECT for comparison: the period is written into the SQL.
SELECT developerId, workType, effort
FROM contribution
WHERE periodId = 4 AND workType = 'Development'
ORDER BY effort DESC
LIMIT 1;

-- 2. Same query, but the two filters are session variables and the SQL
--    text is assembled first, then prepared and executed.
--    PREPARE needs a user variable (@), not a local - a local cannot
--    be read before EXECUTE, because the statement does not exist yet.
SET @p_periodId = 4;
SET @p_workType = 'Development';

-- CONCAT builds the text; ? marks where the runtime values drop in, so
-- the period is never pasted into the string itself.
SET @sqlText = CONCAT(
    'SELECT developerId, workType, effort
     FROM contribution
     WHERE periodId = ? AND workType = ?
     ORDER BY effort DESC
     LIMIT 1');

PREPARE stmt FROM @sqlText;
EXECUTE stmt USING @p_periodId, @p_workType;
DEALLOCATE PREPARE stmt;

-- 3. Re-run the same prepared text with different values and no new SQL
--    written: the open quarter and a different workType.
SET @p_workType = 'Testing';

PREPARE stmt FROM @sqlText;
EXECUTE stmt USING @p_periodId, @p_workType;
DEALLOCATE PREPARE stmt;

-- 4. Optional filter: the workType is chosen at runtime, and if the user
--    left the dropdown empty the filter must not be added at all.
--    That is why the text is built conditionally rather than always
--    filtering - 'workType = ?' with an empty string would return nothing.
SET @p_workType = 'Design';

SET @sqlText = CONCAT(
    'SELECT developerId, workType, effort
     FROM contribution
     WHERE periodId = ?',
    IF(@p_workType = '',
       '',
       ' AND workType = ?'),
    ' ORDER BY effort DESC');

PREPARE stmt FROM @sqlText;

-- @p_workType is not empty here, so the statement expects two values.
EXECUTE stmt USING @p_periodId, @p_workType;
DEALLOCATE PREPARE stmt;

-- 5. Procedure that prepares internally: takes the period as a normal
--    parameter (p_) and maps it onto a session variable internally,
--    because PREPARE only accepts @ variables.
DROP PROCEDURE IF EXISTS sp_PrepareEffortByType;

DELIMITER $$

CREATE PROCEDURE sp_PrepareEffortByType (IN p_periodId INT, IN p_workType VARCHAR(20))
BEGIN
    SET @prepPeriodId = p_periodId;
    SET @prepWorkType = p_workType;

    SET @prepSql = CONCAT(
        'SELECT developerId, workType, effort
         FROM contribution
         WHERE periodId = ? AND workType = ?
         ORDER BY effort DESC');

    PREPARE prepStmt FROM @prepSql;
    EXECUTE prepStmt USING @prepPeriodId, @prepWorkType;
    DEALLOCATE PREPARE prepStmt;
END$$

DELIMITER ;

-- use: CALL sp_PrepareEffortByType(4, 'Development');   -- 4 = Q1 FY27
-- Q1 FY27 development work, via the procedure.
CALL sp_PrepareEffortByType(4, 'Development');  -- 4 = Q1 FY27

-- Same procedure, different arguments - no new SQL written.
CALL sp_PrepareEffortByType(4, 'Design');

-- 6. Proof the runtime value is what changes the result: the same
--    prepared text, one locked-history period instead of the open one.
--    A locked quarter still reads fine - the trigger only blocks writes.
CALL sp_PrepareEffortByType(1, 'Development');
