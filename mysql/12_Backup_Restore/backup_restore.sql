-- 12_Backup_Restore / backup_restore.sql
-- Backup = copy out, Restore = load back. The dump commands run in the
-- TERMINAL (not Workbench); the safety-copy table runs in Workbench.
-- Real-life use: snapshot before locking a quarter; restore after a bad import.
-- Author: dhairya

-- Full backup to a file (terminal):
-- mysqldump -u root -p appraisal_portal > appraisal_backup.sql

-- Single-table backup (terminal):
-- mysqldump -u root -p appraisal_portal contribution > contribution_backup.sql

-- Restore whole database from that file (terminal):
-- mysql -u root -p appraisal_portal < appraisal_backup.sql

USE appraisal_portal;

-- In-Workbench safety copy while learning (no terminal needed).
DROP TABLE IF EXISTS contribution_backup;

CREATE TABLE contribution_backup AS
SELECT id, developerId, workType, effort, workDate, periodId
FROM contribution;

-- Row-count proof the copy matches.
SELECT COUNT(id) AS liveRows FROM contribution;
SELECT COUNT(id) AS backupRows FROM contribution_backup;

-- Restore path: re-insert from backup, then drop the copy.
-- INSERT INTO contribution (developerId, workType, effort, workDate, periodId)
-- SELECT developerId, workType, effort, workDate, periodId FROM contribution_backup;
-- DROP TABLE contribution_backup;
