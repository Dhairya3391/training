-- ===========================================================
-- 03_DDL : 01_alter.sql
-- ALTER TABLE syntax : add a column, change a type, drop the
-- column again. demoed on reviewPeriod and reverted at the end
-- so 04_DML/05_DQL further down still match 02_Tables exactly.
-- ===========================================================

USE appraisal_portal;

-- add a column
ALTER TABLE reviewPeriod
    ADD COLUMN notes VARCHAR(255) NULL;

-- change a column's type/definition
ALTER TABLE reviewPeriod
    MODIFY COLUMN notes VARCHAR(500) NULL;

-- rename a column
ALTER TABLE reviewPeriod
    RENAME COLUMN notes TO internalNotes;

-- drop the column again (keep the table matching 02_Tables)
ALTER TABLE reviewPeriod
    DROP COLUMN internalNotes;
