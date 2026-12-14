// Module: category POCO
// Purpose: the database-shaped category row used by the business layer.
// Description: OrmLite maps this class to the categories table; DALCategory
//   maps the same shape by hand with MySqlConnector.
// Original Author: dhairya

using System.ComponentModel.DataAnnotations;
using OrmAlias = ServiceStack.DataAnnotations.AliasAttribute;
using OrmAutoIncrement = ServiceStack.DataAnnotations.AutoIncrementAttribute;
using OrmPrimaryKey = ServiceStack.DataAnnotations.PrimaryKeyAttribute;

namespace BasicApi.Models.POCO;

/// <summary>
/// A contribution category (Development, Testing, CodeReview...). The POCO is
/// the save-side shape: validation and timestamps live here, not on the DTO.
/// </summary>
[OrmAlias("categories")]
public sealed class Category
{
    #region Public Properties

    /// <summary>Auto-increment primary key. Zero means "not saved yet".</summary>
    [OrmPrimaryKey, OrmAutoIncrement]
    public int Id { get; set; }

    /// <summary>Unique display name. Possible values: Development, Testing, CodeReview. Example: "Testing".</summary>
    [Required, StringLength(64, MinimumLength = 2)]
    public string Name { get; set; } = "";

    /// <summary>Optional note shown in the admin grid. Example: "Manual and regression testing".</summary>
    [StringLength(256)]
    public string? Description { get; set; }

    /// <summary>Grid order, lower first. Valid range: 0-999. Example: 20.</summary>
    [Range(0, 999)]
    public int DisplayOrder { get; set; }

    /// <summary>Inactive rows stay in the table but drop out of the active list. Example: true.</summary>
    public bool IsActive { get; set; } = true;

    /// <summary>UTC insert time. Set by Presave, never by the client.</summary>
    public DateTime CreatedOn { get; set; }

    /// <summary>UTC last-write time. Refreshed by Presave on every save.</summary>
    public DateTime ModifiedOn { get; set; }

    #endregion
}
