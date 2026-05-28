namespace AuditNow.Data.Migrations;

/// <summary>
/// Attribute for schema migration
/// </summary>
///<remarks>
/// This migration will apply right after the migration runner will become available.
/// Do not use dependency injection in migrations that are marked by this attribute,
/// because IoC container not ready yet.
///</remarks>
public partial class AxiosSchemaMigrationAttribute : AxiosMigrationAttribute
{
    /// <summary>
    /// Initializes a new instance of the AxiosSchemaMigrationAttribute class
    /// </summary>
    /// <param name="dateTime">The migration date time string to convert on version</param>
    /// <param name="description">The migration description</param>
    /// <param name="targetMigrationProcess">The target migration process</param>
    public AxiosSchemaMigrationAttribute(string dateTime, string description,
        MigrationProcessType targetMigrationProcess = MigrationProcessType.Update) :
        base(dateTime, description, targetMigrationProcess)
    {
        IsSchemaMigration = true;
    }
}