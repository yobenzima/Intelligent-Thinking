using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuditNow.Core.Models.ViewModels.Clauses;

public class ClauseViewModel
{
    public int ClauseID { get; set; }
    public int ParagraphID { get; set; }
    public string? ClauseNumber { get; set; } 
    public string? ClauseTitle { get; set; }
    public string? Clause { get; set; } 
    public string? ClauseReferenceNo { get; set; }
    public int ResponsiblePersonID { get; set; }
    public int OrderWithinParagraph { get; set; }
    public int TotalClauseScore { get; set; }
    public string? Author { get; set; }
    public bool? Approved { get; set; }
    public int? ApprovedID { get; set; }
    public DateTime? DateApproved { get; set; }
    public DateTime LastUpdated { get; set; }
    public string? UpdatedBy { get; set; } 
    public bool? UseMultipleResponsiblePerson { get; set; }
    public bool Active { get; set; }
    public ICollection<Question> Questions { get; init; } = new List<Question>();
}
