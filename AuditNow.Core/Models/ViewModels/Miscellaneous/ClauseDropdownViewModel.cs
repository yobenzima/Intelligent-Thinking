namespace AuditNow.Core.Models.ViewModels.Miscellaneous;

public class ClauseDropdownViewModel
{
    public int ClauseID { get; set; }
    public string? ClauseNumber { get; set; }
    public string? ClauseTitle { get; set; }
    public string Clause { get; set; } = string.Empty;
    public bool Active { get; set; }
}
