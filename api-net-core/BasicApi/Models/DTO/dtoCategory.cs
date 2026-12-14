// Module: category DTO
// Purpose: the request shape the category endpoints accept.
// Description: no Id on create, no timestamps, no database attributes. The
//   DTO is validated before Presave turns it into a Category POCO.
// Original Author: dhairya

using System.ComponentModel.DataAnnotations;

namespace BasicApi.Models.DTO;

/// <summary>
/// Category create/update payload. Data annotations cover the cheap rules;
/// the database rules (unique name, existing row) live in BALCategory.
/// </summary>
public sealed class dtoCategory
{
    #region Public Properties

    /// <summary>Zero or omitted = create; an existing id = update. Example: 2.</summary>
    public int Id { get; set; }

    /// <summary>Unique name. Required, 2-64 characters. Example: "Testing".</summary>
    [Required, StringLength(64, MinimumLength = 2)]
    public string Name { get; init; } = "";

    /// <summary>Optional description. Maximum 256 characters.</summary>
    [StringLength(256)]
    public string? Description { get; init; }

    /// <summary>Grid order. Valid range: 0-999. Example: 20.</summary>
    [Range(0, 999)]
    public int DisplayOrder { get; init; }

    /// <summary>Whether the category appears in the active list. Example: true.</summary>
    public bool IsActive { get; init; } = true;

    #endregion
}
