-- 02_DDL / create_alter_drop.sql
-- DDL = shape of tables. Demo runs on a scratch table so the portal
-- tables are never at risk. Real-life use: this is how employee /
-- contribution / reviewPeriod were first created (see project/schema.sql).
-- Author: dhairya

USE appraisal_portal;

-- CREATE: same style as schema.sql (PK, NOT NULL, CHECK, FK).
DROP TABLE IF EXISTS demoWorkLog;

CREATE TABLE demoWorkLog (  -- scratch table only
    id          INT AUTO_INCREMENT PRIMARY KEY,
    developerId INT NOT NULL,
    workType    VARCHAR(20) NOT NULL,
    effort      DECIMAL(5,2) NOT NULL DEFAULT 0 CHECK (effort >= 0),
    FOREIGN KEY (developerId) REFERENCES employee (id)
);

-- ALTER: add a column the portal forgot on day one (evidenceLink
-- was added to contribution exactly like this).
ALTER TABLE demoWorkLog
    ADD COLUMN workDate DATE NOT NULL;

-- ALTER again: widen workType once longer values show up.
ALTER TABLE demoWorkLog
    MODIFY COLUMN workType VARCHAR(30) NOT NULL;

-- DROP: remove the scratch table, portal tables untouched.
DROP TABLE demoWorkLog;
