using System;
using System.Collections.Generic;
using System.Text;

namespace AuditNow.Core.Models.ViewModels.Sections;

public class SectionResponseMinimal
{
    public int SectionID { get; set; }
    public int AuditID { get; set; }
    public string? SectionNumber { get; set; }
    public string? SectionTitle { get; set; }
}
