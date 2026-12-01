// Module: Data / PortalContext
// Purpose: Single OrmLite gateway so services never touch SQL.
// Description: Holds one lazily opened connection from the factory,
//   exposes typed CRUD per entity, raw SQL escapes, and a transaction
//   helper. Insert guards live here: contributions/reviews refuse locked
//   quarters, reviews also enforce 1-5. ResetSchema drops children first
//   (FK order) and recreates; EnsureSchema is the gentle variant.
// Original Author: dhairya
namespace AppraisalPortal.PortalDemo;

using ServiceStack.OrmLite;
using ServiceStack.Data;
using System.Data;

/// <summary>
/// DbContext-style wrapper over OrmLite. Overall tasks: own the connection,
//   map CRUD per table, guard locked quarters, run transactions.
/// </summary>
public class PortalContext : IDisposable
{
    #region Private Members

    /// <summary>Factory that opens connections. Example: OrmLiteConnectionFactory.</summary>
    private readonly IDbConnectionFactory _factory;

    /// <summary>
    /// Lazily opened handle, null until Db first touched. I keep one per
    /// context so RunInTransaction actually covers all calls.
    /// </summary>
    private IDbConnection? _db;

    #endregion

    #region Constructors

    /// <summary>
    /// Tasks: remember the factory; no connection yet (lazy).
    /// Called From: PortalFlow.Run, services setup.
    /// </summary>
    /// <param name="factory">Data type IDbConnectionFactory. Example: new OrmLiteConnectionFactory(cs, MySqlDialect.Provider).</param>
    public PortalContext(IDbConnectionFactory factory)
    {
        _factory = factory;
    }

    #endregion

    #region Public Properties

    /// <summary>
    /// Shared open connection. Opens on first use and reuses after.
    /// Why lazy: contexts are cheap to build, connections are not.
    /// </summary>
    public IDbConnection Db
    {
        get
        {
            if (_db == null)
            {
                _db = _factory.OpenDbConnection();
            }
            return _db;
        }
    }

    #endregion

    #region Public Methods

    /// <summary>
    /// Tasks: create missing tables, leave existing rows alone.
    /// Called From: setup paths that must not wipe demo data.
    /// </summary>
    public void EnsureSchema()
    {
        Db.CreateTableIfNotExists<PortalEmployee>();
        Db.CreateTableIfNotExists<PortalPeriod>();
        Db.CreateTableIfNotExists<PortalContribution>();
        Db.CreateTableIfNotExists<PortalReview>();
        Db.CreateTableIfNotExists<PortalUser>();
    }

    /// <summary>
    /// Tasks: wipe + recreate all five tables for a fresh demo run.
    /// Called From: PortalFlow.Run start.
    /// Process logic: child tables first (appUser, contribution, review),
    /// then parents (period, employee), satisfying FK drops.
    /// </summary>
    public void ResetSchema()
    {
        // Drop order matters: child tables first, parents last.
        Db.DropAndCreateTable<PortalUser>();
        Db.DropAndCreateTable<PortalContribution>();
        Db.DropAndCreateTable<PortalReview>();
        Db.DropAndCreateTable<PortalPeriod>();
        Db.DropAndCreateTable<PortalEmployee>();
    }

    /// <summary>
    /// Tasks: insert employee, stamp auto id back onto the object.
    /// Called From: PortalFlow.Seed / HireAndLogin.
    /// </summary>
    /// <param name="e">Data type PortalEmployee. Example: sneha under ajay.</param>
    /// <returns>Same object with Id filled. Example: Id = 7.</returns>
    public PortalEmployee InsertEmployee(PortalEmployee e)
    {
        long id = Db.Insert(e, selectIdentity: true);
        e.Id = (int)id;
        return e;
    }

    /// <summary>Tasks: fetch one employee by PK.</summary>
    /// <param name="id">Data type int. Example: 3.</param>
    /// <returns>Row or null when missing.</returns>
    public PortalEmployee? GetEmployee(int id)
    {
        return Db.SingleById<PortalEmployee>(id);
    }

    /// <summary>Tasks: all employees (small table, no paging here).</summary>
    /// <returns>Every row.</returns>
    public List<PortalEmployee> GetEmployees()
    {
        return Db.Select<PortalEmployee>();
    }

    /// <summary>Tasks: full-row employee update.</summary>
    /// <param name="e">Data type PortalEmployee with Id set.</param>
    public void UpdateEmployee(PortalEmployee e)
    {
        Db.Update(e);
    }

    /// <summary>Tasks: delete employee by id.</summary>
    /// <param name="id">Data type int.</param>
    public void DeleteEmployee(int id)
    {
        Db.DeleteById<PortalEmployee>(id);
    }

    /// <summary>
    /// Tasks: insert period, stamp id back.
    /// Called From: Seed (Q1) + NextQuarter (Q2).
    /// </summary>
    /// <param name="p">Data type PortalPeriod. Example: Q2 FY27 2026-07-01..09-30 open.</param>
    /// <returns>Same object with Id filled.</returns>
    public PortalPeriod InsertPeriod(PortalPeriod p)
    {
        long id = Db.Insert(p, selectIdentity: true);
        p.Id = (int)id;
        return p;
    }

