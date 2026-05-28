using AuditNow.Core.Domain.Identity.User;
using AuditNow.Core.GuardClauses;
using AuditNow.CrossCutting.Identity.Data;
using AuditNow.CrossCutting.Identity.Identity.User;
using AuditNow.CrossCutting.Identity.Infrastructure.Email;

using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;

using System.Text;

namespace AuditNow.CrossCutting.Identity.Configurations;

public static class AspNetIdentityConfig
{
    public static WebApplicationBuilder AddApiIdentityConfiguration(this WebApplicationBuilder builder)
    {
        builder
               .AddPasswordSettings()
               .AddIdentityDbContext()
               .AddIdentityApiSupport()
               .AddJwtSupport()
               .ConfigureEmailSupport()
               .AddAspNetUserSupport()
               .AddGoogleRecapthaSupport();

        return builder;
    }

    public static WebApplicationBuilder AddWebIdentityConfiguration(this WebApplicationBuilder builder)
    {
        builder.AddIdentityDbContext()
               .AddIdentityWebUISupport()
               .AddAspNetUserSupport()
               .ConfigureEmailSupport()
               .AddSocialAuthenticationSupport();

        return builder;
    }

    private static WebApplicationBuilder AddIdentityDbContext(this WebApplicationBuilder builder)
    {
        //if (builder.Environment.IsDevelopment())
        //{

        //    builder.Services.AddDbContext<AxiosIdentityContext>(options =>
        //            options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

        //    return builder;
        //}

        builder.Services.AddDbContext<AuditNowIdentityDbContext>(options =>
                    options.UseSqlServer(builder.Configuration.GetConnectionString("AuditNowIdentity")));

        return builder;
    }

    private static WebApplicationBuilder AddIdentityApiSupport(this WebApplicationBuilder builder)
    {
        //builder.Services.AddIdentityApiEndpoints<IdentityUser>()
        builder.Services.AddIdentityApiEndpoints<ApplicationUser>()
                        //.AddRoles<IdentityRole>()
                        .AddRoles<ApplicationRole>()
                        .AddEntityFrameworkStores<AuditNowIdentityDbContext>()
                        .AddSignInManager()
                        //.AddRoleManager<RoleManager<IdentityRole>>()
                        .AddRoleManager<RoleManager<ApplicationRole>>()
                        .AddDefaultTokenProviders();

        return builder;
    }

    private static WebApplicationBuilder AddIdentityWebUISupport(this WebApplicationBuilder builder)
    {
        //builder.Services.AddIdentity<IdentityUser, IdentityRole>()
        //        .AddEntityFrameworkStores<AuditNowIdentityContext>()
        builder.Services.AddIdentity<ApplicationUser, ApplicationRole>()
                .AddEntityFrameworkStores<AuditNowIdentityDbContext>()
                .AddDefaultTokenProviders();
        //.AddDefaultUI();

        return builder;
    }

    private static WebApplicationBuilder AddJwtSupport(this WebApplicationBuilder builder)
    {
        var tAppJwtSettings = builder.Configuration.GetSection("AppJwtSettings");
        builder.Services.Configure<AppJwtSettings>(tAppJwtSettings);

        var tAppSettings = tAppJwtSettings.Get<AppJwtSettings>();
        var tKey = Encoding.ASCII.GetBytes(tAppSettings.SecretKey);

        builder.Services
            .AddAuthentication(options =>
             {
                 options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                 options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
             })
            .AddJwtBearer(options =>
            {
                options.RequireHttpsMetadata = true;
                options.SaveToken = true;
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(tKey),
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    RequireExpirationTime = true,
                    ValidAudience = tAppSettings.Audience,
                    ValidIssuer = tAppSettings.Issuer,
                    ClockSkew = TimeSpan.Zero // Eliminate default token expiration delay of 5 minutes
                };
            });

        return builder;
    }

    private static WebApplicationBuilder ConfigureEmailSupport(this WebApplicationBuilder builder)
    {
        var tEmailSettingsSection = builder.Configuration.GetSection("EmailSettings");
        builder.Services.AddOptions<EmailSettings>()
            .Bind(tEmailSettingsSection);

        return builder;
    }
    private static WebApplicationBuilder AddGoogleRecapthaSupport(this WebApplicationBuilder builder)
    {
        var tGoogleReCaptchaSettings = builder.Configuration.GetSection("GoogleReCaptchaSettings");
        builder.Services.Configure<GoogleReCaptchaSettings>(tGoogleReCaptchaSettings);

        return builder;
    }

    private static WebApplicationBuilder AddPasswordSettings(this WebApplicationBuilder builder)
    {
        var tPasswordSettings = builder.Configuration.GetSection("PasswordPolicyOptions");
        builder.Services.Configure<PasswordPolicyOptions>(tPasswordSettings);

        return builder;
    }
    public static WebApplicationBuilder AddAspNetUserSupport(this WebApplicationBuilder builder)
    {
        builder.Services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();
        builder.Services.AddScoped<IAspNetUser, AspNetUser>();

        return builder;
    }

    public static WebApplicationBuilder AddSocialAuthenticationSupport(this WebApplicationBuilder builder)
    {
        Guard.Against.Null(builder, nameof(builder));

        builder.Services.AddAuthentication()
            .AddFacebook(o =>
            {
                o.AppId = builder.Configuration["Authentication:Facebook:AppId"]!;
                o.AppSecret = builder.Configuration["Authentication:Facebook:AppSecret"]!;
            })
            .AddGoogle(googleOptions =>
            {
                googleOptions.ClientId = builder.Configuration["Authentication:Google:ClientId"]!;
                googleOptions.ClientSecret = builder.Configuration["Authentication:Google:ClientSecret"]!;
            });

        return builder;
    }
}