// Module: CategoryHelper
// Purpose: maps and validates category writes.
// Description: part of the appraisal portal API.
// Original Author: dhairya

using System.ComponentModel.DataAnnotations;
using BasicApi.DAL;
using BasicApi.Models.DTO;
using BasicApi.Models.POCO;

namespace BasicApi.Helpers;

/// <summary>Maps category requests and validates the persisted model.</summary>
public sealed class CategoryHelper(DALCategory db)
{

    /// <summary>
    /// ValidateBeforePresave: DTO-level rules. Runs before any POCO exists.
    /// </summary>
    /// <param name="objDto">Input from the controller, e.g. Name "Testing".</param>
    /// <returns>Error messages; empty means the DTO is valid.</returns>
    public List<string> ValidateBeforePresave(CategoryRequest objDto)
    {
        var results = new List<ValidationResult>();
        Validator.TryValidateObject(
            objDto,
            new ValidationContext(objDto),
            results,
            validateAllProperties: true);

        return results
            .Select(result => result.ErrorMessage ?? "Invalid category.")
            .ToList();
    }

    /// <summary>
    /// Presave: DTO to POCO. Trims text and stamps both UTC columns so the
    /// controller never sets timestamps.
    /// </summary>
    /// <param name="objDto">Validated DTO input.</param>
    /// <returns>A Category ready for ValidateBeforeSave.</returns>
    public Category Presave(CategoryRequest objDto)
    {
        var now = DateTime.UtcNow;

        return new Category
        {
            Id = objDto.Id,
            Name = objDto.Name.Trim(),
            Description = string.IsNullOrWhiteSpace(objDto.Description) ? null : objDto.Description.Trim(),
            DisplayOrder = objDto.DisplayOrder,
            IsActive = objDto.IsActive,
            CreatedOn = now,
            ModifiedOn = now
        };
    }

    /// <summary>
    /// ValidateBeforeSave: POCO-level rules. The unique-name check needs the
    /// database, so BALCategory runs it before this method is called.
    /// </summary>
    /// <param name="objCategory">Mapped POCO, e.g. Id 0 and Name "Testing".</param>
    /// <returns>Error messages; empty means the POCO is valid.</returns>
    public List<string> ValidateBeforeSave(Category objCategory)
    {
        var results = new List<ValidationResult>();
        Validator.TryValidateObject(
            objCategory,
            new ValidationContext(objCategory),
            results,
            validateAllProperties: true);

        return results
            .Select(result => result.ErrorMessage ?? "Invalid category.")
            .ToList();
    }

    /// <summary>
    /// Save: one method for insert and update. Id 0 inserts; a positive id
    /// updates. Returns the row id so the controller can build Location.
    /// </summary>
    public async Task<int> SaveAsync(Category objCategory, CancellationToken cancellationToken)
    {
        if (objCategory.Id == 0)
        {
            return await db.InsertAsync(objCategory, cancellationToken);
        }

        return await db.UpdateAsync(objCategory, cancellationToken) ? objCategory.Id : 0;
    }

    /// <summary>Delete: removes the row. Callers already checked that it exists.</summary>
    public Task<bool> DeleteAsync(int id, CancellationToken cancellationToken) =>
        db.DeleteAsync(id, cancellationToken);

}
