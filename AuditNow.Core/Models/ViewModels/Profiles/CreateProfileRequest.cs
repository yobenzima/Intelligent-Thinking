namespace AuditNow.Core.Models.ViewModels.Profiles;

public class CreateProfileRequest
{
    public string? ProfileName { get; set; }
    public string? ProfileComments { get; set; }
    public DateTime ProfileDate { get; set; }
    public string? UpdatedBy { get; set; }
}
