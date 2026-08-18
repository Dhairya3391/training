-- ===========================================================
-- 03_DDL : 04_drop_table.sql
-- DROP TABLE : removes the scratch table used by this folder's
-- demos so appraisal_portal is left clean for 04_DML onward.
-- ===========================================================

USE appraisal_portal;

DROP TABLE IF EXISTS ddlScratchRenamed;

SHOW TABLES LIKE 'ddlScratch%';
