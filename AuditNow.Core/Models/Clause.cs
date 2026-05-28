using AuditNow.Core.Models.ViewModels;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AuditNow.Core.Models;

public class Clause
{
    [Key]
    public int ClauseID { get; set; }
    [Required]
    public int ParagraphID { get; set; }
    [Required]
    [MaxLength(12)]
    public string? ClauseNumber { get; set; } 
    [MaxLength(200)]
    public string? ClauseTitle { get; set; }
    [Required]
    [MaxLength(8000)]
    [Column("Clause")]
    public string? ClauseName { get; set; }
    [MaxLength(15)]
    public string? ClauseReferenceNo { get; set; }
    [Required]
    public int ResponsiblePersonID { get; set; }
    [Required]
    public int OrderWithinParagraph { get; set; }
    [Required]
    public int TotalClauseScore { get; set; }
    [MaxLength(50)]
    public string? Author { get; set; }
    public bool? Approved { get; set; }
    public int? ApprovedID { get; set; }
    public DateTime? DateApproved { get; set; }
    [Required]
    public DateTime LastUpdated { get; set; }
    [Required]
    [MaxLength(25)]
    public string? UpdatedBy { get; set; }
    [Required]
    public bool Active { get; set; }
    public bool? UseMultipleResponsiblePerson { get; set; }
    public ICollection<Question> Questions { get; init; } = new List<Question>();
}
 