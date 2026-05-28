using AuditNow.Core;
using AuditNow.Core.Infrastructure;


using Nop.Services.Installation;
using System.Globalization;
using AuditNow.Core.Data;
using AuditNow.Data;
using AuditNow.Core.Models;

namespace AuditNow.Services.Installation;
/// <summary>
/// Installation service
/// </summary>
public partial class InstallationService : IInstallationService
{
    protected readonly IDataProvider mAxiosDataProvider;
    protected readonly IAxiosFileProvider mFileProvider;
    protected readonly IRepository<Account> mAccountRepository;


    protected readonly IDbContext mDbContext;
    protected readonly IWebHelper mWebHelper;

    #region Ctor
    public InstallationService(IDataProvider axiosDataProvider,
                               IAxiosFileProvider fileProvider,
                               IRepository<Account> accountRepository)
    {
        mAxiosDataProvider = axiosDataProvider;
        mFileProvider = fileProvider;
        mAccountRepository = accountRepository;
    }
    #endregion

    #region Utilities
    //protected virtual async Task<T> InsertInstallationDataAsync<T>(T entity) where T : BaseEntity
    //{
    //    return await mAxiosDataProvider.InsertEntityAsync(entity);
    //}

    ///// <returns>A task that represents the asynchronous operation</returns>
    //protected virtual async Task InsertInstallationDataAsync<T>(params T[] entities) where T : BaseEntity
    //{
    //    await mAxiosDataProvider.BulkInsertEntitiesAsync(entities);
    //}

    /// <returns>A task that represents the asynchronous operation</returns>
    protected virtual async Task InsertInstallationDataAsync<T>(IList<T> entities) where T : BaseEntity
    {
        if(!entities.Any())
            return;

        await InsertInstallationDataAsync(entities.ToArray());
    }

    /// <returns>A task that represents the asynchronous operation</returns>
    //protected virtual async Task UpdateInstallationDataAsync<T>(T entity) where T : BaseEntity
    //{
    //    await mAxiosDataProvider.UpdateEntityAsync(entity);
    //}

    /// <returns>A task that represents the asynchronous operation</returns>
    //protected virtual async Task UpdateInstallationDataAsync<T>(IList<T> entities) where T : BaseEntity
    //{
    //    if(!entities.Any())
    //        return;

    //    foreach(var entity in entities)
    //        await mAxiosDataProvider.UpdateEntityAsync(entity);
    //}

    /// <returns>A task that represents the asynchronous operation</returns>
    #endregion

    #region Methods
    /// <summary>
    /// Install required data
    /// </summary>
    /// <param name="defaultUserEmail">Default user email</param>
    /// <param name="defaultUserPassword">Default user password</param>
    /// <param name="languagePackInfo">Language pack info</param>
    /// <param name="regionInfo">RegionInfo</param>
    /// <param name="cultureInfo">CultureInfo</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    public virtual async Task InstallRequiredDataAsync(string defaultUserEmail, string defaultUserPassword, (string languagePackDownloadLink, int languagePackProgress) languagePackInfo, RegionInfo regionInfo, CultureInfo cultureInfo)
    {
        await Task.CompletedTask;
    }
    /// <summary>
    /// Install required data
    /// </summary>
    /// <param name="defaultUserEmail">Default user email</param>
    /// <param name="defaultUserPassword">Default user password</param>
    /// <param name="languagePackInfo">Language pack info</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    public virtual async Task InstallRequiredDataAsync(string defaultUserEmail, string defaultUserPassword)
    {
        //await InstallBranchesAsync();
        await InstallCountryDataAsync();
        await InstallProvinceDataAsync();
        //await InstallLocationDataAsync();
        //await InstallMunicipalityDataAsync();
        //await InstallPermissionCategoryDataAsync();
        //await InstallPermissionActionAsync();
        //await InstallPermissionRecordAsync();
        //await InstallGroupDataAsync();
    }
    /// <summary>
    /// Install sample data
    /// </summary>
    /// <param name="defaultUserEmail">Default user email</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    public virtual async Task InstallSampleDataAsync(string defaultUserEmail)
    {
        await Task.CompletedTask;
    }
    /// <summary>
    /// Installs country data
    /// </summary>
    /// <returns></returns>
    protected virtual async Task InstallCountryDataAsync()
    {
        try
        {
            //    List<Country> tCountries = new();
            //    foreach(var tISO3166Country in ISO3166.GetCollection())
            //    {
            //        Country tCountry = new Country();
            //        tCountry.Name = tISO3166Country.Name;
            //        tCountry.A2 = tISO3166Country.Alpha2;
            //        tCountry.A3 = tISO3166Country.Alpha3;
            //        tCountry.ISO = tISO3166Country.NumericCode;
            //        tCountry.DialingCodes = tISO3166Country.DialCodes != null ? tISO3166Country.DialCodes[0] : String.Empty;
            //        tCountry.SyncTS = DateTimeOffset.UtcNow.Ticks;

            //        tCountries.Add(tCountry);
            //    }

            //    await InsertInstallationDataAsync(tCountries);
            await Task.CompletedTask;
        }
        catch
        {
            // ignore
            //throw new Exception(ex.Message, ex.InnerException);
        }
    }

