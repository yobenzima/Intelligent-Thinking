using System;
using System.Collections.Generic;
using System.Text;

namespace AuditNow.Core.Models.ViewModels.SubSections;

public class SubSectionResponseMinimal
{
    public int SubSectionID { get; set; }
    public int SectionID { get; set; }
    public string SubSectionNumber { get; set; } = string.Empty;
    public string SubSectionTitle { get; set; } = string.Empty;
}
