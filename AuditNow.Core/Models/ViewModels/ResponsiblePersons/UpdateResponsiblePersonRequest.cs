namespace AuditNow.Core.Models.ViewModels.ResponsiblePersons;

/// <summary>
/// Command model for updating an existing responsible person
/// </summary>
public record UpdateResponsiblePersonRequest
{
    public int ResponsiblePersonID { get; init; }
    public string ResponsiblePersonName { get; init; } = string.Empty;
    public string? Comments { get; init; }
    public bool Active { get; init; }
    // LastUpdated, UpdatedBy, ReplID are set by the system
}
