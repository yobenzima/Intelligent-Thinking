using System.ComponentModel.DataAnnotations;

namespace AuditNow.Core.Models;

public class FrequencyOptions
{
    [Key]
    public int FrequencyOptionID { get; set; }
    [Required]
    [MaxLength(50)]
    public string? OptionName { get; set; }
    [Required]
    public int FrequencyID { get; set; }
    [Required]
    public int OrderBy { get; set; }
    [Required]
    public DateTime LastUpdated { get; set; }
    [Required]
    [MaxLength(25)]
    public string? UpdatedBy { get; set; }
    [Required]
    public bool Active { get; set; }
}
 