-- ===========================================================
-- 04_DML : 02_update_delete.sql
-- UPDATE / DELETE on top of the seed data. made sure every one
-- of these has a specific WHERE cause disaster while testing.  
-- Also, the subqueries are expected to return a single row, so LIMIT 1 is used to avoid errors.
-- ===========================================================

USE appraisal_portal;

-- correct a logged effort value (period looked up by label, not a magic id -
-- LIMIT 1 on the subquery since quarterLabel is expected to be a single row)
UPDATE contribution
SET effort = 3.5
WHERE developerId = 6 AND workType = 'Testing'
  AND periodId = (SELECT id FROM reviewPeriod WHERE quarterLabel = 'Q1 FY27' LIMIT 1);

-- lock the closed quarter's flag explicitly (fine to run twice, still ends up locked)
UPDATE reviewPeriod
SET isLocked = TRUE
WHERE quarterLabel = 'Q4 FY26'
LIMIT 1;

-- remove a single mis-submitted review
DELETE FROM review
WHERE fromEmployeeId = 2 AND toEmployeeId = 8
  AND periodId = (SELECT id FROM reviewPeriod WHERE quarterLabel = 'Q1 FY27' LIMIT 1)
LIMIT 1;
