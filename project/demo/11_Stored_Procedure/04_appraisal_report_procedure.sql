-- ===========================================================
-- 11_Stored_Procedure : 04_appraisal_report_procedure.sql
-- same query as 10_Appraisal_Report query 1, just wrapped in a
-- procedure and filtered to one quarter instead of all of them.
-- idea being the C# API can just CALL this later instead of me
-- pasting that whole select into the api code - not sure yet if
-- that's actually how it'll get wired up but seemed worth
-- trying now while it's fresh.
-- ===========================================================

USE appraisal_portal;

DROP PROCEDURE IF EXISTS sp_QuarterlyAppraisalReport;

DELIMITER $$

CREATE PROCEDURE sp_QuarterlyAppraisalReport(IN p_quarterLabel VARCHAR(20))
BEGIN
    DECLARE v_periodId INT;

    SELECT id INTO v_periodId
    FROM reviewPeriod
    WHERE quarterLabel = p_quarterLabel
    LIMIT 1;

    IF v_periodId IS NULL THEN
        SIGNAL SQLSTATE '45000'
            SET MESSAGE_TEXT = 'Unknown quarterLabel - check reviewPeriod.quarterLabel';
    END IF;

    SELECT
        e.name AS developerName,
        COALESCE(contrib.totalEffort, 0)        AS totalEffortLogged,
        COALESCE(contrib.contributionCount, 0)  AS contributionCount,
        COALESCE(rec.avgRatingReceived, 0)      AS avgRatingReceived,
        COALESCE(rec.reviewsReceived, 0)        AS reviewsReceived
    FROM employee e
    LEFT JOIN (
        SELECT developerId, SUM(effort) AS totalEffort, COUNT(id) AS contributionCount
        FROM contribution
        WHERE periodId = v_periodId
        GROUP BY developerId
    ) contrib ON contrib.developerId = e.id
    LEFT JOIN (
        SELECT toEmployeeId, ROUND(AVG(rating), 2) AS avgRatingReceived, COUNT(id) AS reviewsReceived
        FROM review
        WHERE periodId = v_periodId
        GROUP BY toEmployeeId
    ) rec ON rec.toEmployeeId = e.id
    ORDER BY e.name;
END$$

DELIMITER ;

CALL sp_QuarterlyAppraisalReport('Q1 FY27');
CALL sp_QuarterlyAppraisalReport('Q4 FY26');
