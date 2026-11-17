-- 04_drop_table.sql (03_DDL)
-- DROP TABLE: removes the scratch table used by this folder's
-- demos so appraisal_portal is left clean for 04_DML onward.
-- Author: dhairya

USE appraisal_portal;

DROP TABLE IF EXISTS ddlScratchRenamed;

SHOW TABLES LIKE 'ddlScratch%';
