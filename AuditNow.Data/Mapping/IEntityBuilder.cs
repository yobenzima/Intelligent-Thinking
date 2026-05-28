using FluentMigrator.Builders.Create.Table;

namespace AuditNow.Data.Mapping;

/// <summary>
/// Represents database entity builder
/// </summary>
public partial interface IEntityBuilder
{
    /// <summary>
    /// Apply entity configuration
    /// </summary>
    /// <param name="table">Create table expression builder</param>
    void MapEntity(CreateTableExpressionBuilder table);
}