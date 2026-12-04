-- 10_Stored_Procedures / 02_temptable.sql
-- TempTable = scratch table that lives only for the connection.
-- Real-life use: appraisal report sums effort + ratings separately first,
-- then joins (joining both raw tables at once multiplies rows and
-- double-counts SUM(effort)).
-- Author: dhairya

USE appraisal_portal;

DROP PROCEDURE IF EXISTS sp_QuarterReportTemp;

DELIMITER $$

CREATE PROCEDURE sp_QuarterReportTemp (IN p_periodId INT)
BEGIN
    DROP TEMPORARY TABLE IF EXISTS tmpEffort;
    DROP TEMPORARY TABLE IF EXISTS tmpRating;

    CREATE TEMPORARY TABLE tmpEffort AS
    SELECT developerId, SUM(effort) AS totalEffort
    FROM contribution
    WHERE periodId = p_periodId
    GROUP BY developerId;

    CREATE TEMPORARY TABLE tmpRating AS
    SELECT toEmployeeId, ROUND(AVG(rating), 2) AS avgRating
    FROM review
    WHERE periodId = p_periodId
    GROUP BY toEmployeeId;

    SELECT e.name AS developerName,
           IFNULL(t.totalEffort, 0) AS totalEffort,
           IFNULL(r.avgRating, 0)   AS avgRating
    FROM employee e
    LEFT JOIN tmpEffort t ON t.developerId = e.id
    LEFT JOIN tmpRating r ON r.toEmployeeId = e.id
    ORDER BY e.name;

    DROP TEMPORARY TABLE IF EXISTS tmpEffort;
    DROP TEMPORARY TABLE IF EXISTS tmpRating;
END$$

DELIMITER ;

-- use: CALL sp_QuarterReportTemp(4);   -- 4 = Q1 FY27
-- Q1 FY27 appraisal report via temp tables.
CALL sp_QuarterReportTemp(4);  -- 4 = Q1 FY27
