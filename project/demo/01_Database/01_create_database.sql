-- ===========================================================
-- 01_create_database.sql
-- full demo flow, step 1 : create the database used by every
-- other script in this folder.
--
-- safe to re-run : drops the database first so the whole demo
-- (01_Database -> 11_Stored_Procedure) can be replayed from a
-- clean slate in Workbench without manual cleanup.
-- ===========================================================

DROP DATABASE IF EXISTS appraisal_portal;
CREATE DATABASE appraisal_portal;

USE appraisal_portal;
