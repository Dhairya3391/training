-- ===========================================================
-- 11_Stored_Procedure : 01_cursor.sql
-- first cursor. a normal GROUP BY can't stick a text label like
-- "High"/"Low" on each row while looping - well it can with
-- CASE actually (see 06_Aggr_Function), but wanted to practice
-- an actual cursor loop since that's on the TODO list, so did
-- it the long way on purpose here.
--
-- variable naming here follows the query rules doc : parameters
-- get a p_ prefix, local DECLAREd variables get a v_ prefix.
-- ===========================================================

USE appraisal_portal;

DROP TABLE IF EXISTS cursorEffortReport;
CREATE TABLE cursorEffortReport (
    employeeId   INT PRIMARY KEY,
    employeeName VARCHAR(100),
    totalEffort  DECIMAL(6,2),
    effortGrade  VARCHAR(20)
);

DROP PROCEDURE IF EXISTS sp_GradeDeveloperEffortViaCursor;

DELIMITER $$

CREATE PROCEDURE sp_GradeDeveloperEffortViaCursor(IN p_periodId INT)
BEGIN
    DECLARE v_done       TINYINT DEFAULT FALSE;
    DECLARE v_employeeId INT;
    DECLARE v_name       VARCHAR(100);
    DECLARE v_effort     DECIMAL(6,2);

    -- one row per employee, effort for the period passed in (0 if they
    -- logged nothing that quarter - same gap as the LEFT JOIN in 08_JOINS)
    DECLARE employeeCursor CURSOR FOR
        SELECT e.id, e.name,
               COALESCE((SELECT SUM(c.effort) FROM contribution c
                         WHERE c.developerId = e.id AND c.periodId = p_periodId), 0)
        FROM employee e;

    DECLARE CONTINUE HANDLER FOR NOT FOUND SET v_done = TRUE;

    TRUNCATE TABLE cursorEffortReport;

    OPEN employeeCursor;

    readLoop: LOOP
        FETCH employeeCursor INTO v_employeeId, v_name, v_effort;
        IF v_done THEN
            LEAVE readLoop;
        END IF;

        INSERT INTO cursorEffortReport (employeeId, employeeName, totalEffort, effortGrade)
        VALUES (
            v_employeeId, v_name, v_effort,
            CASE
                WHEN v_effort >= 8 THEN 'High'
                WHEN v_effort >= 3 THEN 'Moderate'
                WHEN v_effort > 0  THEN 'Low'
                ELSE 'None logged'
            END
        );
    END LOOP;

    CLOSE employeeCursor;
END$$

DELIMITER ;

CALL sp_GradeDeveloperEffortViaCursor(
    (SELECT id FROM reviewPeriod WHERE quarterLabel = 'Q1 FY27' LIMIT 1)
);

SELECT employeeId, employeeName, totalEffort, effortGrade
FROM cursorEffortReport
ORDER BY totalEffort DESC;
