-- ===========================================================
-- 02_Tables : 01_employee_table.sql
-- one row per person. managerId is self-referential (FK back
-- to this same table), so a manager is also an employee.
-- ===========================================================

USE appraisal_portal;

DROP TABLE IF EXISTS employee;

CREATE TABLE employee (
    id        INT AUTO_INCREMENT PRIMARY KEY,
    name      VARCHAR(100) NOT NULL,
    email     VARCHAR(100) NOT NULL UNIQUE,
    role      ENUM ('JrDeveloper', 'SrDeveloper', 'TeamLead',
                    'AssistantProjectLead', 'ProjectLead',
                    'ProjectArchitect') NOT NULL,
    managerId INT NULL,
    FOREIGN KEY (managerId) REFERENCES employee (id)
);
