using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AuditNow.Core.Models;

// Add Table attribute if the table name differs from the class name
//[Table("AuditDeduction")] // Class name was different from table name but this got fixed
public class AuditDeduction
{
    [Key]
    public int AuditDeductionID { get; set; }
    [Required]
    public int AuditID { get; set; }
    [Required]
    [Column("AuditDeduction")]
    public decimal AuditDeductionAmount { get; set; }
    [Required]
    public int NonConformanceThreshold { get; set; }
    [Required]
    public int NonConformanceTypeID { get; set; }
    [Required]
    public DateTime LastUpdated { get; set; }
    [Required]
    [MaxLength(25)]
    public string UpdatedBy { get; set; } 
    [Required]
    public bool Active { get; set; }
}
 