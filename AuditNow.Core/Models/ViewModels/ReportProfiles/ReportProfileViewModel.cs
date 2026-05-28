using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace AuditNow.Core.Models.ViewModels.ReportProfiles;

public class ReportProfileViewModel
{
    public int ReportProfileID { get; set; }
    public string? ReportProfileName { get; set; }
    public string? Description { get; set; }
    public DateTime LastUpdated { get; set; }
    public string? UpdatedBy { get; set; }
    public bool Active { get; set; }
}
