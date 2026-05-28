namespace AuditNow.Core.Models.ViewModels.NonConformanceTypes;

public record CreateNonConformanceTypeRequest
{
    public string NonConformanceTypeName { get; init; } = string.Empty;
    public int? DefaultPercentageMarkDown { get; init; }
    public string NonConAbbreviation { get; init; } = string.Empty;
    public string? Description { get; init; }
    public bool? RequiresMarkDown { get; init; }
}