    /// <summary>Tasks: fetch one period by PK.</summary>
    /// <param name="id">Data type int. Example: 1.</param>
    /// <returns>Row or null.</returns>
    public PortalPeriod? GetPeriod(int id)
    {
        return Db.SingleById<PortalPeriod>(id);
    }

    /// <summary>Tasks: all periods for date-range scans.</summary>
    /// <returns>Every row.</returns>
    public List<PortalPeriod> GetPeriods()
    {
        return Db.Select<PortalPeriod>();
    }

    /// <summary>Tasks: full-row period update (used by LockPeriod).</summary>
    /// <param name="p">Data type PortalPeriod with IsLocked flipped.</param>
    public void UpdatePeriod(PortalPeriod p)
    {
        Db.Update(p);
    }

    /// <summary>Tasks: delete period by id.</summary>
    /// <param name="id">Data type int.</param>
    public void DeletePeriod(int id)
    {
        Db.DeleteById<PortalPeriod>(id);
    }

    /// <summary>
    /// Tasks: insert contribution unless its quarter is locked/missing.
    /// Called From: ContributionService.CreateContribution.
    /// Process logic: period lookup first; locked or missing throws
    /// (service maps to Result.Fail). Then plain insert + id stamp.
    /// </summary>
    /// <param name="c">Data type PortalContribution. Example: sneha 3.0h Development.</param>
    /// <returns>Same object with Id filled.</returns>
    public PortalContribution InsertContribution(PortalContribution c)
    {
        var period = GetPeriod(c.PeriodId);
        if (period == null)
        {
            throw new EntityNotFoundException("quarter", c.PeriodId);
        }
        if (period.IsLocked)
        {
            throw new QuarterLockedException(period.QuarterLabel);
        }
        long id = Db.Insert(c, selectIdentity: true);
        c.Id = (int)id;
        return c;
    }

    /// <summary>Tasks: fetch one contribution by PK.</summary>
    /// <param name="id">Data type int.</param>
    /// <returns>Row or null.</returns>
    public PortalContribution? GetContribution(int id)
    {
        return Db.SingleById<PortalContribution>(id);
    }

    /// <summary>Tasks: every contribution (demo-scale scan).</summary>
    /// <returns>All rows.</returns>
    public List<PortalContribution> GetContributions()
    {
        return Db.Select<PortalContribution>();
    }

    /// <summary>Tasks: contributions in one quarter (report input).</summary>
    /// <param name="periodId">Data type int. Example: 1.</param>
    /// <returns>Matching rows.</returns>
    public List<PortalContribution> GetContributionsByPeriod(int periodId)
    {
        return Db.Select<PortalContribution>(c => c.PeriodId == periodId);
    }

    /// <summary>Tasks: contributions by one developer (ORM-lookup demo).</summary>
    /// <param name="developerId">Data type int. Example: ajay's id.</param>
    /// <returns>Matching rows.</returns>
    public List<PortalContribution> GetContributionsByDeveloper(int developerId)
    {
        return Db.Select<PortalContribution>(c => c.DeveloperId == developerId);
    }

    /// <summary>Tasks: full-row contribution update.</summary>
    /// <param name="c">Data type PortalContribution with Id set.</param>
    public void UpdateContribution(PortalContribution c)
    {
        Db.Update(c);
    }

    /// <summary>Tasks: delete contribution by id.</summary>
    /// <param name="id">Data type int.</param>
    public void DeleteContribution(int id)
    {
        Db.DeleteById<PortalContribution>(id);
    }

    /// <summary>
    /// Tasks: insert review with rating + lock guards.
    /// Called From: ReviewService.CreateReview.
    /// Process logic: 1) rating 1-5 else ValidationException;
    /// 2) missing/locked quarter throws; 3) insert + stamp.
    /// Example: sneha-&gt;ajay 5 stars Upward in Q1.
    /// </summary>
    /// <param name="r">Data type PortalReview.</param>
    /// <returns>Same object with Id filled.</returns>
    public PortalReview InsertReview(PortalReview r)
    {
        if (r.Rating < 1 || r.Rating > 5)
        {
            throw new ValidationException("rating must be 1-5");
        }
        var period = GetPeriod(r.PeriodId);
        if (period == null)
        {
            throw new EntityNotFoundException("quarter", r.PeriodId);
        }
        if (period.IsLocked)
        {
            throw new QuarterLockedException(period.QuarterLabel);
        }
        long id = Db.Insert(r, selectIdentity: true);
        r.Id = (int)id;
        return r;
    }

    /// <summary>Tasks: fetch one review by PK.</summary>
    /// <param name="id">Data type int.</param>
    /// <returns>Row or null.</returns>
    public PortalReview? GetReview(int id)
    {
        return Db.SingleById<PortalReview>(id);
    }

