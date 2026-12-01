// Module: Data / MySqlContext
// Purpose: Hand-rolled ADO.NET context mirroring PortalContext's surface.
// Description: One shared MySqlConnection (lazy), one ambient _tx slot so
//   RunInTransaction covers every cmd() built inside. CRUD is explicit SQL
//   with AddWithValue params and reader mappers per entity. Unlike
//   PortalContext there is no lock guard here; callers enforce rules.
//   ResetSchema recreates the same five tables CrudDemo uses.
// Original Author: dhairya
namespace AppraisalPortal.PortalDemo;

using MySql.Data.MySqlClient;

/// <summary>
/// Raw-MySQL gateway. Overall tasks: own connection/tx, typed CRUD, mappers.
/// </summary>
public class MySqlContext : IDisposable
{
    #region Private Members

    /// <summary>Connection string stashed at ctor. Example: "Server=localhost;...".</summary>
    string _cs;

    /// <summary>Lazy shared connection; null until Conn touched.</summary>
    MySqlConnection? _conn;

    /// <summary>
    /// Ambient tx set only inside RunInTransaction. Null means autocommit.
    /// I attach it in cmd() so callers never pass tx around.
    /// </summary>
    MySqlTransaction? _tx;

    /// <summary>Flag: true after Dispose ran (double-dispose guard).</summary>
    bool _done;

    #endregion

    #region Constructors

    /// <summary>
    /// Tasks: stash the connection string; connect lazily.
    /// Called From: MySqlContextDemo.Run.
    /// </summary>
    /// <param name="connectionString">Data type string. Example: "Server=localhost;Database=appraisal_portal;Uid=root;Pwd=12345678;".</param>
    public MySqlContext(string connectionString)
    {
        _cs = connectionString;
    }

    #endregion

    #region Public Properties

    /// <summary>
    /// Shared open connection. Why shared: a tx only covers commands on
    /// its own connection, so one handle is what makes the batch atomic.
    /// </summary>
    public MySqlConnection Conn
    {
        get
        {
            if (_conn == null)
            {
                _conn = new MySqlConnection(_cs);
                _conn.Open();
            }
            return _conn;
        }
    }

    #endregion

    #region Private Methods

    /// <summary>
    /// Tasks: build a command on Conn carrying the ambient tx when present.
    /// Called From: every CRUD method below.
    /// </summary>
    /// <param name="sql">Data type string, parameterized SQL. Example: "SELECT ... WHERE id=@id".</param>
    /// <returns>Command ready for params + Execute.</returns>
    MySqlCommand cmd(string sql)
    {
        var c = new MySqlCommand(sql, Conn);
        if (_tx != null) c.Transaction = _tx;
        return c;
    }

    #endregion

    #region Public Methods

