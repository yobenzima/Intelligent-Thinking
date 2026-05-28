using AuditNow.Core.Configuration;
using AuditNow.Core.Infrastructure;
using AuditNow.Data.Migrations;
using AuditNow.Web.Framework.WebOptimizer;

using FluentMigrator;


namespace AuditNow.Web.Framework.Migrations;

[AxiosMigration("2025-06-11 00:00:00", "Pseudo-migration to update appSettings.json file", MigrationProcessType.Update)]
public class AppSettingsMigration : MigrationBase
{
    public override void Up()
    {
        var fileProvider = EngineContext.Current.Resolve<IAxiosFileProvider>();

        var rootDir = fileProvider.MapPath("~/");

        var config = new WebOptimizerConfig
        {
            EnableTagHelperBundling = false,
            EnableCaching = true,
            EnableDiskCache = true,
            AllowEmptyBundle = true,
            CacheDirectory = fileProvider.Combine(rootDir, @"wwwroot\bundles")
        };

        AppSettingsHelper.SaveAppSettings(new List<IConfig> { config }, fileProvider);
    }

    public override void Down()
    {
        //add the downgrade logic if necessary 
    }
}