using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuditNow.Services.Plugins;

public partial class PluginService : IPluginService
{
    public void ClearInstalledPluginsList()
    {
        //throw new NotImplementedException();
    }

    public Task DeletePluginsAsync()
    {
        return Task.CompletedTask;
    }

    public Task InstallPlugins()
    {
        return Task.CompletedTask;
    }

    public Task InstallPluginsAsync()
    {
        return Task.CompletedTask;
    }

    public bool IsRestartRequired()
    {
        return false;
    }

    public Task PreparePluginToDeleteAsync(string systemName)
    {
        return Task.CompletedTask;
    }

    public Task PreparePluginToUninstallAsync(string systemName)
    {
        return Task.CompletedTask;
    }

    public void ResetChanges()
    {
        //throw new NotImplementedException();
    }

    public Task UninstallPluginsAsync()
    {
        return Task.CompletedTask;
    }

    public Task UpdatePluginsAsync()
    {
        return Task.CompletedTask;
    }
}
