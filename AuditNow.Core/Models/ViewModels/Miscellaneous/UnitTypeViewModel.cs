namespace AuditNow.Core.Models.ViewModels.Miscellaneous;

public class UnitTypeViewModel
{
    public int UnitTypeID { get; set; }
    public string UnitType { get; set; } = string.Empty;
    public string SymbolForScreen { get; set; } = string.Empty;
    public bool Active { get; set; }
}
