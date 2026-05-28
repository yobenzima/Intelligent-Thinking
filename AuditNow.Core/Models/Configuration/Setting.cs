using AuditNow.Core.Domain.Localization;

namespace AuditNow.Core.Domain.Models.Configuration;

/// <summary>
/// Represents a setting
/// </summary>
public partial class Setting : BaseEntity, ILocalizedEntity
{
    public Setting()
    {
    }

    /// <summary>
    /// Ctor
    /// </summary>
    /// <param name="name">Name</param>
    /// <param name="value">Value</param>
    /// <param name="branchId">Branch identifier</param>
    public Setting(string name, string value, int branchId = 0)
    {
        Name = name;
        Value = value;
        BranchId = branchId;
    }

    /// <summary>
    /// Gets or sets the name
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// Gets or sets the value
    /// </summary>
    public string? Value { get; set; }

    /// <summary>
    /// Gets or sets the branch for which this setting is valid. 0 is set when the setting is for all stores
    /// </summary>
    public int BranchId { get; set; }

    /// <summary>
    /// To string
    /// </summary>
    /// <returns>Result</returns>
    public override string? ToString()
    {
        return Name;
    }
}