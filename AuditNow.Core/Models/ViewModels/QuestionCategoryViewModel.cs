using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuditNow.Core.Models.ViewModels;

public class QuestionCategoryViewModel
{
    [Key]
    public int QuestionCategoryID { get; set; }
    public string? QuestionCategory { get; set; }
    public int? ParentCategoryID { get; set; }
    public decimal? Passmark { get; set; }
    public string? Comments { get; set; }
    public int? RiskPriorityTypeID { get; set; }
    public int? RiskID { get; set; }
    public int? Priority { get; set; }
    public int? ImpactLevel { get; set; }
    public DateTime LastUpdated { get; set; }
    public string? UpdatedBy { get; set; }
    public bool Active { get; set; }
}
