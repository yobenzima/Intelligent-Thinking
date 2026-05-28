using System;
using System.Collections.Generic;
using System.Text;

namespace AuditNow.Core.Common;

public sealed class SqlServerOverridesOptions
{
    public bool EnableRetryOnFailure { get; init; }
    public int MaxRetryCount { get; init; }
    public TimeSpan MaxRetryDelay { get; init; }
    public int CommandTimeout { get; init; }
}
