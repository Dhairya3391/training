-- ===========================================================
-- 02_Tables : 05_review_table.sql
-- feedback between two people in a quarter. direction is what
-- makes it 360 : upward / downward / peer, and the appraisal
-- report (10_Appraisal_Report) weights by direction.
-- ===========================================================

USE appraisal_portal;

DROP TABLE IF EXISTS review;

CREATE TABLE review (
    id             INT AUTO_INCREMENT PRIMARY KEY,
    fromEmployeeId INT NOT NULL,
    toEmployeeId   INT NOT NULL,
    direction      ENUM ('Upward', 'Downward', 'Peer') NOT NULL,
    comment        TEXT NULL,
    rating         TINYINT NOT NULL CHECK (rating BETWEEN 1 AND 5),
    periodId       INT NOT NULL,
    createdAt      TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (fromEmployeeId) REFERENCES employee (id),
    FOREIGN KEY (toEmployeeId) REFERENCES employee (id),
    FOREIGN KEY (periodId) REFERENCES reviewPeriod (id)
);
