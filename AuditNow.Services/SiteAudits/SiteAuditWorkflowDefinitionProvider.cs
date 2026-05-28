using AuditNow.Core.Models;
using AuditNow.Data;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

using System.Collections.Concurrent;

namespace AuditNow.Services.SiteAudits;

public sealed class SiteAuditWorkflowDefinitionProvider : ISiteAuditWorkflowDefinitionProvider
{
    private readonly AuditNowDbContext mDbContext;
    private readonly ILogger<SiteAuditWorkflowDefinitionProvider> mLogger;
    private readonly ConcurrentDictionary<string, SiteAuditWorkflowDefinitionSnapshot> mCache = new(StringComparer.OrdinalIgnoreCase);
    private readonly SemaphoreSlim mCacheLock = new(1, 1);

    public SiteAuditWorkflowDefinitionProvider(
        AuditNowDbContext dbContext,
        ILogger<SiteAuditWorkflowDefinitionProvider> logger)
    {
        mDbContext = dbContext;
        mLogger = logger;
    }

    public async Task<SiteAuditWorkflowDefinitionSnapshot> GetWorkflowAsync(string systemName = "SiteAudit.Default", CancellationToken cancellationToken = default)
    {
        var tSystemName = string.IsNullOrWhiteSpace(systemName)
            ? "SiteAudit.Default"
            : systemName.Trim();

        if (mCache.TryGetValue(tSystemName, out var tCached))
            return tCached;

        await mCacheLock.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            if (mCache.TryGetValue(tSystemName, out tCached))
                return tCached;

            var tDefinition = await mDbContext.SiteAuditWorkflowDefinition
                .AsNoTracking()
                .Where(x => x.SystemName == tSystemName && x.IsActive)
                .OrderByDescending(x => x.VersionNo)
                .FirstOrDefaultAsync(cancellationToken)
                .ConfigureAwait(false);

            if (tDefinition is null)
                throw new InvalidOperationException($"No active workflow definition found for '{tSystemName}'.");

            var tSteps = await mDbContext.SiteAuditWorkflowStepDefinition
                .AsNoTracking()
                .Where(x => x.WorkflowDefinitionID == tDefinition.WorkflowDefinitionID && x.IsActive)
                .OrderBy(x => x.StepOrder)
                .ToListAsync(cancellationToken)
                .ConfigureAwait(false);

            var tTransitions = await mDbContext.SiteAuditWorkflowTransitionRule
                .AsNoTracking()
                .Where(x => x.WorkflowDefinitionID == tDefinition.WorkflowDefinitionID && x.IsEnabled)
                .ToListAsync(cancellationToken)
                .ConfigureAwait(false);

            var tLevels = await mDbContext.SiteAuditWorkflowLevelDefinition
                .AsNoTracking()
                .Where(x => x.WorkflowDefinitionID == tDefinition.WorkflowDefinitionID && x.IsEnabled)
                .OrderBy(x => x.LevelOrder)
                .ToListAsync(cancellationToken)
                .ConfigureAwait(false);

            var tSnapshot = new SiteAuditWorkflowDefinitionSnapshot
            {
                Definition = tDefinition,
                Steps = tSteps,
                Transitions = tTransitions,
                Levels = tLevels
            };

            mCache[tSystemName] = tSnapshot;

            mLogger.LogInformation(
                "SiteAudit workflow loaded and cached. SystemName={SystemName}, WorkflowDefinitionID={WorkflowDefinitionID}, Steps={StepCount}, Transitions={TransitionCount}, Levels={LevelCount}",
                tSystemName,
                tDefinition.WorkflowDefinitionID,
                tSteps.Count,
                tTransitions.Count,
                tLevels.Count);

            return tSnapshot;
        }
        finally
        {
            mCacheLock.Release();
        }
    }
}
