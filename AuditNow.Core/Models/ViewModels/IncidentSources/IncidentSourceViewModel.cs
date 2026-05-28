using System;
using System.ComponentModel.DataAnnotations;

namespace AuditNow.Core.Models.ViewModels.IncidentSources;

public class IncidentSourceViewModel
{
    [Key]
    public int IncidentSourceID { get; set; }
    public bool? ManageNowIncidentSource { get; set; }
    public string? IncidentSourceName { get; set; }
    public string? Comments { get; set; }
    public string? UpdatedBy { get; set; }
    public DateTime LastUpdated { get; set; }
    public bool Active { get; set; }
}