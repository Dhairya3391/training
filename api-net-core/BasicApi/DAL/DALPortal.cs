// Module: portal DAL
// Purpose: MySQL persistence for users, contributions and reviews.
// Description: schema, seed and one parameterised statement per query/
//   command, using MySqlConnector directly. Categories keep their own DAL.
// Original Author: dhairya

using BasicApi.Helpers;
using BasicApi.Models.POCO;
using MySqlConnector;

namespace BasicApi.DAL;

/// <summary>
/// DAL calls for the minimal-API resources. One connection per call, every
/// value bound as a parameter, int auto-increment keys only.
/// </summary>
public sealed class DALPortal
{
    #region Private Fields

    private readonly string _connectionString;

    /// <summary>Demo users all share the same password; only the hash is stored.</summary>
    private static readonly (string Username, string DisplayName, EmployeeRole Role)[] SeedUsers =
    [
        ("jr", "Ajay", EmployeeRole.JuniorDeveloper),
        ("sr", "Sara", EmployeeRole.SeniorDeveloper),
        ("tl", "Tanvi", EmployeeRole.TeamLead),
        ("pl", "Priya", EmployeeRole.ProjectLead)
    ];

    #endregion

    #region Constructors

    /// <summary>Reads ConnectionStrings:Portal once, so a bad config fails at startup.</summary>
    public DALPortal(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("Portal")
            ?? throw new InvalidOperationException("ConnectionStrings:Portal is required.");
    }

    #endregion

    #region Public Methods

    /// <summary>
    /// Creates the users, contributions and reviews tables and seeds demo rows
    /// when each table is empty. Called once at startup.
    /// </summary>
    public async Task EnsureSchemaAsync(CancellationToken cancellationToken = default)
    {
        const string schema = """
            CREATE TABLE IF NOT EXISTS users (
                Id INT NOT NULL AUTO_INCREMENT PRIMARY KEY,
                Username VARCHAR(64) NOT NULL,
                DisplayName VARCHAR(128) NOT NULL,
                PasswordHash VARCHAR(256) NOT NULL,
                Role INT NOT NULL,
                UNIQUE KEY UX_users_Username (Username)
            ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

            CREATE TABLE IF NOT EXISTS contributions (
                Id INT NOT NULL AUTO_INCREMENT PRIMARY KEY,
                Developer VARCHAR(64) NOT NULL,
                ContributionType INT NOT NULL,
                Effort DECIMAL(5,2) NOT NULL,
                WorkDate DATE NOT NULL,
                Quarter VARCHAR(16) NOT NULL,
                EvidenceLink VARCHAR(512) NULL,
                KEY IX_contributions_Developer (Developer),
                KEY IX_contributions_Quarter (Quarter)
            ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

            CREATE TABLE IF NOT EXISTS reviews (
                Id INT NOT NULL AUTO_INCREMENT PRIMARY KEY,
                FromUser VARCHAR(64) NOT NULL,
                ToUser VARCHAR(64) NOT NULL,
                Direction INT NOT NULL,
                Rating INT NOT NULL,
                Comment VARCHAR(1000) NULL,
                ReviewPeriod VARCHAR(20) NOT NULL
            ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;
            """;

        await using var connection = new MySqlConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);

        await using (var schemaCommand = new MySqlCommand(schema, connection))
        {
            await schemaCommand.ExecuteNonQueryAsync(cancellationToken);
        }

