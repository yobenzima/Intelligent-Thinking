using System;
using System.Collections.Generic;
using System.Text;

namespace AuditNow.Core.Models.ViewModels.ReportProfiles;

public class UpdateReportProfileRequest
{
    public int ReportProfileID { get; set; }
    public string? ReportProfileName { get; set; }
    public string? Description { get; set; }
    public DateTime LastUpdated { get; set; }
    public string? UpdatedBy { get; set; }
    public bool Active { get; set; }
}
