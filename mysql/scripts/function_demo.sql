-- Function demo — appraisal_portal
-- Real-life use: quarter label from any date, reusable in every
-- report query instead of repeating the math.
-- Author: dhairya

USE appraisal_portal;

DROP FUNCTION IF EXISTS QuarterOf;

DELIMITER $$

-- Returns e.g. 'Q1' for '2026-05-12'.
CREATE FUNCTION QuarterOf(d DATE)
RETURNS VARCHAR(3)
-- ai suggested to add "DETERMINISTIC" so mysql know it's deterministic and can optimize it better.
BEGIN
    RETURN CONCAT('Q', QUARTER(d));
END $$

DELIMITER ;

-- Try it on contribution dates.
SELECT workDate, QuarterOf(workDate) AS quarter
FROM contribution
ORDER BY workDate
LIMIT 5;