    /// <summary>
    /// Tasks: drop + recreate the five demo tables (FK-safe order).
    /// Called From: MySqlContextDemo start.
    /// Process logic: single multi-statement batch; children before parents
    /// on drop, parents first on create (FK references must exist).
    /// </summary>
    public void ResetSchema()
    {
        var sql = @"
            DROP TABLE IF EXISTS appUser;
            DROP TABLE IF EXISTS review;
            DROP TABLE IF EXISTS contribution;
            DROP TABLE IF EXISTS reviewPeriod;
            DROP TABLE IF EXISTS employee;

            CREATE TABLE employee (
                id INT AUTO_INCREMENT PRIMARY KEY,
                name VARCHAR(100) NOT NULL,
                email VARCHAR(100) NOT NULL UNIQUE,
                role ENUM('JrDeveloper','SrDeveloper','TeamLead','AssistantProjectLead','ProjectLead','ProjectArchitect') NOT NULL,
                managerId INT NULL,
                FOREIGN KEY (managerId) REFERENCES employee(id)
            );
            CREATE TABLE reviewPeriod (
                id INT AUTO_INCREMENT PRIMARY KEY,
                quarterLabel VARCHAR(20) NOT NULL,
                startDate DATE NOT NULL,
                endDate DATE NOT NULL,
                isLocked BOOLEAN NOT NULL DEFAULT FALSE
            );
            CREATE TABLE contribution (
                id INT AUTO_INCREMENT PRIMARY KEY,
                developerId INT NOT NULL,
                workType ENUM('Development','Testing','Documentation','Design','Other') NOT NULL,
                effort DECIMAL(5,2) NOT NULL DEFAULT 0,
                workDate DATE NOT NULL,
                evidenceLink VARCHAR(255) NULL,
                periodId INT NOT NULL,
                createdAt TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
                FOREIGN KEY (developerId) REFERENCES employee(id),
                FOREIGN KEY (periodId) REFERENCES reviewPeriod(id)
            );
            CREATE TABLE review (
                id INT AUTO_INCREMENT PRIMARY KEY,
                fromEmployeeId INT NOT NULL,
                toEmployeeId INT NOT NULL,
                direction ENUM('Upward','Downward','Peer') NOT NULL,
                comment TEXT NULL,
                rating TINYINT NOT NULL,
                periodId INT NOT NULL,
                createdAt TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
                FOREIGN KEY (fromEmployeeId) REFERENCES employee(id),
                FOREIGN KEY (toEmployeeId) REFERENCES employee(id),
                FOREIGN KEY (periodId) REFERENCES reviewPeriod(id)
            );
            CREATE TABLE appUser (
                id INT AUTO_INCREMENT PRIMARY KEY,
                employeeId INT NOT NULL,
                username VARCHAR(50) NOT NULL UNIQUE,
                passwordHash VARCHAR(255) NOT NULL,
                FOREIGN KEY (employeeId) REFERENCES employee(id)
            );";
        using var c = cmd(sql);
        c.ExecuteNonQuery();
    }

    /// <summary>
    /// Tasks: run a batch atomically; commit when all good else rollback.
    /// Called From: MySqlContextDemo seed block.
    /// Process logic: BeginTransaction on the shared Conn, publish as _tx
    /// so nested cmd() joins it, clear _tx in finally either way.
    /// </summary>
    /// <param name="work">Data type Action-MySqlContext, the batch. Example: 4 people + Q1 lambda.</param>
    public void RunInTransaction(Action<MySqlContext> work)
    {
        using var t = Conn.BeginTransaction();
        _tx = t;
        try
        {
            work(this);
            t.Commit();
        }
        catch
        {
            t.Rollback();
            throw;
        }
        finally
        {
            _tx = null;
        }
    }

    /// <summary>Tasks: close shared connection once; safe to call twice.</summary>
    public void Dispose()
    {
        if (_done) return;
        _done = true;
        if (_conn != null)
        {
            _conn.Dispose();
            _conn = null;
        }
    }

    /// <summary>
    /// Tasks: insert employee, stamp LastInsertedId back.
    /// </summary>
    /// <param name="e">Data type PortalEmployee. Null ManagerId = top lead. Example: hardd under dhairya.</param>
    /// <returns>New id (also set on e.Id).</returns>
    public int InsertEmployee(PortalEmployee e)
    {
        using var c = cmd("INSERT INTO employee (name, email, role, managerId) VALUES (@n, @e, @r, @m)");
        c.Parameters.AddWithValue("@n", e.Name);
        c.Parameters.AddWithValue("@e", e.Email);
        c.Parameters.AddWithValue("@r", e.Role);
        c.Parameters.AddWithValue("@m", (object?)e.ManagerId ?? DBNull.Value);
        c.ExecuteNonQuery();
        e.Id = (int)c.LastInsertedId;
        return e.Id;
    }

    /// <summary>Tasks: one employee by id; throws when missing.</summary>
    /// <param name="id">Data type int. Example: 3.</param>
    /// <returns>The row.</returns>
    public PortalEmployee GetEmployee(int id)
    {
        using var c = cmd("SELECT id, name, email, role, managerId FROM employee WHERE id = @id");
        c.Parameters.AddWithValue("@id", id);
        using var r = c.ExecuteReader();
        if (r.Read()) return MapEmployee(r);
        throw new Exception("employee not found");
    }

    /// <summary>Tasks: all employees in id order.</summary>
    /// <returns>Every row.</returns>
    public List<PortalEmployee> GetEmployees()
    {
        var out_ = new List<PortalEmployee>();
        using var c = cmd("SELECT id, name, email, role, managerId FROM employee ORDER BY id");
        using var r = c.ExecuteReader();
        // Purpose of loop: drain reader row-by-row into list.
        while (r.Read()) out_.Add(MapEmployee(r));
        return out_;
    }

