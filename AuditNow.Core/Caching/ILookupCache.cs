using AuditNow.Core.Models;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuditNow.Core.Caching;

public interface ILookupCache 
{
    IReadOnlyList<AuditGroup> AuditGroups { get; }
    IReadOnlyList<ReportProfile> ReportProfiles { get; }
    IReadOnlyList<User> Users { get; }
    IReadOnlyList<CoverLetter> CoverLetters { get; }

    T Get<T>(string key);
}
