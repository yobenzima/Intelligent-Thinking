using AuditNow.CrossCutting.Identity.Identity.User;
using AuditNow.Web;
using AuditNow.Web.Components;
using AuditNow.Web.Services;

using Microsoft.AspNetCore.Authentication.Cookies;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddControllersWithViews();
builder.Services.AddCascadingAuthenticationState();
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<JSInterOp>();
builder.Services.AddScoped<AuditNow.Web.AppState>();
builder.Services.Configure<AppJwtSettings>(builder.Configuration.GetSection("AppJwtSettings"));

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        var cookieMinutes = builder.Configuration.GetValue<int>("AppJwtSettings:ExpirationTimeInMinutes", 120);
        if (cookieMinutes <= 0)
        {
            cookieMinutes = 120;
        }

        options.LoginPath = "/login";
        options.LogoutPath = "/auth/logout";
        options.AccessDeniedPath = "/login";
        options.ExpireTimeSpan = TimeSpan.FromMinutes(cookieMinutes);
        options.SlidingExpiration = true;
    });

builder.Services.AddAuthorization();
builder.Services.AddTransient<AuthenticationForwardingHandler>();

builder.Services.AddHttpClient<SiteAuditWorkflowApiClient>((serviceProvider, client) =>
{
    var configuration = serviceProvider.GetRequiredService<IConfiguration>();
    var baseUrl = configuration["Api:BaseUrl"] ?? "https+http://auditnow-api";
    client.BaseAddress = new Uri(baseUrl);
})
.AddHttpMessageHandler<AuthenticationForwardingHandler>();

builder.Services.AddHttpClient<AuthApiClient>((serviceProvider, client) =>
{
    var configuration = serviceProvider.GetRequiredService<IConfiguration>();
    var baseUrl = configuration["Api:BaseUrl"] ?? "https+http://auditnow-api";
    client.BaseAddress = new Uri(baseUrl);
});

builder.Services.AddHttpClient<UserContextApiClient>((serviceProvider, client) =>
{
    var configuration = serviceProvider.GetRequiredService<IConfiguration>();
    var baseUrl = configuration["Api:BaseUrl"] ?? "https+http://auditnow-api";
    client.BaseAddress = new Uri(baseUrl);
})
.AddHttpMessageHandler<AuthenticationForwardingHandler>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();
app.UseAntiforgery();

app.MapStaticAssets();
app.MapControllers();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