    /// <summary>Tasks: full-row employee overwrite.</summary>
    /// <param name="e">Data type PortalEmployee with Id set. Example: sneha promoted to SrDeveloper.</param>
    public void UpdateEmployee(PortalEmployee e)
    {
        using var c = cmd("UPDATE employee SET name=@n, email=@e, role=@r, managerId=@m WHERE id=@id");
        c.Parameters.AddWithValue("@n", e.Name);
        c.Parameters.AddWithValue("@e", e.Email);
        c.Parameters.AddWithValue("@r", e.Role);
        c.Parameters.AddWithValue("@m", (object?)e.ManagerId ?? DBNull.Value);
        c.Parameters.AddWithValue("@id", e.Id);
        c.ExecuteNonQuery();
    }

    /// <summary>Tasks: delete employee by id.</summary>
    /// <param name="id">Data type int.</param>
    public void DeleteEmployee(int id)
    {
        using var c = cmd("DELETE FROM employee WHERE id=@id");
        c.Parameters.AddWithValue("@id", id);
        c.ExecuteNonQuery();
    }

    /// <summary>Tasks: headcount (demo prints).</summary>
    /// <returns>Row count. Example: 4 after seed.</returns>
    public int CountEmployees()
    {
        using var c = cmd("SELECT COUNT(id) FROM employee");
        return Convert.ToInt32(c.ExecuteScalar());
    }

    /// <summary>
    /// Tasks: insert quarter, stamp id back.
    /// </summary>
    /// <param name="p">Data type PortalPeriod. Example: Q1 FY27 open.</param>
    /// <returns>New id.</returns>
    public int InsertPeriod(PortalPeriod p)
    {
        using var c = cmd("INSERT INTO reviewPeriod (quarterLabel, startDate, endDate, isLocked) VALUES (@l, @s, @e, @k)");
        c.Parameters.AddWithValue("@l", p.QuarterLabel);
        c.Parameters.AddWithValue("@s", p.StartDate);
        c.Parameters.AddWithValue("@e", p.EndDate);
        c.Parameters.AddWithValue("@k", p.IsLocked);
        c.ExecuteNonQuery();
        p.Id = (int)c.LastInsertedId;
        return p.Id;
    }

    /// <summary>Tasks: one period by id; throws when missing.</summary>
    /// <param name="id">Data type int. Example: 1.</param>
    /// <returns>The row.</returns>
    public PortalPeriod GetPeriod(int id)
    {
        using var c = cmd("SELECT id, quarterLabel, startDate, endDate, isLocked FROM reviewPeriod WHERE id=@id");
        c.Parameters.AddWithValue("@id", id);
        using var r = c.ExecuteReader();
        if (r.Read()) return MapPeriod(r);
        throw new Exception("period not found");
    }

    /// <summary>Tasks: all periods in id order.</summary>
    /// <returns>Every row.</returns>
    public List<PortalPeriod> GetPeriods()
    {
        var out_ = new List<PortalPeriod>();
        using var c = cmd("SELECT id, quarterLabel, startDate, endDate, isLocked FROM reviewPeriod ORDER BY id");
        using var r = c.ExecuteReader();
        while (r.Read()) out_.Add(MapPeriod(r));
        return out_;
    }

    /// <summary>Tasks: full-row period overwrite.</summary>
    /// <param name="p">Data type PortalPeriod with Id set.</param>
    public void UpdatePeriod(PortalPeriod p)
    {
        using var c = cmd("UPDATE reviewPeriod SET quarterLabel=@l, startDate=@s, endDate=@e, isLocked=@k WHERE id=@id");
        c.Parameters.AddWithValue("@l", p.QuarterLabel);
        c.Parameters.AddWithValue("@s", p.StartDate);
        c.Parameters.AddWithValue("@e", p.EndDate);
        c.Parameters.AddWithValue("@k", p.IsLocked);
        c.Parameters.AddWithValue("@id", p.Id);
        c.ExecuteNonQuery();
    }

