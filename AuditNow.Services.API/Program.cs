using AuditNow.CrossCutting.Identity.Configurations;
using AuditNow.CrossCutting.Identity.Data;
using AuditNow.CrossCutting.Identity.Models;
using AuditNow.Services.API.Configurations;
using AuditNow.Services.API.Hubs;
using AuditNow.Services.API.Middleware;
using AuditNow.Services.API.Security.Authorization;

using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

using Serilog;

using Scalar.AspNetCore;

Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .CreateBootstrapLogger();

try
{
    var builder = WebApplication.CreateBuilder(args);
    //EngineContext.Current.ConfigureServices(builder.Services, builder.Configuration);

    builder.Host.UseSerilog((context, services, loggerConfiguration) => loggerConfiguration
        .ReadFrom.Configuration(context.Configuration)
        .ReadFrom.Services(services)
        .Enrich.FromLogContext()
        .WriteTo.Console()
        .WriteTo.File(
            Path.Combine(AppContext.BaseDirectory, "logs", "api", "log-.txt"),
            rollingInterval: RollingInterval.Day,
            retainedFileCountLimit: 30,
            shared: true,
            outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz} [{Level:u3}] ({TraceId}) {SourceContext} {Message:lj}{NewLine}{Exception}"));

    // Add services to the container.
    builder.AddApiConfiguration()
        .AddDatabaseConfiguration()
        .AddApiIdentityConfiguration()
        .AddApiDependencyGroups();

    // Configure Password Reset Token Lifespan
    builder.ConfigurePasswordResetTokenLifespan();

    builder.RegisterRepositories();
    builder.RegisterServices();
    builder.RegisterSecurityHandlers();

    var app = builder.Build();

    // Configure the HTTP request pipeline.
    if (app.Environment.IsDevelopment())
    {
        app.MapOpenApi();
        app.MapScalarApiReference(options =>
        {
            options
                .WithTitle("Audit Now API")
                .WithTheme(ScalarTheme.Saturn)
                .WithDefaultHttpClient(ScalarTarget.CSharp, ScalarClient.HttpClient);
        });

        using var tScope = app.Services.CreateScope();
        var tDContext = tScope.ServiceProvider.GetRequiredService<AuditNowIdentityDbContext>();
        if (!DbContextHelpers.FullCheck(tDContext, "AspNetUsers", "AspNetRoles", "AspNetUserRoles", "AspNetUserClaims", "AspNetUserLogins", "AspNetRoleClaims", "AspNetUserTokens"))
            tDContext.Database.Migrate();

        var tRoleManager = tScope.ServiceProvider.GetRequiredService<RoleManager<ApplicationRole>>();
        if (!tRoleManager.Roles.Any())
        {
            tRoleManager.CreateAsync(new ApplicationRole { Name = UserRoles.Admin }).GetAwaiter().GetResult();
            tRoleManager.CreateAsync(new ApplicationRole { Name = UserRoles.Member }).GetAwaiter().GetResult();
            tRoleManager.CreateAsync(new ApplicationRole { Name = UserRoles.Manager }).GetAwaiter().GetResult();
            tRoleManager.CreateAsync(new ApplicationRole { Name = UserRoles.Auditor }).GetAwaiter().GetResult();
            tRoleManager.CreateAsync(new ApplicationRole { Name = UserRoles.ReadOnly }).GetAwaiter().GetResult();
        }
    }


    app.UseHttpsRedirection()
        .UseCors(c =>
        {
            c.AllowAnyHeader();
            c.AllowAnyMethod();
            c.AllowAnyOrigin();
        })
        .UseMiddleware<AuthorizationLoggingMiddleware>()
        .UseAuthentication()
        .UseAuthorization();

    app.MapControllers();

    // SignalR hub for real-time notifications
    app.MapHub<AuditNowNotificationHub>("/notificationHub");

    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "AuditNow.Services.API terminated unexpectedly");
    throw;
}
finally
{
    Log.CloseAndFlush();
}