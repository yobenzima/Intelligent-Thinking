using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Storage;

internal class DbContextHelpers
{

    public static bool DatabaseExists<TContext>(TContext context) where TContext : DbContext
    {
        if(context.GetService<IDatabaseCreator>() is not RelationalDatabaseCreator databaseCreator)
        {
            throw new InvalidOperationException("Database creator service is not available.");
        }

        return databaseCreator.Exists();
    }
    public static bool HasTables<TContext>(TContext context) where TContext : DbContext
    {
        if(context.GetService<IRelationalDatabaseCreator>() is not RelationalDatabaseCreator databaseCreator)
        {
            throw new InvalidOperationException("Database creator service is not available.");
        }

        return databaseCreator.HasTables();
    }


    public static bool TablesExist(DbContext context, params string[] tableNames)
    {

        var existingTables = new HashSet<string>(
            context.Model.GetEntityTypes()
                .Select(t => t.GetTableName())
                .Where(t => !string.IsNullOrEmpty(t))
                .Cast<string>()
        );

        return existingTables.IsSupersetOf(tableNames);
    }

    public static bool FullCheck<TContext>(TContext context, params string[] tableNames) where TContext : DbContext
        => DatabaseExists(context); // && HasTables(context) && TablesExist(context, tableNames);
}
