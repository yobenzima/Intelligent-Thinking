using AuditNow.Core.Common;
using AuditNow.Core.Models;
using AuditNow.Core.Models.ViewModels.Dropdowns;
using AuditNow.Core.Models.ViewModels.Miscellaneous;
using AuditNow.Data;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace AuditNow.Services.Dropdowns;

/// <summary>
/// Executes stored procedures to retrieve select field types for dropdowns in the UI. 
/// This service provides methods to get select field types for accounts, auditors, contacts, site audits, and sites. 
/// Each method executes a specific stored procedure and returns the results as a list of view models. 
/// The service uses Entity Framework Core to interact with the database context and ensures that the data is retrieved efficiently without tracking changes.
/// </summary>
public class DropdownHelperService
{
    private readonly AuditNowDbContext mDbContext;
    private readonly SqlServerOverridesOptions mSqlServerOverridesOptions;

    public DropdownHelperService(
        AuditNowDbContext dbContext,
        IOptions<SqlServerOverridesOptions> sqlServerOverridesOptions)
    {
        mDbContext = dbContext;
        mSqlServerOverridesOptions = sqlServerOverridesOptions.Value;
    }

    public async Task<IEnumerable<AccountSelectFieldTypesViewModel>> GetAccountSelectFieldTypesAsync()
    {
        var tPreviousTimeout = mDbContext.Database.GetCommandTimeout();
        mDbContext.Database.SetCommandTimeout(mSqlServerOverridesOptions.CommandTimeout);

        try
        {
            return await mDbContext
              .AccountSelectFieldTypes
              .FromSqlRaw("EXEC sproc_AccountSelectFieldTypes")
              .AsNoTracking()
              .ToListAsync();
        }
        finally
        {
            mDbContext.Database.SetCommandTimeout(tPreviousTimeout);
        }
    }

    public async Task<IEnumerable<AuditorSelectFieldTypeViewModel>> GetAuditorSelectFieldTypesAsync()
    {
        var tPreviousTimeout = mDbContext.Database.GetCommandTimeout();
        mDbContext.Database.SetCommandTimeout(mSqlServerOverridesOptions.CommandTimeout);

        try
        {
            return await mDbContext
              .AuditorSelectFieldTypes
              .FromSqlRaw("EXEC sproc_AuditorSelectFieldType")
              .AsNoTracking()
              .ToListAsync();
        }
        finally
        {
            mDbContext.Database.SetCommandTimeout(tPreviousTimeout);
        }
    }

    public async Task<IEnumerable<ContactSelectFieldTypeViewModel>> GetContactSelectFieldTypesAsync()
    {
        var tPreviousTimeout = mDbContext.Database.GetCommandTimeout();
        mDbContext.Database.SetCommandTimeout(mSqlServerOverridesOptions.CommandTimeout);

        try
        {
            return await mDbContext
                .ContactSelectFieldTypes
                .FromSqlRaw("EXEC sproc_ContactSelectFieldType")
                .AsNoTracking()
                .ToListAsync();
        }
        finally
        {
            mDbContext.Database.SetCommandTimeout(tPreviousTimeout);
        }
    }

    public async Task<IEnumerable<SiteAuditSelectFieldTypeViewModel>> GetSiteAuditSelectFieldTypesAsync()
    {
        var tPreviousTimeout = mDbContext.Database.GetCommandTimeout();
        mDbContext.Database.SetCommandTimeout(mSqlServerOverridesOptions.CommandTimeout);

        try
        {
            return await mDbContext
                .SiteAuditSelectFieldTypes
                .FromSqlRaw("EXEC sproc_SiteAuditSelectFieldType")
                .AsNoTracking()
                .ToListAsync();
        }
        finally
        {
            mDbContext.Database.SetCommandTimeout(tPreviousTimeout);
        }
    }

    public async Task<IEnumerable<SiteSelectFieldTypeViewModel>> GetSiteSelectFieldTypesAsync()
    {
        var tPreviousTimeout = mDbContext.Database.GetCommandTimeout();
        mDbContext.Database.SetCommandTimeout(mSqlServerOverridesOptions.CommandTimeout);

        try
        {
            return await mDbContext
                .SiteSelectFieldTypes
                .FromSqlRaw("EXEC sproc_SiteSelectFieldType")
                .AsNoTracking()
                .ToListAsync();
        }
        finally
        {
            mDbContext.Database.SetCommandTimeout(tPreviousTimeout);
        }
    }

    public async Task<IEnumerable<HandheldViewModel>> GetHandheldsForComboAsync()
    {
        var tPreviousTimeout = mDbContext.Database.GetCommandTimeout();
        mDbContext.Database.SetCommandTimeout(mSqlServerOverridesOptions.CommandTimeout);

        try
        {
            return await mDbContext
                .HandheldViewModels
                .FromSqlRaw("EXEC sproc_HandheldSelectAllPopulateCombo")
                .AsNoTracking()
                .ToListAsync();
        }
        finally
        {
            mDbContext.Database.SetCommandTimeout(tPreviousTimeout);
        }
    }

