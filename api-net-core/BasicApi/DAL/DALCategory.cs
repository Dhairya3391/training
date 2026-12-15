// Module: DALCategory
// Purpose: persists categories in MySQL.
// Description: part of the appraisal portal API.
// Original Author: dhairya

using BasicApi.Models.POCO;
using MySqlConnector;

namespace BasicApi.DAL;

/// <summary>
/// DAL calls for categories. One method per query, one connection per call,
/// every value bound as a parameter.
/// </summary>
public sealed class DALCategory
{

    private readonly string _connectionString;

    /// <summary>
    /// Reads ConnectionStrings:Portal once. A missing connection string fails
    /// at startup instead of inside the first request.
    /// </summary>
    public DALCategory(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("Portal")
            ?? throw new InvalidOperationException("ConnectionStrings:Portal is required.");
    }

    /// <summary>
    /// Creates the tables required by the category feature.
    /// </summary>
    public async Task EnsureSchemaAsync(CancellationToken cancellationToken = default)
    {
        const string schema = """
            CREATE TABLE IF NOT EXISTS categories (
                Id INT NOT NULL AUTO_INCREMENT PRIMARY KEY,
                Name VARCHAR(64) NOT NULL,
                Description VARCHAR(256) NULL,
                DisplayOrder INT NOT NULL DEFAULT 0,
                IsActive TINYINT(1) NOT NULL DEFAULT 1,
                CreatedOn DATETIME(6) NOT NULL,
                ModifiedOn DATETIME(6) NOT NULL,
                UNIQUE KEY UX_categories_Name (Name)
            ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;
            """;

        await using var connection = new MySqlConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);

        await using (var schemaCommand = new MySqlCommand(schema, connection))
        {
            await schemaCommand.ExecuteNonQueryAsync(cancellationToken);
        }

    }

    public async Task SeedDemoDataAsync(CancellationToken cancellationToken = default)
    {
        const string sql = """
            INSERT INTO categories (Name, Description, DisplayOrder, IsActive, CreatedOn, ModifiedOn) VALUES
                ('Development', 'Feature and bug-fix work', 10, 1, UTC_TIMESTAMP(6), UTC_TIMESTAMP(6)),
                ('Testing', 'Manual and regression testing', 20, 1, UTC_TIMESTAMP(6), UTC_TIMESTAMP(6)),
                ('CodeReview', 'Peer review of changes', 30, 1, UTC_TIMESTAMP(6), UTC_TIMESTAMP(6)),
                ('Documentation', 'Notes and guides', 40, 1, UTC_TIMESTAMP(6), UTC_TIMESTAMP(6))
            ON DUPLICATE KEY UPDATE Id = Id;
            """;
        await using var connection = new MySqlConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);
        await using var command = new MySqlCommand(sql, connection);
        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    /// <summary>
    /// Lists categories ordered for the grid. Inactive rows are optional so
    /// the admin screen can still show what was switched off.
    /// </summary>
    /// <param name="includeInactive">True returns active + inactive; false only active.</param>
    public async Task<List<Category>> GetAllAsync(bool includeInactive, CancellationToken cancellationToken = default)
    {
        const string sql = """
            SELECT Id, Name, Description, DisplayOrder, IsActive, CreatedOn, ModifiedOn
            FROM categories
            WHERE (@includeInactive = 1 OR IsActive = 1)
            ORDER BY DisplayOrder, Name;
            """;

        var lstCategory = new List<Category>();

        await using var connection = new MySqlConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);
        await using var command = new MySqlCommand(sql, connection);
        command.Parameters.AddWithValue("@includeInactive", includeInactive);

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            lstCategory.Add(new Category
            {
                Id = reader.GetInt32(0),
                Name = reader.GetString(1),
                Description = reader.IsDBNull(2) ? null : reader.GetString(2),
                DisplayOrder = reader.GetInt32(3),
                IsActive = reader.GetBoolean(4),
                CreatedOn = reader.GetDateTime(5),
                ModifiedOn = reader.GetDateTime(6)
            });
        }

        return lstCategory;
    }

    /// <summary>Inserts a new category and returns its auto-increment id.</summary>
    public async Task<int> InsertAsync(Category objCategory, CancellationToken cancellationToken = default)
    {
        const string sql = """
            INSERT INTO categories (Name, Description, DisplayOrder, IsActive, CreatedOn, ModifiedOn)
            VALUES (@name, @description, @displayOrder, @isActive, @createdOn, @modifiedOn);
            SELECT LAST_INSERT_ID();
            """;

        await using var connection = new MySqlConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);
        await using var command = new MySqlCommand(sql, connection);
        AddWriteParameters(command, objCategory);

        return Convert.ToInt32(await command.ExecuteScalarAsync(cancellationToken));
    }

    /// <summary>Updates a category by id. Returns false when no row matched.</summary>
    public async Task<bool> UpdateAsync(Category objCategory, CancellationToken cancellationToken = default)
    {
        const string sql = """
            UPDATE categories
            SET Name = @name,
                Description = @description,
                DisplayOrder = @displayOrder,
                IsActive = @isActive,
                ModifiedOn = @modifiedOn
            WHERE Id = @id;
            """;

        await using var connection = new MySqlConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);
        await using var command = new MySqlCommand(sql, connection);
        AddWriteParameters(command, objCategory);
        command.Parameters.AddWithValue("@id", objCategory.Id);

        return await command.ExecuteNonQueryAsync(cancellationToken) > 0;
    }

    /// <summary>Deletes a category by id. Returns false when no row matched.</summary>
    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        await using var connection = new MySqlConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);
        await using var command = new MySqlCommand("DELETE FROM categories WHERE Id = @id;", connection);
        command.Parameters.AddWithValue("@id", id);

        return await command.ExecuteNonQueryAsync(cancellationToken) > 0;
    }

    private static void AddWriteParameters(MySqlCommand command, Category objCategory)
    {
        command.Parameters.AddWithValue("@name", objCategory.Name);
        command.Parameters.AddWithValue("@description", (object?)objCategory.Description ?? DBNull.Value);
        command.Parameters.AddWithValue("@displayOrder", objCategory.DisplayOrder);
        command.Parameters.AddWithValue("@isActive", objCategory.IsActive);
        command.Parameters.AddWithValue("@createdOn", objCategory.CreatedOn);
        command.Parameters.AddWithValue("@modifiedOn", objCategory.ModifiedOn);
    }
}