    public virtual async Task InstallProvinceDataAsync()
    {
        //if(mProvinceRepository.Table.Any())
        //    return;

        //List<Province> tProvinces = new()
        //{
        //    new Province {Id = 1, CountryId = 207, Code = "EC",  Name = "Eastern Cape",     SyncTS = DateTimeOffset.UtcNow.Ticks },
        //    new Province {Id = 2, CountryId = 207, Code = "FS",  Name = "Free State",       SyncTS = DateTimeOffset.UtcNow.Ticks },
        //    new Province {Id = 3, CountryId = 207, Code = "GP",  Name = "Gauteng",          SyncTS = DateTimeOffset.UtcNow.Ticks },
        //    new Province {Id = 4, CountryId = 207, Code = "KZN", Name = "KwaZulu-Natal",    SyncTS = DateTimeOffset.UtcNow.Ticks },
        //    new Province {Id = 5, CountryId = 207, Code = "LP",  Name = "Limpopo",          SyncTS = DateTimeOffset.UtcNow.Ticks },
        //    new Province {Id = 6, CountryId = 207, Code = "MP",  Name = "Mpumalanga",       SyncTS = DateTimeOffset.UtcNow.Ticks },
        //    new Province {Id = 7, CountryId = 207, Code = "NC",  Name = "North West",       SyncTS = DateTimeOffset.UtcNow.Ticks },
        //    new Province {Id = 8, CountryId = 207, Code = "NW",  Name = "Northern Cape",    SyncTS = DateTimeOffset.UtcNow.Ticks },
        //    new Province {Id = 9, CountryId = 207, Code = "WC",  Name = "Western Cape",     SyncTS = DateTimeOffset.UtcNow.Ticks }
        //};

        //await InsertInstallationDataAsync(tProvinces);
        await Task.CompletedTask;
    }

