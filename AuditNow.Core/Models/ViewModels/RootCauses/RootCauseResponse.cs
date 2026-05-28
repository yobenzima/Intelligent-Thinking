namespace AuditNow.Core.Models.ViewModels.RootCauses;

/// <summary>
/// Read model for displaying root cause data
/// </summary>
public record RootCauseResponse
{
    public int RootCauseID { get; init; }
    public string RootCauseName { get; init; } = string.Empty;
    public string? Description { get; init; }
    public DateTime LastUpdated { get; init; }
    public string UpdatedBy { get; init; } = string.Empty;
    public bool Active { get; init; }
}
