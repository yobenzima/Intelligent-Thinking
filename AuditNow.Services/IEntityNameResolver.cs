using System;
using System.Collections.Generic;
using System.Text;

namespace AuditNow.Services;

public interface IEntityNameResolver<T>
{
    string ParentName { get; }
}
