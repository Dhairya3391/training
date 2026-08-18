-- ===========================================================
-- 02_Tables : 03_reviewPeriod_table.sql
-- one quarter, the filter for every grid/report. isLocked
-- stops edits once the appraisal is finalised.
-- ===========================================================

USE appraisal_portal;

DROP TABLE IF EXISTS reviewPeriod;

CREATE TABLE reviewPeriod (
    id           INT AUTO_INCREMENT PRIMARY KEY,
    quarterLabel VARCHAR(20) NOT NULL,
    startDate    DATE NOT NULL,
    endDate      DATE NOT NULL,
    isLocked     BOOLEAN NOT NULL DEFAULT FALSE
);