    /// <summary>Tasks: delete period by id.</summary>
    /// <param name="id">Data type int.</param>
    public void DeletePeriod(int id)
    {
        using var c = cmd("DELETE FROM reviewPeriod WHERE id=@id");
        c.Parameters.AddWithValue("@id", id);
        c.ExecuteNonQuery();
    }

    /// <summary>Tasks: insert contribution, stamp id.</summary>
    /// <param name="x">Data type PortalContribution. Example: ajay 4.5h Development.</param>
    /// <returns>New id.</returns>
    public int InsertContribution(PortalContribution x)
    {
        using var c = cmd("INSERT INTO contribution (developerId, workType, effort, workDate, evidenceLink, periodId) VALUES (@d, @w, @e, @dt, @link, @p)");
        c.Parameters.AddWithValue("@d", x.DeveloperId);
        c.Parameters.AddWithValue("@w", x.WorkType);
        c.Parameters.AddWithValue("@e", x.Effort);
        c.Parameters.AddWithValue("@dt", x.WorkDate);
        c.Parameters.AddWithValue("@link", (object?)x.EvidenceLink ?? DBNull.Value);
        c.Parameters.AddWithValue("@p", x.PeriodId);
        c.ExecuteNonQuery();
        x.Id = (int)c.LastInsertedId;
        return x.Id;
    }

    /// <summary>Tasks: one contribution by id; throws when missing.</summary>
    /// <param name="id">Data type int.</param>
    /// <returns>The row.</returns>
    public PortalContribution GetContribution(int id)
    {
        using var c = cmd("SELECT id, developerId, workType, effort, workDate, evidenceLink, periodId FROM contribution WHERE id=@id");
        c.Parameters.AddWithValue("@id", id);
        using var r = c.ExecuteReader();
        if (r.Read()) return MapContribution(r);
        throw new Exception("contribution not found");
    }

    /// <summary>Tasks: all contributions in id order.</summary>
    /// <returns>Every row.</returns>
    public List<PortalContribution> GetContributions()
    {
        var out_ = new List<PortalContribution>();
        using var c = cmd("SELECT id, developerId, workType, effort, workDate, evidenceLink, periodId FROM contribution ORDER BY id");
        using var r = c.ExecuteReader();
        while (r.Read()) out_.Add(MapContribution(r));
        return out_;
    }

    /// <summary>Tasks: full-row contribution overwrite.</summary>
    /// <param name="x">Data type PortalContribution with Id set. Example: effort fixed 2.0 to 2.5.</param>
    public void UpdateContribution(PortalContribution x)
    {
        using var c = cmd("UPDATE contribution SET developerId=@d, workType=@w, effort=@e, workDate=@dt, evidenceLink=@link, periodId=@p WHERE id=@id");
        c.Parameters.AddWithValue("@d", x.DeveloperId);
        c.Parameters.AddWithValue("@w", x.WorkType);
        c.Parameters.AddWithValue("@e", x.Effort);
        c.Parameters.AddWithValue("@dt", x.WorkDate);
        c.Parameters.AddWithValue("@link", (object?)x.EvidenceLink ?? DBNull.Value);
        c.Parameters.AddWithValue("@p", x.PeriodId);
        c.Parameters.AddWithValue("@id", x.Id);
        c.ExecuteNonQuery();
    }

    /// <summary>Tasks: delete contribution by id.</summary>
    /// <param name="id">Data type int.</param>
    public void DeleteContribution(int id)
    {
        using var c = cmd("DELETE FROM contribution WHERE id=@id");
        c.Parameters.AddWithValue("@id", id);
        c.ExecuteNonQuery();
    }

    /// <summary>Tasks: insert review, stamp id.</summary>
    /// <param name="r">Data type PortalReview. Example: khushi-&gt;ajay Upward 4 stars.</param>
    /// <returns>New id.</returns>
    public int InsertReview(PortalReview r)
    {
        using var c = cmd("INSERT INTO review (fromEmployeeId, toEmployeeId, direction, comment, rating, periodId) VALUES (@f, @t, @d, @c, @r, @p)");
        c.Parameters.AddWithValue("@f", r.FromEmployeeId);
        c.Parameters.AddWithValue("@t", r.ToEmployeeId);
        c.Parameters.AddWithValue("@d", r.Direction);
        c.Parameters.AddWithValue("@c", (object?)r.Comment ?? DBNull.Value);
        c.Parameters.AddWithValue("@r", r.Rating);
        c.Parameters.AddWithValue("@p", r.PeriodId);
        c.ExecuteNonQuery();
        r.Id = (int)c.LastInsertedId;
        return r.Id;
    }

