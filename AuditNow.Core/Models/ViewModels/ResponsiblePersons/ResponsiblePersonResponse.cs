namespace AuditNow.Core.Models.ViewModels.ResponsiblePersons;

/// <summary>
/// Read model for displaying responsible person data
/// </summary>
public record ResponsiblePersonResponse
{
    public int ResponsiblePersonID { get; init; }
    public string ResponsiblePersonName { get; init; } = string.Empty;
    public string? Comments { get; init; }
    public DateTime LastUpdated { get; init; }
    public string UpdatedBy { get; init; } = string.Empty;
    public bool Active { get; init; }
    public Guid ReplID { get; init; }
}
