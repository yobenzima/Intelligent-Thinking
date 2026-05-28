using System;
using System.Collections.Generic;
using System.Text;

namespace AuditNow.Core.Models.ViewModels.Clauses;

public class ClauseResponseMinimal
{
    public int ClauseID { get; set; }
    public int ParagraphID { get; set; }
    public string? ClauseNumber { get; set; }
    public string? ClauseTitle { get; set; }
}
