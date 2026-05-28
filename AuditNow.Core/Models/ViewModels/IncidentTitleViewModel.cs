using System;
using System.ComponentModel.DataAnnotations;

namespace AuditNow.Core.Models.ViewModels;

public class IncidentTitleViewModel
{
    [Key]
    public int IncidentTitleID { get; set; }
    public string? IncidentTitleName { get; set; }
    public string? Description { get; set; }
    public bool? IsOther { get; set; }
    public bool? IsiThNkActionIncident { get; set; }
    public DateTime LastUpdated { get; set; }
    public string? UpdatedBy { get; set; }
    public bool Active { get; set; }
}