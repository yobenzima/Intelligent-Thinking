using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AuditNow.Core.Models;

public class Frequency
{
    [Key]
    public int FrequencyID { get; set; }
    [Required]
    [MaxLength(25)]
    [Column("Frequency")]
    public string? FrequencyName {get; set; }
    [Required]
    public int OrderBy { get; set; }
    [Required]
    public bool IsOnceOff { get; set; }
    [Required]
    public bool IsDaily { get; set; }
    [Required]
    public bool IsWeekly { get; set; }
    [Required]
    public bool IsFortnightly { get; set; }
    [Required]
    public bool IsMonthly { get; set; }
    [Required]
    public bool IsBiMonthly { get; set; }
    [Required]
    public bool IsQuarterly { get; set; }
    [Required]
    public bool IsSixMonthly { get; set; }
    [Required]
    public bool IsAnnual { get; set; }
    [Required]
    public bool IsAdhoc { get; set; }
    [Required]
    public bool IsShift { get; set; }
    [Required]
    public DateTime LastUpdated { get; set; }
    [Required]
    [MaxLength(25)]
    public string? UpdatedBy { get; set; }
}
 