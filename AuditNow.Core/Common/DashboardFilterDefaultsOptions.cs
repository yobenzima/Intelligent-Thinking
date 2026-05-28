namespace AuditNow.Core.Common;

/// <summary>
/// Settings that provide default values for dashboard filters.
/// </summary>
public sealed class DashboardFilterDefaultsOptions
{
    /// <summary>
    /// Default number of days to look back when no from-date is supplied.
    /// </summary>
    public int NumberOfAuditDays { get; set; }
    /// <summary>
    /// Default maximum number of records to return when no limit is specified.
    /// </summary>
    public int MaxRecords { get; set; }
}
