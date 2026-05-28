using System.ComponentModel.DataAnnotations;

namespace AuditNow.Core.Models;

public class Handheld
{
    [Key]
    public int HandheldID { get; set; }
    public string? HandheldName { get; set; } 
    public string? SQLUser { get; set; }
    public string? SQLPassword { get; set; }
    public byte[]? ConfigFile { get; set; }
    public DateTime? ConfigTimestamp { get; set; }
    public DateTime LastUpdated { get; set; }
    public string? UpdatedBy { get; set; }   
    public bool Active { get; set; }  
    public Guid ReplID { get; set; }
}
 