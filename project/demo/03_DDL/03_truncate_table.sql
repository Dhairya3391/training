-- ===========================================================
-- 03_DDL : 03_truncate_table.sql
-- TRUNCATE TABLE : wipes all rows and resets auto_increment,
-- unlike DELETE which keeps the counter. demoed on the scratch
-- table from 02_rename_table.sql.
-- ===========================================================

USE appraisal_portal;

INSERT INTO ddlScratchRenamed (note) VALUES ('row 1'), ('row 2'), ('row 3');

-- count with the key column, not COUNT(*), per query rules
SELECT COUNT(id) AS rowsBeforeTruncate
FROM ddlScratchRenamed;

TRUNCATE TABLE ddlScratchRenamed;

SELECT COUNT(id) AS rowsAfterTruncate
FROM ddlScratchRenamed;
