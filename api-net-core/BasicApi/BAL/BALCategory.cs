// Module: BALCategory
// Purpose: coordinates category validation and persistence.
// Description: part of the appraisal portal API.
// Original Author: dhairya

using BasicApi.DAL;
using BasicApi.Helpers;
using BasicApi.Models.DTO;
using BasicApi.Models.POCO;
using MySqlConnector;
using ServiceStack.Data;
using ServiceStack.OrmLite;

namespace BasicApi.BAL;

/// <summary>A BAL result: the response body plus the HTTP status the controller should use.</summary>
public sealed class CategoryResult
{
    public CategoryResult(Response response, int statusCode)
    {
        Response = response;
        StatusCode = statusCode;
    }

    public Response Response { get; init; }
    public int StatusCode { get; init; }
}

/// <summary>
/// Category rules. Nothing here knows about HTTP: it returns a Response and a
/// status code, and the controller turns that into ActionResult.
/// </summary>
public sealed class BALCategory(
    DALCategory db,
    CategoryHelper helper,
    IDbConnectionFactory ormLiteFactory)
{

    /// <summary>Lists categories for the grid. Uses DALCategory's explicit SQL.</summary>
    /// <param name="includeInactive">True also returns switched-off categories.</param>
    public async Task<CategoryResult> GetAllAsync(bool includeInactive, CancellationToken cancellationToken)
    {
        var lstCategory = await db.GetAllAsync(includeInactive, cancellationToken);
        return new CategoryResult(
            Response.Ok(lstCategory, $"{lstCategory.Count} categories."),
            StatusCodes.Status200OK);
    }

    /// <summary>Reads one category with OrmLite's SingleById.</summary>
    public async Task<CategoryResult> GetAsync(int id, CancellationToken cancellationToken)
    {
        var objCategory = await FindAsync(id, cancellationToken);
        return objCategory is null
            ? new CategoryResult(Response.Fail($"Category {id} was not found."), StatusCodes.Status404NotFound)
            : new CategoryResult(Response.Ok(objCategory, "Category found."), StatusCodes.Status200OK);
    }

    /// <summary>
    /// Validates, maps, checks uniqueness and persists a category.
    /// </summary>
    public async Task<CategoryResult> SaveAsync(CategoryRequest objDto, CancellationToken cancellationToken)
    {
        var errors = helper.ValidateBeforePresave(objDto);
        if (errors.Count > 0)
        {
            return new CategoryResult(
                Response.Fail("Validation failed.", errors),
                StatusCodes.Status400BadRequest);
        }

        var objCategory = helper.Presave(objDto);

        errors = helper.ValidateBeforeSave(objCategory);
        if (errors.Count > 0)
        {
            return new CategoryResult(
                Response.Fail("Validation failed.", errors),
                StatusCodes.Status400BadRequest);
        }

        var isUpdate = objCategory.Id > 0;
        var existing = isUpdate ? await FindAsync(objCategory.Id, cancellationToken) : null;
        if (isUpdate && existing is null)
        {
            return new CategoryResult(
                Response.Fail($"Category {objCategory.Id} was not found."),
                StatusCodes.Status404NotFound);
        }

        if (existing is not null)
        {
            objCategory.CreatedOn = existing.CreatedOn;
        }

        if (await NameExistsAsync(objCategory.Name, objCategory.Id, cancellationToken))
        {
            return new CategoryResult(
                Response.Fail($"Category name '{objCategory.Name}' already exists."),
                StatusCodes.Status409Conflict);
        }

        var savedId = 0;
        try
        {
            savedId = await helper.SaveAsync(objCategory, cancellationToken);
        }
        catch (MySqlException exception) when (exception.ErrorCode == MySqlErrorCode.DuplicateKeyEntry)
        {
            // The pre-check can lose a race with another request; the unique
            // index is the final guard and still maps to 409.
            return new CategoryResult(
                Response.Fail($"Category name '{objCategory.Name}' already exists."),
                StatusCodes.Status409Conflict);
        }

        if (savedId == 0 && isUpdate && await FindAsync(objCategory.Id, cancellationToken) is not null)
        {
            // MySQL reports zero changed rows when a PUT leaves the row unchanged.
            savedId = objCategory.Id;
        }

        if (savedId == 0)
        {
            return new CategoryResult(
                Response.Fail($"Category {objCategory.Id} was not saved."),
                StatusCodes.Status404NotFound);
        }

        objCategory.Id = savedId;
        return new CategoryResult(
            Response.Ok(objCategory, isUpdate ? "Category updated." : "Category created."),
            isUpdate ? StatusCodes.Status200OK : StatusCodes.Status201Created);
    }

    /// <summary>Deletes an existing category.</summary>
    public async Task<CategoryResult> DeleteAsync(int id, CancellationToken cancellationToken)
    {
        var objCategory = await FindAsync(id, cancellationToken);
        if (objCategory is null)
        {
            return new CategoryResult(
                Response.Fail($"Category {id} was not found."),
                StatusCodes.Status404NotFound);
        }

        if (!await helper.DeleteAsync(id, cancellationToken))
        {
            return new CategoryResult(
                Response.Fail($"Category {id} was not deleted."),
                StatusCodes.Status404NotFound);
        }

        return new CategoryResult(
            Response.Ok(null, "Category deleted."),
            StatusCodes.Status204NoContent);
    }

    private async Task<Category?> FindAsync(int id, CancellationToken cancellationToken)
    {
        using var dbConnection = await ormLiteFactory.OpenDbConnectionAsync(cancellationToken);
        return await dbConnection.SingleByIdAsync<Category>(id, cancellationToken);
    }

    private async Task<bool> NameExistsAsync(string name, int id, CancellationToken cancellationToken)
    {
        using var dbConnection = await ormLiteFactory.OpenDbConnectionAsync(cancellationToken);
        return await dbConnection.ExistsAsync<Category>(category => category.Name == name && category.Id != id, cancellationToken);
    }
}