    /// <summary>Tasks: one review by id; throws when missing.</summary>
    /// <param name="id">Data type int.</param>
    /// <returns>The row.</returns>
    public PortalReview GetReview(int id)
    {
        using var c = cmd("SELECT id, fromEmployeeId, toEmployeeId, direction, comment, rating, periodId FROM review WHERE id=@id");
        c.Parameters.AddWithValue("@id", id);
        using var r = c.ExecuteReader();
        if (r.Read()) return MapReview(r);
        throw new Exception("review not found");
    }

    /// <summary>Tasks: all reviews in id order.</summary>
    /// <returns>Every row.</returns>
    public List<PortalReview> GetReviews()
    {
        var out_ = new List<PortalReview>();
        using var c = cmd("SELECT id, fromEmployeeId, toEmployeeId, direction, comment, rating, periodId FROM review ORDER BY id");
        using var r = c.ExecuteReader();
        while (r.Read()) out_.Add(MapReview(r));
        return out_;
    }

    /// <summary>Tasks: full-row review overwrite.</summary>
    /// <param name="r">Data type PortalReview with Id set. Example: rating bumped 4 to 5.</param>
    public void UpdateReview(PortalReview r)
    {
        using var c = cmd("UPDATE review SET fromEmployeeId=@f, toEmployeeId=@t, direction=@d, comment=@c, rating=@r, periodId=@p WHERE id=@id");
        c.Parameters.AddWithValue("@f", r.FromEmployeeId);
        c.Parameters.AddWithValue("@t", r.ToEmployeeId);
        c.Parameters.AddWithValue("@d", r.Direction);
        c.Parameters.AddWithValue("@c", (object?)r.Comment ?? DBNull.Value);
        c.Parameters.AddWithValue("@r", r.Rating);
        c.Parameters.AddWithValue("@p", r.PeriodId);
        c.Parameters.AddWithValue("@id", r.Id);
        c.ExecuteNonQuery();
    }

    /// <summary>Tasks: delete review by id.</summary>
    /// <param name="id">Data type int.</param>
    public void DeleteReview(int id)
    {
        using var c = cmd("DELETE FROM review WHERE id=@id");
        c.Parameters.AddWithValue("@id", id);
        c.ExecuteNonQuery();
    }

    /// <summary>Tasks: insert login row, stamp id.</summary>
    /// <param name="u">Data type PortalUser. Example: ajay / salt:hash.</param>
    /// <returns>New id.</returns>
    public int InsertUser(PortalUser u)
    {
        using var c = cmd("INSERT INTO appUser (employeeId, username, passwordHash) VALUES (@e, @u, @h)");
        c.Parameters.AddWithValue("@e", u.EmployeeId);
        c.Parameters.AddWithValue("@u", u.Username);
        c.Parameters.AddWithValue("@h", u.PasswordHash);
        c.ExecuteNonQuery();
        u.Id = (int)c.LastInsertedId;
        return u.Id;
    }

    /// <summary>Tasks: one user by id; throws when missing.</summary>
    /// <param name="id">Data type int.</param>
    /// <returns>The row.</returns>
    public PortalUser GetUser(int id)
    {
        using var c = cmd("SELECT id, employeeId, username, passwordHash FROM appUser WHERE id=@id");
        c.Parameters.AddWithValue("@id", id);
        using var r = c.ExecuteReader();
        if (r.Read()) return MapUser(r);
        throw new Exception("user not found");
    }

    /// <summary>
    /// Tasks: login lookup; null when unknown (not an error).
    /// Called From: password-verify prints.
    /// </summary>
    /// <param name="username">Data type string. Example: "ajay".</param>
    /// <returns>Row or null.</returns>
    public PortalUser? GetUserByUsername(string username)
    {
        using var c = cmd("SELECT id, employeeId, username, passwordHash FROM appUser WHERE username=@u");
        c.Parameters.AddWithValue("@u", username);
        using var r = c.ExecuteReader();
        if (r.Read()) return MapUser(r);
        return null;
    }

