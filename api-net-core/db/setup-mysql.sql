-- Local MySQL bootstrap for the Appraisal Portal .NET Core demo.
-- Run once as a MySQL administrator:
--   mysql -h 127.0.0.1 -P 3306 -u root -p < api-net-core/db/setup-mysql.sql
--
-- BasicApi creates the categories, category_audit, users, contributions and
-- reviews tables and seeds them on startup. This script only creates the
-- database and the least-privilege demo user used by ConnectionStrings:Portal.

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
