namespace AuditNow.Core.Models.ViewModels.NonConformanceTypes;

public record UpdateNonConformanceTypeRequest
{
    public int NonConformanceTypeID { get; init; }
    public string NonConformanceTypeName { get; init; } = string.Empty;
    public int? DefaultPercentageMarkDown { get; init; }
    public string NonConAbbreviation { get; init; } = string.Empty;
    public string? Description { get; init; }
    public bool? RequiresMarkDown { get; init; }
    public bool Active { get; init; }
}