    public async Task<IEnumerable<ResponsiblePersonViewModel>> GetResponsiblePersonsAsync()
    {
        var tPreviousTimeout = mDbContext.Database.GetCommandTimeout();
        mDbContext.Database.SetCommandTimeout(mSqlServerOverridesOptions.CommandTimeout);

        try
        {

            return await mDbContext
                .ResponsiblePersonViewModels
                .FromSqlRaw("EXEC sproc_ResponsiblePersonSelectPopulateCombo")
                .AsNoTracking()
                .ToListAsync();
        }
        finally
        {
            mDbContext.Database.SetCommandTimeout(tPreviousTimeout);
        }
    }

    public async Task<IEnumerable<UserManagerViewModel>> GetUserManagersAsync(int id = 1)
    {
        var tPreviousTimeout = mDbContext.Database.GetCommandTimeout();
        mDbContext.Database.SetCommandTimeout(mSqlServerOverridesOptions.CommandTimeout);

        try
        {
            var tUserManagers = await mDbContext
                .UserManagerViewModels
                .FromSqlRaw("EXEC sproc_UserSelectManagersForCombo @UserID = {0}", id)
                .AsNoTracking()
                .ToListAsync();

            return tUserManagers;
        }
        finally
        {
            mDbContext.Database.SetCommandTimeout(tPreviousTimeout);
        }
    }

    public async Task<IEnumerable<UserHandheldProfilesViewModel>> GetUserHandheldProfilesAsync()
    {
        var tPreviousTimeout = mDbContext.Database.GetCommandTimeout();
        mDbContext.Database.SetCommandTimeout(mSqlServerOverridesOptions.CommandTimeout);

        try
        {
            return await mDbContext
                .UserHandheldProfilesViewModels
                .FromSqlRaw("EXEC sproc_UserSelectHandheldProfilesForCombo")
                .AsNoTracking()
                .ToListAsync();
        }
        finally
        {
            mDbContext.Database.SetCommandTimeout(tPreviousTimeout);
        }
    }

    public async Task<IEnumerable<UnitTypeViewModel>> GetUnitTypesAsync()
    {
        var tPreviousTimeout = mDbContext.Database.GetCommandTimeout();
        mDbContext.Database.SetCommandTimeout(mSqlServerOverridesOptions.CommandTimeout);

        try
        {
            return await mDbContext
                .Set<UnitType>()
                .AsNoTracking()
                .OrderBy(x => x.UnitTypeName)
                .Select(x => new UnitTypeViewModel
                {
                    UnitTypeID = x.UnitTypeID,
                    UnitType = x.UnitTypeName,
                    SymbolForScreen = x.SymbolForScreen,
                    Active = x.Active
                })
                .ToListAsync();
        }
        finally
        {
            mDbContext.Database.SetCommandTimeout(tPreviousTimeout);
        }
    }

    public async Task<IEnumerable<QuestionDropdownViewModel>> GetQuestionsAsync()
    {
        var tPreviousTimeout = mDbContext.Database.GetCommandTimeout();
        mDbContext.Database.SetCommandTimeout(mSqlServerOverridesOptions.CommandTimeout);

        try
        {
            return await mDbContext
                .Question
                .AsNoTracking()
                .OrderBy(x => x.QuestionNumber)
                .Select(x => new QuestionDropdownViewModel
                {
                    QuestionID = x.QuestionID,
                    QuestionNumber = x.QuestionNumber,
                    Question = x.QuestionName ?? string.Empty,
                    ParentQuestionID = x.ParentQuestionID,
                    LinkedQuestionID = x.LinkedQuestionID,
                    Active = x.Active
                })
                .ToListAsync();
        }
        finally
        {
            mDbContext.Database.SetCommandTimeout(tPreviousTimeout);
        }
    }

    public async Task<IEnumerable<ClauseDropdownViewModel>> GetClausesAsync()
    {
        var tPreviousTimeout = mDbContext.Database.GetCommandTimeout();
        mDbContext.Database.SetCommandTimeout(mSqlServerOverridesOptions.CommandTimeout);

        try
        {
            return await mDbContext
                .Clause
                .AsNoTracking()
                .OrderBy(x => x.ClauseNumber)
                .Select(x => new ClauseDropdownViewModel
                {
                    ClauseID = x.ClauseID,
                    ClauseNumber = x.ClauseNumber,
                    ClauseTitle = x.ClauseTitle,
                    Clause = x.ClauseName ?? string.Empty,
                    Active = x.Active
                })
                .ToListAsync();
        }
        finally
        {
            mDbContext.Database.SetCommandTimeout(tPreviousTimeout);
        }
    }
}
