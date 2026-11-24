-- ===========================================================
-- flow_demo.sql
-- This file strings the same tables together into the actual
-- sequence of things that happen in the appraisal portal, quarter
-- by quarter, so it can be read top to bottom and explained as
-- "here is what the app is really doing, one query at a time".
--
-- The story, in order:
--   1. a new hire joins and gets a login
--   2. she logs her first bit of work
--   3. she leaves upward feedback for her manager
--   4. her manager checks the team's work for the quarter
--   5. quarter end: appraisal report for everyone (as a procedure)
--   6. quarter end: the quarter gets locked (as a procedure)
--   7. the next quarter is opened so work can continue
--   8. a procedure that guards against logging work into a
--      locked quarter - shows both the accepted and rejected case
-- ===========================================================

USE appraisal_portal;


-- -----------------------------------------------------------
-- FLOW 1 : new hire joins the org chart and gets a login
-- HR/onboarding creates the employee row first (so she has a
-- place in the hierarchy), then a login is created on top of it.
-- These are two separate tables on purpose (see schema.sql) :
-- not everyone in the org chart needs to log in on day one.
-- -----------------------------------------------------------

-- sneha joins as a JrDeveloper under ajay (employee id 4)
INSERT INTO employee (name, email, role, managerId)
VALUES ('sneha', 'sneha@mail.com', 'JrDeveloper', 4);

-- remember her new id instead of hardcoding it, so this file can
-- be re-run without checking what auto_increment landed on
-- saw this last_insert_id() trick in the MySQL docs.
SET @newEmpId = LAST_INSERT_ID();

-- in the real app the password is hashed before it ever reaches
-- this query - the demo just stores a placeholder string for it
INSERT INTO appUser (employeeId, username, passwordHash)
VALUES (@newEmpId, 'sneha', 'anypassword');

-- what the login page runs when sneha signs in : one row back
-- means the credentials matched, so it gets LIMIT 1
SELECT id, employeeId, username
FROM appUser
WHERE username = 'sneha' AND passwordHash = 'anypassword'  -- in the real app this is a hash check, not plaintext
LIMIT 1;


-- -----------------------------------------------------------
-- FLOW 2 : sneha logs her first piece of work
-- This is the contribution form : one row per thing she did,
-- filed straight into the quarter that is currently open
-- (Q1 FY27, periodId 4 from the sample data).
-- -----------------------------------------------------------

INSERT INTO contribution (developerId, workType, effort, workDate, evidenceLink, periodId)
VALUES (@newEmpId, 'Development', 3.0, '2026-06-25', NULL, 4);

-- her own contributions grid, newest work last
SELECT workType, effort, workDate
FROM contribution
WHERE developerId = @newEmpId
ORDER BY workDate;


-- -----------------------------------------------------------
-- FLOW 3 : 360 feedback - sneha reviews ajay upward
-- This is the review form. Direction is 'Upward' because sneha
-- (JrDeveloper) is reviewing ajay, who is above her.
-- -----------------------------------------------------------

INSERT INTO review (fromEmployeeId, toEmployeeId, direction, comment, rating, periodId)
VALUES (@newEmpId, 4, 'Upward', 'ajay walked me through the setup on day one', 5, 4);

-- ajay checking the feedback he has received this quarter
SELECT fromEmp.name AS reviewer, r.direction, r.comment, r.rating
FROM review r
INNER JOIN employee fromEmp ON fromEmp.id = r.fromEmployeeId
WHERE r.toEmployeeId = 4 AND r.periodId = 4
ORDER BY r.createdAt;


-- -----------------------------------------------------------
-- FLOW 4 : ajay (manager) checks his team's work mid-quarter
-- The contributions grid, server-side filtered by period, but
-- scoped to just the people who report to ajay.
-- -----------------------------------------------------------

SELECT e.name AS developerName, c.workType, c.effort, c.workDate
FROM contribution c
INNER JOIN employee e ON e.id = c.developerId
WHERE e.managerId = 4 AND c.periodId = 4
ORDER BY c.workDate;


-- -----------------------------------------------------------
-- FLOW 5 : quarter end - the appraisal report
-- Effort and ratings are summed separately first (one row per
-- developer each), then joined - joining contribution and review
-- straight to employee at the same time would multiply rows and
-- make SUM(effort) count entries more than once (see FLOW.md).
-- Wrapped as a procedure so the whole report is just one CALL.
-- -----------------------------------------------------------

