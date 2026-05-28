using System.ComponentModel.DataAnnotations;

namespace AuditNow.Core.Models;

public class ApplicationVariable
{
    [Key]
    public int ApplicationVariableID { get; set; }
    [Required]
    [MaxLength(25)]
    public string? AppVarName { get; set; }
    [Required]
    [MaxLength(200)]
    public string? AppVarValue { get; set; }
    [MaxLength(8000)]
    public string? Images { get; set; }
    [MaxLength(8000)]
    public string? Comments { get; set; }
    [Required]
    public DateTime LastUpdated { get; set; }
    [Required]
    [MaxLength(25)]
    public string? UpdatedBy { get; set; }
    [Required]
    public bool Active { get; set; }
}
 