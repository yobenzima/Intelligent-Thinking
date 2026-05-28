using System.Collections.Concurrent;

using AuditNow.Core;
using AuditNow.Core.Data;
using AuditNow.Data.Extensions;
using AuditNow.Data.Migrations;

using FluentMigrator.Builders.Create.Table;
using FluentMigrator.Expressions;


namespace AuditNow.Data.Mapping;

/// <summary>
/// Provides an access to entity mapping information
/// </summary>
public static class AuditNowMappingSchema
{
    #region Fields

    private static ConcurrentDictionary<Type, AuditNowEntityDescriptor> EntityDescriptors { get; } = new();

    #endregion

    /// <summary>
    /// Returns mapped entity descriptor
    /// </summary>
    /// <param name="entityType">Type of entity</param>
    /// <returns>Mapped entity descriptor</returns>
    public static AuditNowEntityDescriptor GetEntityDescriptor(Type entityType)
    {
        if (!typeof(BaseEntity).IsAssignableFrom(entityType))
            return null;

        return EntityDescriptors.GetOrAdd(entityType, t =>
        {
            var tableName = NameCompatibilityManager.GetTableName(t);
            var expression = new CreateTableExpression { TableName = tableName };
            var builder = new CreateTableExpressionBuilder(expression, new NullMigrationContext());
            builder.RetrieveTableExpressions(t);

            return new AuditNowEntityDescriptor
            {
                EntityName = tableName,
                SchemaName = builder.Expression.SchemaName,
                Fields = builder.Expression.Columns.Select(column => new AuditNowEntityFieldDescriptor
                {
                    Name = column.Name,
                    IsPrimaryKey = column.IsPrimaryKey,
                    IsNullable = column.IsNullable,
                    Size = column.Size,
                    Precision = column.Precision,
                    IsIdentity = column.IsIdentity,
                    Type = column.Type ?? System.Data.DbType.String
                }).ToList()
            };
        });
    }

    /// <summary>
    /// Get or create mapping schema with specified configuration name
    /// </summary>
    //public static MappingSchema GetMappingSchema(string configurationName, IDataProvider mappings)
    //{

    //    if (Singleton<MappingSchema>.Instance is null)
    //    {
    //        Singleton<MappingSchema>.Instance = new MappingSchema(configurationName, mappings.MappingSchema);
    //        Singleton<MappingSchema>.Instance.AddMetadataReader(new FluentMigratorMetadataReader());
    //    }

    //    return Singleton<MappingSchema>.Instance;
    //}
}
