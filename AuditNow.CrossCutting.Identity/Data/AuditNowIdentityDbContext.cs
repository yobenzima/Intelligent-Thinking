using AuditNow.CrossCutting.Identity.Identity.User;
using AuditNow.CrossCutting.Identity.Models;

using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace AuditNow.CrossCutting.Identity.Data;

public class AuditNowIdentityDbContext : IdentityDbContext<ApplicationUser, ApplicationRole, Guid>
{
    public DbSet<RefreshToken> RefreshTokens { get; set; }
    public DbSet<MenuItem> MenuItems { get; set; }
    public DbSet<RoleMenuItem> RoleMenuItems { get; set; }
    public DbSet<Permission> Permissions { get; set; }
    public DbSet<RolePermission> RolePermissions { get; set; }

    public AuditNowIdentityDbContext(DbContextOptions<AuditNowIdentityDbContext> options)
    : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<RolePermission>()
            .HasOne(rp => rp.Permission)
            .WithMany()
            .HasForeignKey(rp => rp.PermissionsId)
            .HasPrincipalKey(p => p.Id);

        builder.Entity<RoleMenuItem>()
            .HasOne(rm => rm.MenuItem)
            .WithMany()
            .HasForeignKey(rm => rm.MenuItemId)
            .HasPrincipalKey(m => m.Id);

        builder.Entity<MenuItem>()
            .HasMany(m => m.Children)
            .WithOne() // no navigation back to parent
            .HasForeignKey(m => m.ParentId)
            .HasPrincipalKey(m => m.Id)
            .OnDelete(DeleteBehavior.Restrict);
    }

    public AuditNowIdentityDbContext CreateDbContext(string[] args)
    {
        var environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Development";

        var configuration = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", optional: true)
            .AddJsonFile($"appsettings.{environment}.json", optional: true)
            .Build();

        var builder = new DbContextOptionsBuilder<AuditNowIdentityDbContext>();

        var connectionString = configuration.GetConnectionString("AuditNowIdentity");

        builder.UseSqlServer(connectionString);

        return new AuditNowIdentityDbContext(builder.Options);
    }
}
