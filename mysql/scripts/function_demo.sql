-- Function demo — appraisal_portal
-- Real-life use: quarter label from any date, reusable in every
-- report query instead of repeating the math.
-- Author: dhairya

USE appraisal_portal;

DROP FUNCTION IF EXISTS QuarterOf;

DELIMITER $$

-- Returns e.g. 'Q1' for '2026-05-12'.
-- DETERMINISTIC is required: with binary logging on, mysql refuses to
-- create a function that does not declare how it behaves. The same date
-- always gives the same quarter, so DETERMINISTIC is accurate here.
CREATE FUNCTION QuarterOf(d DATE)
RETURNS VARCHAR(3)
DETERMINISTIC
BEGIN
    RETURN CONCAT('Q', QUARTER(d));
END $$

DELIMITER ;

-- use: SELECT QuarterOf('2026-05-12');   -> 'Q2'
-- Try it on contribution dates.
SELECT workDate, QuarterOf(workDate) AS quarter  -- 'Q1'..'Q4' from a DATE
FROM contribution
ORDER BY workDate
LIMIT 5;
