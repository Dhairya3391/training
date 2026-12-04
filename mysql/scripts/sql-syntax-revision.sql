-- sql syntax revision 24/07
-- practicing ddl dml dql + constraints and relations. not a real schema.
-- Author: dhairya
-- scratch tables (emp, project) - nothing here touches the portal schema.
-- dropped and rebuilt each run so it stays rerunnable.
USE appraisal_portal;

DROP TABLE IF EXISTS project;  -- scratch only
DROP TABLE IF EXISTS emp;

-- DDL with constraints
CREATE TABLE emp (
    id INT PRIMARY KEY,
    name VARCHAR(50) NOT NULL,
    dept VARCHAR(30) DEFAULT 'IT',
    salary DECIMAL(10,2) CHECK (salary > 0),
    email VARCHAR(100) UNIQUE
);

ALTER TABLE emp ADD COLUMN joining_date DATE;

ALTER TABLE emp DROP COLUMN joining_date;

-- relations / foreign key
CREATE TABLE project (
    id INT PRIMARY KEY,
    name VARCHAR(50),
    manager_id INT,
    FOREIGN KEY (manager_id) REFERENCES emp(id)
);

-- DML
INSERT INTO emp (id, name, dept, salary, email) VALUES
    (1, 'dhairya', 'IT', 50000.00, 'dhairya@foo.com'),
    (2, 'hardd', 'HR', 45000.00, 'hardd@foo.com'),
    (3, 'ajay', 'IT', 40000.00, 'ajay@foo.com');

-- salary constraint test
-- INSERT INTO emp (id, name, salary) VALUES (4, 'mansi', -100);

INSERT INTO project (id, name, manager_id) VALUES
    (10, 'portal', 1),
    (11, 'report', 2);

UPDATE emp SET dept = 'IT' WHERE name = 'hardd';

DELETE FROM emp WHERE id = 3;

-- DQL
SELECT id, name FROM emp WHERE dept = 'IT' ORDER BY name;

SELECT p.name, e.name AS manager
FROM project p
JOIN emp e ON p.manager_id = e.id;

SELECT dept, COUNT(id) FROM emp GROUP BY dept;
