namespace AuditNow.Core.Infrastructure;

/// <summary>
/// Interface which should be implemented by tasks run at application startup
/// </summary>
public partial interface IStartupTask
{
    /// <summary>
    /// Execute a task
    /// </summary>
    void Execute();
    /// <summary>
    /// Gets order of this startup task implementation
    /// </summary>
    int Order { get; }
}