    /// <summary>Tasks: full-row user overwrite.</summary>
    /// <param name="u">Data type PortalUser with Id set.</param>
    public void UpdateUser(PortalUser u)
    {
        using var c = cmd("UPDATE appUser SET employeeId=@e, username=@u, passwordHash=@h WHERE id=@id");
        c.Parameters.AddWithValue("@e", u.EmployeeId);
        c.Parameters.AddWithValue("@u", u.Username);
        c.Parameters.AddWithValue("@h", u.PasswordHash);
        c.Parameters.AddWithValue("@id", u.Id);
        c.ExecuteNonQuery();
    }

    /// <summary>Tasks: delete user by id.</summary>
    /// <param name="id">Data type int.</param>
    public void DeleteUser(int id)
    {
        using var c = cmd("DELETE FROM appUser WHERE id=@id");
        c.Parameters.AddWithValue("@id", id);
        c.ExecuteNonQuery();
    }

    /// <summary>
    /// Tasks: map current reader row to employee (ordinal-based).
    /// Column order must match the SELECT above: id, name, email, role,
    /// managerId (nullable). Example: (3, ajay, ajay@mail.com, SrDeveloper, 2).
    /// </summary>
    /// <param name="r">Data type MySqlDataReader positioned on a row.</param>
    /// <returns>Mapped employee.</returns>
    static PortalEmployee MapEmployee(MySqlDataReader r) => new()
    {
        Id = r.GetInt32(0),
        Name = r.GetString(1),
        Email = r.GetString(2),
        Role = r.GetString(3),
        ManagerId = r.IsDBNull(4) ? null : r.GetInt32(4),
    };

    /// <summary>
    /// Tasks: map row to period. Order: id, quarterLabel, startDate,
    /// endDate, isLocked. Example: (1, Q1 FY27, 2026-04-01, 2026-06-30, false).
    /// </summary>
    /// <param name="r">Data type MySqlDataReader.</param>
    /// <returns>Mapped period.</returns>
    static PortalPeriod MapPeriod(MySqlDataReader r) => new()
    {
        Id = r.GetInt32(0),
        QuarterLabel = r.GetString(1),
        StartDate = r.GetDateTime(2),
        EndDate = r.GetDateTime(3),
        IsLocked = r.GetBoolean(4),
    };

    /// <summary>
    /// Tasks: map row to contribution. Order: id, developerId, workType,
    /// effort, workDate, evidenceLink (nullable), periodId.
    /// </summary>
    /// <param name="r">Data type MySqlDataReader.</param>
    /// <returns>Mapped contribution.</returns>
    static PortalContribution MapContribution(MySqlDataReader r) => new()
    {
        Id = r.GetInt32(0),
        DeveloperId = r.GetInt32(1),
        WorkType = r.GetString(2),
        Effort = r.GetDecimal(3),
        WorkDate = r.GetDateTime(4),
        EvidenceLink = r.IsDBNull(5) ? null : r.GetString(5),
        PeriodId = r.GetInt32(6),
    };

    /// <summary>
    /// Tasks: map row to review. Order: id, from, to, direction,
    /// comment (nullable), rating, periodId.
    /// </summary>
    /// <param name="r">Data type MySqlDataReader.</param>
    /// <returns>Mapped review.</returns>
    static PortalReview MapReview(MySqlDataReader r) => new()
    {
        Id = r.GetInt32(0),
        FromEmployeeId = r.GetInt32(1),
        ToEmployeeId = r.GetInt32(2),
        Direction = r.GetString(3),
        Comment = r.IsDBNull(4) ? null : r.GetString(4),
        Rating = r.GetInt32(5),
        PeriodId = r.GetInt32(6),
    };

    /// <summary>
    /// Tasks: map row to user. Order: id, employeeId, username, passwordHash.
    /// </summary>
    /// <param name="r">Data type MySqlDataReader.</param>
    /// <returns>Mapped user.</returns>
    static PortalUser MapUser(MySqlDataReader r) => new()
    {
        Id = r.GetInt32(0),
        EmployeeId = r.GetInt32(1),
        Username = r.GetString(2),
        PasswordHash = r.GetString(3),
    };

    #endregion
}
