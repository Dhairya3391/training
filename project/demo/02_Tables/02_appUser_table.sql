-- ===========================================================
-- 02_Tables : 02_appUser_table.sql
-- login, separate from the org chart : a row exists here only
-- if the employee can log in. depends on employee, so it is
-- created (and dropped) after it.
-- ===========================================================

USE appraisal_portal;

DROP TABLE IF EXISTS appUser;

CREATE TABLE appUser (
    id           INT AUTO_INCREMENT PRIMARY KEY,
    employeeId   INT NOT NULL,
    username     VARCHAR(50) NOT NULL UNIQUE,
    passwordHash VARCHAR(255) NOT NULL,
    FOREIGN KEY (employeeId) REFERENCES employee (id)
);
