using AuditNow.Core.Models;
using AuditNow.Data;
using AuditNow.Services.Audits;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace AuditNow.Services;

public static class DependencyInjection
{
    /// <summary>
    /// Registers DbContext and application services for AuditNow.
    /// Call this from Program.cs: services.AddAuditNowServices(Configuration);
    /// NOTE: remove any prior IRepository<T> registrations to avoid duplicate/conflicting registrations.
    /// </summary>
    public static IServiceCollection AddAuditNowServices(this IServiceCollection services, IConfiguration configuration)
    {
        // DbContext - replace the connection name if your app uses a different one
        services.AddDbContext<AuditNowDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

        // Audit service (single concrete implementation exposed via interfaces)
        services.AddScoped<AuditService>();
        services.AddScoped<IEntityService<Audit>>(sp => sp.GetRequiredService<AuditService>());
        services.AddScoped<IEntityTreeService<Audit>>(sp => sp.GetRequiredService<AuditService>());

        // Event publisher - ensure it is registered elsewhere; here we keep the call idempotent
        // services.AddScoped<IEventPublisher, YourEventPublisherImplementation>();

        return services;
    }
}
