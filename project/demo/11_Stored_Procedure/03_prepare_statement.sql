-- ===========================================================
-- 11_Stored_Procedure : 03_prepare_statement.sql
-- PREPARE/EXECUTE - dynamic sql, for when you don't know part
-- of the query until the procedure is actually called (here,
-- which column to sort by).
--
-- gotcha I ran into : you can EXECUTE...USING a value like
-- p_developerId as a normal param, but you can't do that for a
-- column name, it has to be pasted into the string directly.
-- pasting p_sortColumn straight in unchecked means whoever calls
-- this could pass literally anything (found this out reading
-- about sql injection, not something I'd have thought of on my
-- own) so there's an IF check above rejecting anything that
-- isn't one of the 3 real column names before it gets near the
-- query string.
--
-- one exception to the query rules doc here : it says avoid
-- @session variables and use local ones instead, but PREPARE
-- only accepts a string literal or an @variable, not a normal
-- DECLAREd local one - tried it, MySQL just throws a syntax
-- error. so @v_sql / @v_developerId below are the one place in
-- this whole demo that has to break that rule.
-- ===========================================================

USE appraisal_portal;

DROP PROCEDURE IF EXISTS sp_ContributionsSortedBy;

DELIMITER $$

CREATE PROCEDURE sp_ContributionsSortedBy(IN p_developerId INT, IN p_sortColumn VARCHAR(20))
BEGIN
    IF p_sortColumn NOT IN ('effort', 'workDate', 'workType') THEN
        SIGNAL SQLSTATE '45000'
            SET MESSAGE_TEXT = 'p_sortColumn must be one of: effort, workDate, workType';
    END IF;

    SET @v_sql = CONCAT(
        'SELECT id, workType, effort, workDate FROM contribution ',
        'WHERE developerId = ? ORDER BY ', p_sortColumn, ' DESC'
    );

    PREPARE stmt FROM @v_sql;
    SET @v_developerId = p_developerId;
    EXECUTE stmt USING @v_developerId;
    DEALLOCATE PREPARE stmt;
END$$

DELIMITER ;

CALL sp_ContributionsSortedBy(4, 'effort');
CALL sp_ContributionsSortedBy(4, 'workDate');

-- uncomment to see the allow-list check reject an unknown column:
-- CALL sp_ContributionsSortedBy(4, 'evidenceLink; drop table employee');
