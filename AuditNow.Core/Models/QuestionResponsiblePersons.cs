using System.ComponentModel.DataAnnotations;

namespace AuditNow.Core.Models;

public class QuestionResponsiblePersons
{
    [Key]
    public int QRPID { get; set; }
    public int? ClauseID { get; set; }
    public int? QuestionID { get; set; }
    public int? UserID { get; set; }
    public int? ContactID { get; set; }
    [MaxLength(100)]
    public string? UpdatedBy { get; set; }
    public DateTime? UpdatedDate { get; set; }
    public bool? Active { get; set; }
}
 