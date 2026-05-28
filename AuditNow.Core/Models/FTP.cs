using System.ComponentModel.DataAnnotations;

namespace AuditNow.Core.Models;

public class FTP : BaseEntity
{
    [Required]
    public int FTPID { get; set; }
    [Required]
    [MaxLength(50)]
    public string FTPSiteName { get; set; } 
    [Required]
    [MaxLength(125)]
    public string FTPURL { get; set; } 
    [Required]
    [MaxLength(50)]
    public string FTPUserName { get; set; } 
    [Required]
    [MaxLength(50)]
    public string FTPPassword { get; set; } 
    [Required]
    public bool IsProxy { get; set; }
    [MaxLength(125)]
    public string? ProxyServer { get; set; }
    public int? ProxyPort { get; set; }
    [Required]
    public DateTime LastUpdated { get; set; }
    [Required]
    [MaxLength(50)]
    public string UpdatedBy { get; set; } 
    [Required]
    public bool Active { get; set; }
}
 