using System;
using System.ComponentModel.DataAnnotations;

namespace AuditNow.Core.Models.ViewModels.HandheldProfiles;

public class HandheldProfileViewModel
{
    [Key]
    public int HandheldProfileID { get; set; }
    public string? HandheldProfileName { get; set; }
    public string? Description { get; set; }
    public DateTime LastUpdated { get; set; }
    public string? UpdatedBy { get; set; }
    public bool Active { get; set; }
}