using AuditNow.Core;

using System;

namespace AuditNow.Web;

public class ServerException : Exception
{
    private readonly string? mStackTrace;

    public ServerException(string message, string type, string? stackTrace, Exception? inner = null) : base(message, inner)
    {
        Type = type;
        mStackTrace = stackTrace;
    }

    public string Type { get; }

    public override string? StackTrace
    {
        get
        {
            return CommonHelper.Join(CommonHelper.CR, base.StackTrace, mStackTrace);
        }
    }
}