    /*
    public virtual async Task InstallLocationDataAsync()
    {
        if(mLocationRepository.Table.Any())
            return;

        try
        {
            // Read from SQL Server database
            mDbContext.Database.SetCommandTimeout(0);
            var tLocations = mDbContext.Locations
                .FromSql($"EXECUTE dbo.sp_Locations").ToList();

            if(tLocations.Any())
            {
                var tLocationsToInsert = tLocations.Select(location => new Location
                {
                    Name = location.Name,
                    ProvinceId = location.ProvinceId,
                    Latitude = location.Latitude,
                    Longitude = location.Longitude,
                    SyncTS = DateTimeOffset.UtcNow.Ticks
                }).ToList();

                // Load to other database (PostgreSQL)
                await InsertInstallationDataAsync(tLocationsToInsert);
            }
        }
        catch(Exception ex)
        {
            throw new Exception(ex.Message);
        }
    }

    public virtual async Task InstallMunicipalityDataAsync()
    {
        if(mMunicipalityRepository.Table.Any())
            return;

        try
        {
            // Read from SQL Server database
            mDbContext.Database.SetCommandTimeout(0);
            var tMunicipalities = mDbContext.Municipalities
                .FromSql($"EXECUTE dbo.sp_Municipalities").ToList();

            if(tMunicipalities.Any())
            {
                var tMunicipalitiesToInsert = tMunicipalities.Select(municipality => new Municipality
                {
                    Name = municipality.Name,
                    ProvinceId = municipality.ProvinceId,
                    Code = municipality.Code,
                    Seat = municipality.Seat,
                    District = municipality.District,
                    SyncTS = DateTimeOffset.UtcNow.Ticks
                }).ToList();

                // Load to other database (PostgreSQL)
                await InsertInstallationDataAsync(tMunicipalitiesToInsert);
            }
        }
        catch(Exception ex)
        {
            throw new Exception(ex.Message);
        }
    }
    

    public virtual async Task InstallPermissionCategoryDataAsync()
    {
        if(mPermissionCategoryRepository.Table.Any())
            return;

        try
        {
            List<PermissionCategory> tPermissionCategories =  new List<PermissionCategory>
            {
                new PermissionCategory 
                {
                    Code = "SYS",
                    Name = "System", 
                    Description = "System permissions",
                    SyncTS = DateTimeOffset.UtcNow.Ticks 
                },
                new PermissionCategory 
                { 
                    Code = "CFG",
                    Name = "Configuration", 
                    Description = "Configuration permissions",
                    SyncTS = DateTimeOffset.UtcNow.Ticks 
                },
                new PermissionCategory 
                { 
                    Code = "CAT",
                    Name = "Catalog", 
                    Description = "Catalog permissions",
                    SyncTS = DateTimeOffset.UtcNow.Ticks 
                },
                new PermissionCategory 
                { 
                    Code = "SALE",
                    Name = "Sales", 
                    Description = "Sales permissions",
                    SyncTS = DateTimeOffset.UtcNow.Ticks 
                },
                new PermissionCategory 
                { 
                    Code = "CUST",
                    Name = "Customers", 
                    Description = "Customers permissions",
                    SyncTS = DateTimeOffset.UtcNow.Ticks 
                },
                new PermissionCategory 
                { 
                    Code = "PROM",
                    Name = "Promotions", 
                    Description = "Promotions permissions",
                    SyncTS = DateTimeOffset.UtcNow.Ticks 
                },
                new PermissionCategory 
                { 
                    Code = "CMS",
                    Name = "Content", 
                    Description = "Content permissions",
                    SyncTS = DateTimeOffset.UtcNow.Ticks 
                },
                new PermissionCategory 
                { 
                    Code = "RPRT",
                    Name = "Reports", 
                    Description = "Reports permissions",
                    SyncTS = DateTimeOffset.UtcNow.Ticks 
                },
                new PermissionCategory 
                { 
                    Code = "ACCT",
                    Name = "Access control",
                    Description = "Access control permissions",
                    SyncTS = DateTimeOffset.UtcNow.Ticks 
                },
                new PermissionCategory 
                { 
                    Code = "STTS",
                    Name = "Settings", 
                    Description = "Settings permissions",
                    SyncTS = DateTimeOffset.UtcNow.Ticks 
                }          
            };

            // Load to other database (PostgreSQL)
            await InsertInstallationDataAsync(tPermissionCategories);
        }
        catch(Exception ex)
        {
            throw new Exception(ex.Message);
        }
    }

    public virtual async Task InstallPermissionActionAsync()
    {
        if(mPermissionActionRepository.Table.Any())
            return;

        try
        {
            List<PermissionAction> tPermissionActions = new List<PermissionAction>
            {
                new PermissionAction
                {
                    Code = "LIST",
                    Name = PermissionActionName.List,
                    Description = "List permission",
                    SyncTS = DateTimeOffset.UtcNow.Ticks 
                },
                new PermissionAction
                {
                    Code = "CRTE",
                    Name = PermissionActionName.Create,
                    Description = "Create permission",
                    SyncTS = DateTimeOffset.UtcNow.Ticks 
                },
                new PermissionAction
                {
                    Code = "EDIT",
                    Name = PermissionActionName.Edit,
                    Description = "Edit permission",
                    SyncTS = DateTimeOffset.UtcNow.Ticks 
                },
                new PermissionAction
                {
                    Code = "DELT",
                    Name = PermissionActionName.Delete,
                    Description = "Delete permission",
                    SyncTS = DateTimeOffset.UtcNow.Ticks 
                },
                new PermissionAction
                {
                    Code = "XPRT",
                    Name = PermissionActionName.Export,
                    Description = "Export permission",
                    SyncTS = DateTimeOffset.UtcNow.Ticks 
                },
                new PermissionAction
                {
                    Code = "MPRT",
                    Name = PermissionActionName.Import,
                    Description = "Import permission",
                    SyncTS = DateTimeOffset.UtcNow.Ticks 
                },
                new PermissionAction
                {
                    Code = "PRNT",
                    Name = PermissionActionName.Print,
                    Description = "Print permission",
                    SyncTS = DateTimeOffset.UtcNow.Ticks 
                },
                new PermissionAction
                {
                    Code = "DNLD",
                    Name = PermissionActionName.Download,
                    Description = "Download permission",
                    SyncTS = DateTimeOffset.UtcNow.Ticks 
                },
                new PermissionAction
                {
                    Code = "UPLD",
                    Name = "Upload",
                    Description = "Upload permission",
                    SyncTS = DateTimeOffset.UtcNow.Ticks 
                },
                new PermissionAction
                {
                    Code = "APPR",
                    Name = PermissionActionName.Approve,
                    Description = "Approve permission",
                    SyncTS = DateTimeOffset.UtcNow.Ticks 
                },
                new PermissionAction
                {
                    Code = "RJCT",
                    Name = PermissionActionName.Reject,
                    Description = "Reject permission",
                    SyncTS = DateTimeOffset.UtcNow.Ticks 
                },
                new PermissionAction
                {
                    Code = "REVW",
                    Name = PermissionActionName.Review,
                    Description = "Review permission",
                    SyncTS = DateTimeOffset.UtcNow.Ticks 
                },
                new PermissionAction
                {
                    Code = "CFRM",
                    Name = PermissionActionName.Confirm,
                    Description = "Confirm permission",
                    SyncTS = DateTimeOffset.UtcNow.Ticks 
                },
                new PermissionAction
                {
                    Code = "CNCL",
                    Name =PermissionActionName.Cancel,
                    Description = "Cancel permission"
                }
            };

            // Load to other database (PostgreSQL)
            await InsertInstallationDataAsync(tPermissionActions);
        }
        catch(Exception ex)
        {
            throw new Exception(ex.Message);
        }

    }
    
    public virtual async Task InstallGroupDataAsync()
    {
        if(mGroupRepository.Table.Any())
            return;

        try
        {
            List<Group> tGroups = new List<Group>
            {
                new Group
                {
                    Code = "ADM",
                    Name = "Administrators", 
                    Description = "Administrators group",
                    SyncTS = DateTimeOffset.UtcNow.Ticks 
                },
                new Group
                {
                    Code = "USR",
                    Name = "Users", 
                    Description = "Users group",
                    SyncTS = DateTimeOffset.UtcNow.Ticks 
                }
            };

            // Load to other database (PostgreSQL)
            await InsertInstallationDataAsync(tGroups);
        }
        catch(Exception ex)
        {
            throw new Exception(ex.Message);
        }
    }

    public virtual async Task InstallPermissionRecordAsync()
    {
        if(mPermissionRecordRepository.Table.Any())
            return;

        try
        {
            List<PermissionRecord> tPermissionRecords = new List<PermissionRecord>
            {
                new PermissionRecord
                {
                    Name = "System.ClearCache",
                    Description = "Clear Cache Permission",
                    PermissionCategoryId = 1,
                    SyncTS = DateTimeOffset.UtcNow.Ticks
                },
                new PermissionRecord
                {
                    Name = "System.Restart.Application",
                    Description = "Restart Application Permission",
                    PermissionCategoryId = 1,
                    SyncTS = DateTimeOffset.UtcNow.Ticks
                },
                new PermissionRecord
                {
                    Name = "System.Databas.Backup",
                    Description = "Database Backup Permission",
                    PermissionCategoryId = 1,
                    SyncTS = DateTimeOffset.UtcNow.Ticks
                },
                new PermissionRecord
                {
                    Name = "Configuration.Scanner.BaudRate",
                    Description = "Scanner Baud Rate Permission",
                    PermissionCategoryId = 2,
                    SyncTS = DateTimeOffset.UtcNow.Ticks
                },
                new PermissionRecord
                {
                    Name = "Configuration.Scanner.Type",
                    Description = "Scanner Type Permission",
                    PermissionCategoryId = 2,
                    SyncTS = DateTimeOffset.UtcNow.Ticks
                },
                new PermissionRecord
                {
                    Name = "Configuration.Scanner.LookupFile",
                    Description = "Scanner Lookup File Permission",
                    PermissionCategoryId = 2,
                    SyncTS = DateTimeOffset.UtcNow.Ticks
                },
            };

            // Load to other database (PostgreSQL)
            await InsertInstallationDataAsync(tPermissionRecords);
        }
        catch(Exception ex)
        {
            throw new Exception(ex.Message);
        }

    }
    */

    #endregion
}
