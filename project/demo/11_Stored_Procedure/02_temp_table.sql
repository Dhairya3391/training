-- ===========================================================
-- 11_Stored_Procedure : 02_temp_table.sql
-- same double-counting issue as 10_Appraisal_Report, just
-- solved with real temp tables instead of subqueries this time
-- (module notes list them separately so wanted to actually try
-- CREATE TEMPORARY TABLE, not just the inline version). these
-- disappear on their own once the connection closes, but I drop
-- them manually at the end anyway - felt safer.
-- ===========================================================

USE appraisal_portal;

DROP PROCEDURE IF EXISTS sp_StageQuarterlyTotals;

DELIMITER $$

CREATE PROCEDURE sp_StageQuarterlyTotals(IN p_periodId INT)
BEGIN
    DROP TEMPORARY TABLE IF EXISTS tempContributionTotals;
    CREATE TEMPORARY TABLE tempContributionTotals (
        developerId       INT PRIMARY KEY,
        totalEffort       DECIMAL(6,2),
        contributionCount INT
    );

    INSERT INTO tempContributionTotals (developerId, totalEffort, contributionCount)
    SELECT developerId, SUM(effort), COUNT(id)
    FROM contribution
    WHERE periodId = p_periodId
    GROUP BY developerId;

    DROP TEMPORARY TABLE IF EXISTS tempReviewTotals;
    CREATE TEMPORARY TABLE tempReviewTotals (
        employeeId        INT PRIMARY KEY,
        avgRatingReceived DECIMAL(4,2),
        reviewsReceived   INT
    );

    INSERT INTO tempReviewTotals (employeeId, avgRatingReceived, reviewsReceived)
    SELECT toEmployeeId, ROUND(AVG(rating), 2), COUNT(id)
    FROM review
    WHERE periodId = p_periodId
    GROUP BY toEmployeeId;

    -- both temp tables are already one row per employee at this point,
    -- so joining them here doesn't blow up the numbers like joining
    -- contribution + review straight to employee did.
    SELECT e.name AS developerName,
           COALESCE(ct.totalEffort, 0)        AS totalEffort,
           COALESCE(ct.contributionCount, 0)  AS contributionCount,
           COALESCE(rt.avgRatingReceived, 0)  AS avgRatingReceived,
           COALESCE(rt.reviewsReceived, 0)    AS reviewsReceived
    FROM employee e
    LEFT JOIN tempContributionTotals ct ON ct.developerId = e.id
    LEFT JOIN tempReviewTotals rt       ON rt.employeeId  = e.id
    ORDER BY totalEffort DESC;

    DROP TEMPORARY TABLE IF EXISTS tempContributionTotals;
    DROP TEMPORARY TABLE IF EXISTS tempReviewTotals;
END$$

DELIMITER ;

CALL sp_StageQuarterlyTotals(
    (SELECT id FROM reviewPeriod WHERE quarterLabel = 'Q4 FY26' LIMIT 1)
);