    /// <summary>Tasks: every review.</summary>
    /// <returns>All rows.</returns>
    public List<PortalReview> GetReviews()
    {
        return Db.Select<PortalReview>();
    }

    /// <summary>Tasks: reviews in one quarter (report input).</summary>
    /// <param name="periodId">Data type int. Example: 1.</param>
    /// <returns>Matching rows.</returns>
    public List<PortalReview> GetReviewsByPeriod(int periodId)
    {
        return Db.Select<PortalReview>(r => r.PeriodId == periodId);
    }

    /// <summary>Tasks: reviews received by one person (any quarter filter is caller-side).</summary>
    /// <param name="toEmployeeId">Data type int. Example: ajay's id.</param>
    /// <returns>Matching rows.</returns>
    public List<PortalReview> GetReviewsForEmployee(int toEmployeeId)
    {
        return Db.Select<PortalReview>(r => r.ToEmployeeId == toEmployeeId);
    }

    /// <summary>Tasks: full-row review update.</summary>
    /// <param name="r">Data type PortalReview with Id set.</param>
    public void UpdateReview(PortalReview r)
    {
        Db.Update(r);
    }

    /// <summary>Tasks: delete review by id.</summary>
    /// <param name="id">Data type int.</param>
    public void DeleteReview(int id)
    {
        Db.DeleteById<PortalReview>(id);
    }

    /// <summary>Tasks: insert login row, stamp id.</summary>
    /// <param name="u">Data type PortalUser. Example: sneha / hash.</param>
    /// <returns>Same object with Id filled.</returns>
    public PortalUser InsertUser(PortalUser u)
    {
        long id = Db.Insert(u, selectIdentity: true);
        u.Id = (int)id;
        return u;
    }

    /// <summary>Tasks: fetch user by PK.</summary>
    /// <param name="id">Data type int.</param>
    /// <returns>Row or null.</returns>
    public PortalUser? GetUser(int id)
    {
        return Db.SingleById<PortalUser>(id);
    }

    /// <summary>Tasks: all users.</summary>
    /// <returns>Every row.</returns>
    public List<PortalUser> GetUsers()
    {
        return Db.Select<PortalUser>();
    }

    /// <summary>
    /// Tasks: login lookup by name (null = unknown user, not an error).
    /// Called From: PortalFlow.HireAndLogin check.
    /// </summary>
    /// <param name="username">Data type string. Example: "sneha".</param>
    /// <returns>Row or null.</returns>
    public PortalUser? GetUserByUsername(string username)
    {
        return Db.Single<PortalUser>(u => u.Username == username);
    }

    /// <summary>Tasks: full-row user update.</summary>
    /// <param name="u">Data type PortalUser with Id set.</param>
    public void UpdateUser(PortalUser u)
    {
        Db.Update(u);
    }

    /// <summary>Tasks: delete user by id.</summary>
    /// <param name="id">Data type int.</param>
    public void DeleteUser(int id)
    {
        Db.DeleteById<PortalUser>(id);
    }

    /// <summary>
    /// Tasks: ad-hoc SELECT returning string-keyed rows.
    /// Called From: PortalFlow.Leftovers raw report query.
    /// Process logic: raw SQL straight through; keys are column aliases.
    /// Example: "SELECT e.name AS developerName, ..." = dicts.
    /// </summary>
    /// <param name="sql">Data type string, full SELECT. Example: see Leftovers.</param>
    /// <returns>Row dicts.</returns>
    public List<Dictionary<string, object>> SqlList(string sql)
    {
        return Db.SqlList<Dictionary<string, object>>(sql);
    }

    /// <summary>Tasks: ad-hoc scalar (COUNT etc.).</summary>
    /// <typeparam name="T">Scalar type. Example: int, long.</typeparam>
    /// <param name="sql">Data type string.</param>
    /// <returns>Single value.</returns>
    public T SqlScalar<T>(string sql)
    {
        return Db.SqlScalar<T>(sql);
    }

    /// <summary>Tasks: ad-hoc DDL/DML, returns affected rows.</summary>
    /// <param name="sql">Data type string.</param>
    /// <returns>Affected count.</returns>
    public int ExecuteSql(string sql)
    {
        return Db.ExecuteSql(sql);
    }

    /// <summary>
    /// Tasks: run several context calls atomically.
    /// Called From: PortalFlow.Seed (all-or-nothing org + Q1).
    /// Process logic: open tx, run action on this same context/connection,
    /// commit; rollback + rethrow on any error.
    /// </summary>
    /// <param name="action">Data type Action-PortalContext, the batch. Example: seed lambda.</param>
    public void RunInTransaction(Action<PortalContext> action)
    {
        using (IDbTransaction tx = Db.OpenTransaction())
        {
            try
            {
                action(this);
                tx.Commit();
            }
            catch
            {
                tx.Rollback();
                throw;
            }
        }
    }

    /// <summary>Tasks: close the lazy connection so MySQL slots free up.</summary>
    public void Dispose()
    {
        if (_db != null)
        {
            _db.Dispose();
            _db = null;
        }
    }

    #endregion
}
