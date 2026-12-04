-- Backup / Restore — appraisal_portal
-- Not runnable queries: run these in the terminal, not Workbench.
-- Real-life use: snapshot before quarterly lock, restore if a
-- bad import wipes contributions.
-- Author: dhairya
-- Full backup to a file:
-- mysqldump -u root -p appraisal_portal > appraisal_backup.sql  -- full backup

-- Restore from that file:
-- mysql -u root -p appraisal_portal < appraisal_backup.sql

-- While learning, a quick in-Workbench safety copy works too:
-- CREATE TABLE contribution_backup AS SELECT * FROM contribution;
