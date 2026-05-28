using AuditNow.Core.GuardClauses;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Mvc; // Required for AddControllers
using Newtonsoft.Json; // Optional, for Newtonsoft.Json types
using Microsoft.AspNetCore.Mvc.NewtonsoftJson; // <-- Add this using directive
using Microsoft.Extensions.Logging;

namespace AuditNow.Services.API.Configurations;

public static class ApiConfig
{
    public static WebApplicationBuilder AddApiConfiguration(this WebApplicationBuilder builder)
    {
        Guard.Against.Null(builder, nameof(builder));

        builder.Configuration
                    .SetBasePath(builder.Environment.ContentRootPath)
                    .AddJsonFile("appsettings.json", true, true)
                    .AddJsonFile($"appsettings.{builder.Environment.EnvironmentName}.json", true, true)
                    .AddEnvironmentVariables();

        builder.Services.AddControllers()
            .AddNewtonsoftJson(); // This will now resolve correctly if package is installed

        builder.Services.Configure<ApiBehaviorOptions>(options =>
        {
            // Keep action methods debuggable even when model binding produces validation errors.
            // Controller actions can inspect ModelState and decide how to handle partial/defaulted payloads.
            options.SuppressModelStateInvalidFilter = true;

            options.InvalidModelStateResponseFactory = context =>
            {
                var logger = context.HttpContext.RequestServices
                    .GetService(typeof(ILoggerFactory)) as ILoggerFactory;
                var requestLogger = logger?.CreateLogger("ApiModelBinding");

                var errors = context.ModelState
                    .Where(kvp => kvp.Value?.Errors.Count > 0)
                    .ToDictionary(
                        kvp => kvp.Key,
                        kvp => kvp.Value!.Errors
                            .Select(e =>
                                !string.IsNullOrWhiteSpace(e.ErrorMessage)
                                    ? e.ErrorMessage
                                    : (e.Exception?.Message ?? "Invalid value."))
                            .ToArray());

                requestLogger?.LogWarning(
                    "Model binding failed for {Method} {Path}. Errors: {@Errors}",
                    context.HttpContext.Request.Method,
                    context.HttpContext.Request.Path,
                    errors);

                return new BadRequestObjectResult(new
                {
                    success = false,
                    message = "Request validation failed before controller action execution.",
                    errorCode = "ValidationError",
                    errors,
                    traceId = context.HttpContext.TraceIdentifier
                });
            };
        });

        return builder;
    }

    /// Configure Password Reset Token Lifespan
    public static WebApplicationBuilder ConfigurePasswordResetTokenLifespan(this WebApplicationBuilder builder)
    {
        Guard.Against.Null(builder, nameof(builder));
        builder.Services.Configure<DataProtectionTokenProviderOptions>(options =>
            options.TokenLifespan = TimeSpan.FromHours(12));

        return builder;
    }
}
