using AuditNow.Core;
using AuditNow.Core.Caching;
using AuditNow.Core.Common;
using AuditNow.Core.Validators.AuditGroup;
using AuditNow.CrossCutting.Identity.Data;

using FluentValidation;

namespace AuditNow.Services.API.Configurations;

public static class DependencyInjectionConfig
{
    public static WebApplicationBuilder AddApiDependencyGroups(this WebApplicationBuilder builder)
    {
        return builder
            .AddApiMapping()
            .AddApiValidation()
            .AddApiInfrastructure()
            .AddApiOptionsAndRealtime();
    }

    private static WebApplicationBuilder AddApiMapping(this WebApplicationBuilder builder)
    {
        builder.Services.AddAutoMapper(cfg =>
        {
            cfg.LicenseKey = "eyJhbGciOiJSUzI1NiIsImtpZCI6Ikx1Y2t5UGVubnlTb2Z0d2FyZUxpY2Vuc2VLZXkvYmJiMTNhY2I1OTkwNGQ4OWI0Y2IxYzg1ZjA4OGNjZjkiLCJ0eXAiOiJKV1QifQ.eyJpc3MiOiJodHRwczovL2x1Y2t5cGVubnlzb2Z0d2FyZS5jb20iLCJhdWQiOiJMdWNreVBlbm55U29mdHdhcmUiLCJleHAiOiIxNzk0OTYwMDAwIiwiaWF0IjoiMTc2MzQ3MzI2MiIsImFjY291bnRfaWQiOiIwMTlhOTczMWFmZjk3MzUxYmY4OTkwNTRjOTJjZTFiNiIsImN1c3RvbWVyX2lkIjoiY3RtXzAxa2FiazUxejZndHdlMzl6MmNjNGpqcHQzIiwic3ViX2lkIjoiLSIsImVkaXRpb24iOiIwIiwidHlwZSI6IjIifQ.AO1HxgtyU4_gi_VA-VX55qS9_DoIUJG5XZdqUBt6-Ro9U3bCq528z7eJtk4Azjs4Eye-H87DDr83mwRW3EDvsiY8ucMLwrLBbV0F7dFmGLof9R_e7jSmbNcrq6OSjIugaM6MfV9Va_Zar5AXuuR_sd4IftL49LwyzlisvqNOBsFiIMPSV5UL1s6Q4nVheIEH32C7KrUORS0mzSZvWlmschjW_mQAA7BCHVxYWq8ZKSelK9CkSui3eqejzfAgtli_hC0ioGnZcFoZMF1mooKUxduXwW5vHjiMKZgMiIdpLlLr_IxKznkco9fbxEN7xtKfdc2qrsHFBP259ZJVWOQipQ";
        }, typeof(ICoreAssemblyMarker).Assembly);

        return builder;
    }

    private static WebApplicationBuilder AddApiValidation(this WebApplicationBuilder builder)
    {
        builder.Services.AddValidatorsFromAssemblyContaining<AuditGroupValidator>();
        return builder;
    }

    private static WebApplicationBuilder AddApiInfrastructure(this WebApplicationBuilder builder)
    {
        builder.Services.AddOpenApi();
        builder.Services.AddDbContext<AuditNowIdentityDbContext>();
        builder.Services.AddSingleton(typeof(ILogger<>), typeof(Logger<>));
        builder.Services.AddSingleton<ILoggerFactory, LoggerFactory>();
        builder.Services.AddSingleton<ILookupCache, LookupCache>();

        return builder;
    }

    private static WebApplicationBuilder AddApiOptionsAndRealtime(this WebApplicationBuilder builder)
    {
        builder.Services.Configure<DashboardFilterDefaultsOptions>(
            builder.Configuration.GetSection("DashboardFilterDefaults"));
        builder.Services.Configure<SqlServerOverridesOptions>(
            builder.Configuration.GetSection("SqlServerOverrides"));

        builder.Services.AddSignalR();

        return builder;
    }
}
