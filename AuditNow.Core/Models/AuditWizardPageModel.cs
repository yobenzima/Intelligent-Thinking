using AuditNow.Core.Models.ViewModels.Audits;
using AuditNow.Core.Models.ViewModels.Sections;
using AuditNow.Core.Models.ViewModels.SubSections;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuditNow.Core.Models;

public class AuditWizardPageModel
{
    public AuditEditViewModel AuditEditViewModel { get; set; } = new AuditEditViewModel();
    public SectionViewModel Section { get; set; } = new SectionViewModel();
    public SubSectionViewModel SubSection { get; set; } = new SubSectionViewModel();
}
