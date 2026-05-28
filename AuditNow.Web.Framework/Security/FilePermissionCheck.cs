using AuditNow.Core.Infrastructure;

namespace AuditNow.Web.Framework.Security;

/// <summary>
/// File permission check properties
/// </summary>
public struct FilePermissionCheck
{
    public IAxiosFileProvider FileProvider;
    public string Path;
    public bool CheckRead;
    public bool CheckWrite;
    public bool CheckModify;
    public bool CheckDelete;
}

