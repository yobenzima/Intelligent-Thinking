using System;
using System.ComponentModel.DataAnnotations;

namespace AuditNow.Core.Models.ViewModels;

public class IncidentTypeViewModel
{
    [Key]
    public int IncidentTypeID { get; set; }
    public string? IncidentTypeName { get; set; }
    public string? Description { get; set; }
    public bool ManageNowIncidentSource { get; set; }
    public DateTime LastUpdated { get; set; }
    public string? UpdatedBy { get; set; }
    public bool Active { get; set; }
}