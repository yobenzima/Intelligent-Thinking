using System;
using System.Collections.Generic;
using System.Text;

namespace AuditNow.Core.Models.ViewModels.UserProfiles;

public class UpdateUserProfileRequest
{
    public int UserProfileID { get; set; }
    public string? UserProfile { get; set; }
    public string? Description { get; set; }
    public DateTime LastUpdated { get; set; }
    public string? UpdatedBy { get; set; }
    public bool Active { get; set; }
}
