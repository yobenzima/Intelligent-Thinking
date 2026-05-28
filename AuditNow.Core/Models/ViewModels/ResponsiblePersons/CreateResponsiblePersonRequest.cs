namespace AuditNow.Core.Models.ViewModels.ResponsiblePersons;

/// <summary>
/// Command model for creating a new responsible person
/// </summary>
public record CreateResponsiblePersonRequest
{
    public string ResponsiblePersonName { get; init; } = string.Empty;
    public string? Comments { get; init; }
    // Active defaults to true (set in service/controller)
    // ResponsiblePersonID, LastUpdated, UpdatedBy, ReplID are set by the system
}
