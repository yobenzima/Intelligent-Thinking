using AuditNow.CrossCutting.Identity.Data;
using AuditNow.Data;

using Microsoft.EntityFrameworkCore;

namespace AuditNow.Services.API.Configurations;

public static class DatabaseConfig
{
    public static WebApplicationBuilder AddDatabaseConfiguration(this WebApplicationBuilder builder)
    {
        if(builder == null) throw new ArgumentNullException(nameof(builder));

        builder.Services.AddDbContext<AuditNowIdentityDbContext>(options =>
            options.UseSqlServer(builder.Configuration.GetConnectionString("AuditNowIdentity")));

        // Add query splitting behavior to avoid cartesian explosion on deep collection includes
        builder.Services.AddDbContext<AuditNowDbContext>(options =>
            options.UseSqlServer(builder.Configuration.GetConnectionString("ConnectionString"),
        sql => sql.UseQuerySplittingBehavior(QuerySplittingBehavior.SplitQuery)));

        return builder;
    }
}