DELIMITER $$

CREATE PROCEDURE sp_GetAppraisalReport (IN p_periodId INT)
BEGIN
    SELECT
        e.name AS developerName,
        IFNULL(effortByDev.totalEffort, 0) AS totalEffort,
        IFNULL(ratingByDev.avgRating, 0)   AS avgRating
    FROM employee e
    LEFT JOIN (
        SELECT developerId, SUM(effort) AS totalEffort
        FROM contribution
        WHERE periodId = p_periodId
        GROUP BY developerId
    ) effortByDev ON effortByDev.developerId = e.id
    LEFT JOIN (
        SELECT toEmployeeId, ROUND(AVG(rating), 2) AS avgRating
        FROM review
        WHERE periodId = p_periodId
        GROUP BY toEmployeeId
    ) ratingByDev ON ratingByDev.toEmployeeId = e.id
    ORDER BY e.name;
END$$

DELIMITER ;

-- run the Q1 FY27 report for every developer in one call
CALL sp_GetAppraisalReport(4);


-- -----------------------------------------------------------
-- FLOW 6 : quarter end - lock the quarter
-- Once the report is signed off, isLocked flips to TRUE so the
-- app stops accepting new contributions/reviews for it.
-- -----------------------------------------------------------

DELIMITER $$

CREATE PROCEDURE sp_LockReviewPeriod (IN p_periodId INT)
BEGIN
    UPDATE reviewPeriod
    SET isLocked = TRUE
    WHERE id = p_periodId;
END$$

DELIMITER ;

CALL sp_LockReviewPeriod(4);

-- confirm it took - single row expected, so LIMIT 1
SELECT quarterLabel, isLocked
FROM reviewPeriod
WHERE id = 4
LIMIT 1;


-- -----------------------------------------------------------
-- FLOW 7 : open the next quarter
-- Locking the old quarter isn't enough on its own - work has to
-- have somewhere to go, so the next quarter is opened right after.
-- -----------------------------------------------------------

INSERT INTO reviewPeriod (quarterLabel, startDate, endDate, isLocked)
VALUES ('Q2 FY27', '2026-07-01', '2026-09-30', FALSE);

SET @newPeriodId = LAST_INSERT_ID();

-- what the app calls whenever it needs "the current quarter" -
-- there should only ever be one unlocked row, hence LIMIT 1
SELECT id, quarterLabel
FROM reviewPeriod
WHERE isLocked = FALSE
LIMIT 1;


-- -----------------------------------------------------------
-- FLOW 8 : the lock actually has to be enforced somewhere
-- isLocked only means something if every write checks it first.
-- This procedure is the guard the contribution form would call
-- through instead of inserting directly.
-- The signal sqlstate '45000' is picked up from how to throw exception in sql.
-- -----------------------------------------------------------

DELIMITER $$

CREATE PROCEDURE sp_AddContribution (
    IN p_developerId  INT,
    IN p_workType     VARCHAR(20),
    IN p_effort       DECIMAL(5,2),
    IN p_workDate     DATE,
    IN p_evidenceLink VARCHAR(255),
    IN p_periodId     INT
)
BEGIN
    DECLARE v_isLocked BOOLEAN;

    SELECT isLocked INTO v_isLocked
    FROM reviewPeriod
    WHERE id = p_periodId
    LIMIT 1;

    IF v_isLocked THEN
        SIGNAL SQLSTATE '45000'
            SET MESSAGE_TEXT = 'this quarter is locked, contribution rejected';
    ELSE
        INSERT INTO contribution (developerId, workType, effort, workDate, evidenceLink, periodId)
        VALUES (p_developerId, p_workType, p_effort, p_workDate, p_evidenceLink, p_periodId);
    END IF;
END$$

DELIMITER ;

-- accepted : Q2 FY27 is the open quarter from FLOW 7
CALL sp_AddContribution(@newEmpId, 'Testing', 2.0, '2026-07-05', NULL, @newPeriodId);

-- rejected : Q1 FY27 (id 4) was locked in FLOW 6, so this line
-- raises "this quarter is locked, contribution rejected" instead
-- of inserting anything - this is the same rule the app enforces
-- in the UI, just shown at the database level
CALL sp_AddContribution(@newEmpId, 'Testing', 1.0, '2026-06-28', NULL, 4);
