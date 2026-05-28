using System.ComponentModel.DataAnnotations;

namespace AuditNow.Core.Models;

public class Alignment
{
    [Key]
    public int AlignmentID { get; set; }
    [MaxLength(25)]
    public string? AlignmentText { get; set; }
    public bool? IsLeft { get; set; }
    public bool? IsRight { get; set; }
    public bool? IsCenter { get; set; }
    public int? ProfileID { get; set; }
    public bool? Active { get; set; }
}
 