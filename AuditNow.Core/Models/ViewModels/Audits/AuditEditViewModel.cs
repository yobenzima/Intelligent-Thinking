using AuditNow.Core.Models.ViewModels.AuditGroup;
using AuditNow.Core.Models.ViewModels.CoverLetters;
using AuditNow.Core.Models.ViewModels.Users;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuditNow.Core.Models.ViewModels.Audits;

public class AuditEditViewModel
{
    public AuditViewModel Audit { get; set; } = new();
    public IEnumerable<AuditGroupViewModel> AuditGroups { get; set; } = Enumerable.Empty<AuditGroupViewModel>();
    public IEnumerable<ReportProfileViewModel> ReportProfiles { get; set; } = Enumerable.Empty<ReportProfileViewModel>();
    public IEnumerable<CoverLetterViewModel> CoverLetters { get; set; } = Enumerable.Empty<CoverLetterViewModel>();
    public IEnumerable<UserViewModel> Users { get; set; } = Enumerable.Empty<UserViewModel>();
}