        await SeedUsersAsync(connection, cancellationToken);
        await SeedContributionsAsync(connection, cancellationToken);
        await SeedReviewsAsync(connection, cancellationToken);
    }

    /// <summary>Finds a user by name. Returns the stored hash, never the plain password.</summary>
    public async Task<PortalUser?> FindUserAsync(string username, CancellationToken cancellationToken = default)
    {
        const string sql = """
            SELECT Id, Username, PasswordHash, DisplayName, Role
            FROM users
            WHERE Username = @username
            LIMIT 1;
            """;

        await using var connection = new MySqlConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);
        await using var command = new MySqlCommand(sql, connection);
        command.Parameters.AddWithValue("@username", username);

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        if (!await reader.ReadAsync(cancellationToken))
        {
            return null;
        }

        return new PortalUser(
            reader.GetInt32(0),
            reader.GetString(1),
            reader.GetString(2),
            reader.GetString(3),
            (EmployeeRole)reader.GetInt32(4));
    }

    /// <summary>Lists contributions, optionally filtered by developer and/or quarter.</summary>
    public async Task<List<Contribution>> GetContributionsAsync(
        string? developer,
        string? quarter,
        CancellationToken cancellationToken = default)
    {
        const string sql = """
            SELECT Id, Developer, ContributionType, Effort, WorkDate, Quarter, EvidenceLink
            FROM contributions
            WHERE (@developer IS NULL OR Developer = @developer)
              AND (@quarter IS NULL OR Quarter = @quarter)
            ORDER BY Id;
            """;

        var lstContribution = new List<Contribution>();

        await using var connection = new MySqlConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);
        await using var command = new MySqlCommand(sql, connection);
        command.Parameters.AddWithValue("@developer", (object?)developer ?? DBNull.Value);
        command.Parameters.AddWithValue("@quarter", (object?)quarter ?? DBNull.Value);

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            lstContribution.Add(new Contribution(
                reader.GetInt32(0),
                reader.GetString(1),
                (ContributionType)reader.GetInt32(2),
                reader.GetDecimal(3),
                reader.GetDateOnly(4),
                reader.GetString(5),
                reader.IsDBNull(6) ? null : reader.GetString(6)));
        }

        return lstContribution;
    }

    /// <summary>Finds one contribution by id.</summary>
    public async Task<Contribution?> FindContributionAsync(int id, CancellationToken cancellationToken = default)
    {
        const string sql = """
            SELECT Id, Developer, ContributionType, Effort, WorkDate, Quarter, EvidenceLink
            FROM contributions
            WHERE Id = @id;
            """;

        await using var connection = new MySqlConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);
        await using var command = new MySqlCommand(sql, connection);
        command.Parameters.AddWithValue("@id", id);

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        if (!await reader.ReadAsync(cancellationToken))
        {
            return null;
        }

        return new Contribution(
            reader.GetInt32(0),
            reader.GetString(1),
            (ContributionType)reader.GetInt32(2),
            reader.GetDecimal(3),
            reader.GetDateOnly(4),
            reader.GetString(5),
            reader.IsDBNull(6) ? null : reader.GetString(6));
    }

    /// <summary>Inserts a contribution and returns its auto-increment id.</summary>
    public async Task<int> InsertContributionAsync(Contribution objContribution, CancellationToken cancellationToken = default)
    {
        const string sql = """
            INSERT INTO contributions
                (Developer, ContributionType, Effort, WorkDate, Quarter, EvidenceLink)
            VALUES
                (@developer, @contributionType, @effort, @workDate, @quarter, @evidenceLink);
            SELECT LAST_INSERT_ID();
            """;

        await using var connection = new MySqlConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);
        await using var command = new MySqlCommand(sql, connection);
        command.Parameters.AddWithValue("@developer", objContribution.Developer);
        command.Parameters.AddWithValue("@contributionType", (int)objContribution.Type);
        command.Parameters.AddWithValue("@effort", objContribution.Effort);
        command.Parameters.AddWithValue("@workDate", objContribution.WorkDate);
        command.Parameters.AddWithValue("@quarter", objContribution.Quarter);
        command.Parameters.AddWithValue("@evidenceLink", (object?)objContribution.EvidenceLink ?? DBNull.Value);

        return Convert.ToInt32(await command.ExecuteScalarAsync(cancellationToken));
    }

    /// <summary>Deletes a contribution by id. False when no row matched.</summary>
    public async Task<bool> DeleteContributionAsync(int id, CancellationToken cancellationToken = default)
    {
        await using var connection = new MySqlConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);
        await using var command = new MySqlCommand("DELETE FROM contributions WHERE Id = @id;", connection);
        command.Parameters.AddWithValue("@id", id);

        return await command.ExecuteNonQueryAsync(cancellationToken) > 0;
    }

    /// <summary>Lists every review, oldest first.</summary>
    public async Task<List<Review>> GetReviewsAsync(CancellationToken cancellationToken = default)
    {
        const string sql = """
            SELECT Id, FromUser, ToUser, Direction, Rating, Comment, ReviewPeriod
            FROM reviews
            ORDER BY Id;
            """;

        var lstReview = new List<Review>();

        await using var connection = new MySqlConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);
        await using var command = new MySqlCommand(sql, connection);

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            lstReview.Add(new Review(
                reader.GetInt32(0),
                reader.GetString(1),
                reader.GetString(2),
                (ReviewDirection)reader.GetInt32(3),
                reader.GetInt32(4),
                reader.IsDBNull(5) ? null : reader.GetString(5),
                reader.GetString(6)));
        }

        return lstReview;
    }

    /// <summary>Inserts a review and returns its auto-increment id.</summary>
    public async Task<int> InsertReviewAsync(Review objReview, CancellationToken cancellationToken = default)
    {
        const string sql = """
            INSERT INTO reviews
                (FromUser, ToUser, Direction, Rating, Comment, ReviewPeriod)
            VALUES
                (@fromUser, @toUser, @direction, @rating, @comment, @reviewPeriod);
            SELECT LAST_INSERT_ID();
            """;

        await using var connection = new MySqlConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);
        await using var command = new MySqlCommand(sql, connection);
        command.Parameters.AddWithValue("@fromUser", objReview.FromUser);
        command.Parameters.AddWithValue("@toUser", objReview.ToUser);
        command.Parameters.AddWithValue("@direction", (int)objReview.Direction);
        command.Parameters.AddWithValue("@rating", objReview.Rating);
        command.Parameters.AddWithValue("@comment", (object?)objReview.Comment ?? DBNull.Value);
        command.Parameters.AddWithValue("@reviewPeriod", objReview.Period);

        return Convert.ToInt32(await command.ExecuteScalarAsync(cancellationToken));
    }

    #endregion

    #region Private Methods

    private async Task SeedUsersAsync(MySqlConnection connection, CancellationToken cancellationToken)
    {
        await using (var countCommand = new MySqlCommand("SELECT COUNT(*) FROM users;", connection))
        {
            if (Convert.ToInt32(await countCommand.ExecuteScalarAsync(cancellationToken)) > 0)
            {
                return;
            }
        }

        const string sql = """
            INSERT INTO users (Username, DisplayName, PasswordHash, Role)
            VALUES (@username, @displayName, @passwordHash, @role);
            """;

        foreach (var (username, displayName, role) in SeedUsers)
        {
            await using var command = new MySqlCommand(sql, connection);
            command.Parameters.AddWithValue("@username", username);
            command.Parameters.AddWithValue("@displayName", displayName);
            command.Parameters.AddWithValue("@passwordHash", PasswordHash.Compute("pass123"));
            command.Parameters.AddWithValue("@role", (int)role);
            await command.ExecuteNonQueryAsync(cancellationToken);
        }
    }

    private async Task SeedContributionsAsync(MySqlConnection connection, CancellationToken cancellationToken)
    {
        await using var countCommand = new MySqlCommand("SELECT COUNT(*) FROM contributions;", connection);
        if (Convert.ToInt32(await countCommand.ExecuteScalarAsync(cancellationToken)) > 0)
        {
            return;
        }

        const string sql = """
            INSERT INTO contributions
                (Developer, ContributionType, Effort, WorkDate, Quarter, EvidenceLink)
            VALUES
                ('ajay', 0, 2.50, '2026-05-12', 'Q1 FY27', 'https://example.com/evidence/1'),
                ('ajay', 2, 1.00, '2026-06-03', 'Q1 FY27', 'https://example.com/evidence/2');
            """;

        await using var command = new MySqlCommand(sql, connection);
        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    private async Task SeedReviewsAsync(MySqlConnection connection, CancellationToken cancellationToken)
    {
        await using var countCommand = new MySqlCommand("SELECT COUNT(*) FROM reviews;", connection);
        if (Convert.ToInt32(await countCommand.ExecuteScalarAsync(cancellationToken)) > 0)
        {
            return;
        }

        const string sql = """
            INSERT INTO reviews (FromUser, ToUser, Direction, Rating, Comment, ReviewPeriod)
            VALUES ('jr', 'sr', 0, 4, 'Sara helped me a lot with joins.', 'Q1 FY27');
            """;

        await using var command = new MySqlCommand(sql, connection);
        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    #endregion
}
