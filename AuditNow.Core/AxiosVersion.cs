namespace AuditNow.Core;

/// <summary>
/// Represents AuditNow.version
/// </summary>
public static class AxiosVersion
{
    /// <summary>
    /// Gets the major application version
    /// </summary>
    public const string CURRENT_VERSION = "1.00";

    /// <summary>
    /// Gets the minor application version
    /// </summary>
    public const string MINOR_VERSION = "0";

    /// <summary>
    /// Gets the full application version
    /// </summary>
    public const string FULL_VERSION = CURRENT_VERSION + "." + MINOR_VERSION;
}
