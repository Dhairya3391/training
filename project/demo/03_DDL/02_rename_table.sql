-- ===========================================================
-- 03_DDL : 02_rename_table.sql
-- RENAME TABLE syntax. run against a scratch table, not the
-- real schema, so the rest of the demo is unaffected.
-- ===========================================================

USE appraisal_portal;

CREATE TABLE ddlScratch (id INT AUTO_INCREMENT PRIMARY KEY, note VARCHAR(50));

RENAME TABLE ddlScratch TO ddlScratchRenamed;

-- confirm the rename
SHOW TABLES LIKE 'ddlScratch%';
