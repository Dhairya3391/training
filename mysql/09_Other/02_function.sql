-- 09_Other / 02_function.sql
-- Function = reusable calculation returning one value.
-- Real-life use: QuarterOf(workDate) gives 'Q1'..'Q4' in every report
-- query instead of repeating quarter math.
-- Author: dhairya

USE appraisal_portal;

DROP FUNCTION IF EXISTS QuarterOf;

DELIMITER $$

CREATE FUNCTION QuarterOf(d DATE)
RETURNS VARCHAR(3)
DETERMINISTIC
BEGIN
    RETURN CONCAT('Q', QUARTER(d));
END$$

DELIMITER ;

-- use: SELECT QuarterOf('2026-05-23');   -> 'Q2'
select QuarterOf('2022-05-23');  -- -> 'Q2' (Q1..Q4)

-- Try it on contribution dates.
SELECT workDate, QuarterOf(workDate) AS quarter
FROM contribution
ORDER BY workDate
LIMIT 5;

select QuaterOf(29-08-2026);

-- Real use: group effort by computed quarter label.
SELECT QuarterOf(workDate) AS quarter, SUM(effort) AS totalEffort
FROM contribution
GROUP BY QuarterOf(workDate)
ORDER BY quarter;
