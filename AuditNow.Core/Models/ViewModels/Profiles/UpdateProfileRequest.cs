using System;
using System.Collections.Generic;
using System.Text;

namespace AuditNow.Core.Models.ViewModels.Profiles;

public class UpdateProfileRequest
{
    public int ProfileID { get; set; }
    public string? ProfileName { get; set; }
    public string? ProfileComments { get; set; }
    public DateTime ProfileDate { get; set; }
    public string? UpdatedBy { get; set; }
}
