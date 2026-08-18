-- ===========================================================
-- 02_Tables : 04_contribution_table.sql
-- what a dev did, logged as it happens. periodId is filled by
-- the app at insert time (workDate -> quarter) so period
-- reports avoid a date-range join.
-- ===========================================================

USE appraisal_portal;

DROP TABLE IF EXISTS contribution;

CREATE TABLE contribution (
    id           INT AUTO_INCREMENT PRIMARY KEY,
    developerId  INT NOT NULL,
    workType     ENUM ('Development', 'Testing', 'Documentation',
                       'Design', 'Other') NOT NULL,
    effort       DECIMAL (5,2) NOT NULL DEFAULT 0 CHECK (effort >= 0),
    workDate     DATE NOT NULL,
    evidenceLink VARCHAR(255) NULL,
    periodId     INT NOT NULL,
    createdAt    TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (developerId) REFERENCES employee (id),
    FOREIGN KEY (periodId) REFERENCES reviewPeriod (id)
);
