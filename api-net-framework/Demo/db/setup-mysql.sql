-- Local MySQL bootstrap for the Appraisal Portal training demo.
-- Run once as a MySQL administrator:
--   mysql -h 127.0.0.1 -P 3306 -u root -p < api-net-framework/Demo/db/setup-mysql.sql
--
-- The API creates and seeds the portal_* tables itself on startup.
-- This script only creates the database and the least-privilege demo user.

CREATE DATABASE IF NOT EXISTS appraisal_portal_demo
  CHARACTER SET utf8mb4
  COLLATE utf8mb4_0900_ai_ci;

CREATE USER IF NOT EXISTS 'appraisal'@'localhost'
  IDENTIFIED BY 'Appraisal#2026';

ALTER USER 'appraisal'@'localhost'
  IDENTIFIED BY 'Appraisal#2026';

GRANT ALL PRIVILEGES ON appraisal_portal_demo.* TO 'appraisal'@'localhost';
FLUSH PRIVILEGES;

-- Sanity check:
--   mysql -h 127.0.0.1 -P 3306 -u appraisal -p appraisal_portal_demo -e "SHOW TABLES;"
