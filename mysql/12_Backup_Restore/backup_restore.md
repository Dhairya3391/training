# 12. Backup and Restore (MySQL Workbench)

**Author:** Dhairya  
**Database:** `appraisal_portal`

## What is Backup and Restore?

- **Backup:** Creating a copy of database data so it can be recovered later.
- **Restore:** Loading the saved backup back into the database.

**Real-life uses:**

- Take a backup before making major changes.
- Restore data after accidental deletion or a failed import.
- Keep a snapshot before locking a completed quarter.

---

# Method 1: Backup using MySQL Workbench (GUI)

1. Open **MySQL Workbench**.
2. Go to **Server → Data Export**.
3. Select the `appraisal_portal` database.
4. Choose **Dump Structure and Data** (recommended).
5. Select a folder to save the backup.
6. Click **Start Export**.

**Output:** A `.sql` backup file is created.

---

# Method 2: Restore using MySQL Workbench (GUI)

1. Open **MySQL Workbench**.
2. Go to **Server → Data Import**.
3. Select **Import from Self-Contained File**.
4. Choose the backup `.sql` file.
5. Select the target database `appraisal_portal`.
6. Click **Start Import**.

**Output:** The database is restored.

---

# Method 3: Backup using Terminal

### Full Database Backup

```bash
mysqldump -u root -p appraisal_portal > appraisal_backup.sql  # full backup
```

Creates a complete backup of the database.

### Single Table Backup

```bash
mysqldump -u root -p appraisal_portal contribution > contribution_backup.sql
```

Creates a backup of only the `contribution` table.

---

# Method 4: Restore using Terminal

### Restore Complete Database

```bash
mysql -u root -p appraisal_portal < appraisal_backup.sql
```

Restores the entire database.

### Restore Single Table

```bash
mysql -u root -p appraisal_portal < contribution_backup.sql
```

Restores only the backed-up table.

---

# Method 5: Safety Copy Inside Workbench

This method creates a temporary backup table without using the terminal.

```sql
USE appraisal_portal;

DROP TABLE IF EXISTS contribution_backup;

CREATE TABLE contribution_backup AS
SELECT
    id,
    developerId,
    workType,
    effort,
    workDate,
    periodId
FROM contribution;
```

---

# Verify the Backup

Check that both tables contain the same number of rows.

```sql
SELECT COUNT(*) AS liveRows
FROM contribution;

SELECT COUNT(*) AS backupRows
FROM contribution_backup;
```

Expected result:

| Table | Rows |
| -------- | ------ |
| contribution | Same |
| contribution_backup | Same |

---

# Restore from the Safety Copy

If records are lost, insert them back.

```sql
INSERT INTO contribution
    (developerId, workType, effort, workDate, periodId)
SELECT
    developerId,
    workType,
    effort,
    workDate,
    periodId
FROM contribution_backup;
```

---

# Remove the Temporary Backup

After confirming the restore is successful:

```sql
DROP TABLE contribution_backup;
```

---

# Backup Methods Comparison

| Method | Tool | Best Use |
| --------- | ------ | ---------- |
| Data Export | Workbench GUI | Beginners |
| Data Import | Workbench GUI | Restore backups |
| `mysqldump` | Terminal | Full database backup |
| `mysql` | Terminal | Restore backup files |
| `CREATE TABLE AS SELECT` | SQL | Temporary safety copy |

---

# Key Points

- Always create a backup before making major changes.
- `mysqldump` creates a portable `.sql` backup file.
- Workbench provides GUI-based backup through **Data Export** and restore through **Data Import**.
- `CREATE TABLE ... AS SELECT` is useful for temporary backups but is not a replacement for a real backup file.
- Verify backups using `COUNT(*)` before modifying or deleting original data.
