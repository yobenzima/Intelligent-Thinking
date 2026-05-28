namespace AuditNow.Data.Extensions;

using AuditNow.Core;

using Microsoft.EntityFrameworkCore;

using System.Reflection;

public static class ModelBuilderExtensions
{
    public static void RegisterAllEntities(this ModelBuilder modelBuilder, params Assembly[] assemblies)
    {
        // Find all types in the specified assemblies that inherit from BaseEntity
        var tEntityTypes = assemblies.SelectMany(a => a.GetTypes())
                                    .Where(t => t.IsSubclassOf(typeof(BaseEntity)) && !t.IsAbstract);

        // Add each discovered tEntityType as an entity to the model
        foreach(var tEntityType in tEntityTypes)
            modelBuilder.Entity(tEntityType);
    }
}

