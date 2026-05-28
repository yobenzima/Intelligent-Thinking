using AuditNow.Core;
using AuditNow.Core.Data;
using AuditNow.Core.Domain.Common;
using AuditNow.Core.GuardClauses;
using AuditNow.Core.Infrastructure;
using AuditNow.Data.Mapping;
using AuditNow.Data.Migrations;


using FluentMigrator;

using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.EntityFrameworkCore.Storage;

using System;
using System.Collections.Generic;
using System.Data.Common;

using System.Linq;
using System.Linq.Expressions;
using System.Runtime.Intrinsics.X86;

namespace AuditNow.Data;

/// <summary>
/// Represents SQL Server data provider
/// </summary>
public partial class SqlServerDataProvider : BaseDataProvider, IDataProvider
{
    #region Utilities

    /// <summary>
    /// Gets the connection string builder
    /// </summary>
    /// <returns>The connection string builder</returns>
    protected static SqlConnectionStringBuilder GetConnectionStringBuilder()
    {
        var tConnectionString = DataSettingsManager.LoadSettings().ConnectionString;

        return new SqlConnectionStringBuilder(tConnectionString);
    }

    /// <summary>
    /// Gets a connection to the database for a current data provider
    /// </summary>
    /// <param name="connectionString">Connection string</param>
    /// <returns>Connection to a database</returns>
    protected override DbConnection GetInternalDbConnection(string connectionString)
    {
        Guard.Against.Null(connectionString, nameof(connectionString));

        return new SqlConnection(connectionString);
    }
    #endregion

    #region Methods

    /// <summary>
    /// Initialize database
    /// </summary>
    public virtual void InitializeDatabase()
    {
        var tMigrationManager = EngineContext.Current.Resolve<IMigrationManager>();
        var tTargetAssembly = typeof(AuditNowDbStartup).Assembly;
        tMigrationManager.ApplyUpMigrations(tTargetAssembly);

        var tTypeFinder = Singleton<ITypeFinder>.Instance;
        var tAssemblies = tTypeFinder.FindClassesOfType<MigrationBase>()
            .Select(t => t.Assembly)
            .Where(assembly => !assembly.FullName?.Contains("FluentMigrator.Runner") ?? false)
            .Distinct()
            .ToArray();

        // Mark update migrations as applied
        foreach(var tAssembly in tAssemblies)
            tMigrationManager.ApplyUpMigrations(tAssembly, MigrationProcessType.Update, true);
    }

    /// <summary>
    /// Get a support database parameter object (used by stored procedures)
    /// </summary>
    /// <returns>Parameter</returns>
    public virtual DbParameter GetParameter()
    {
        return new SqlParameter();
    }

    public TEntity InsertEntity<TEntity>(TEntity entity) where TEntity : BaseEntity
    {
        throw new NotImplementedException();
    }

    public Task UpdateEntityAsync<TEntity>(TEntity entity) where TEntity : BaseEntity
    {
        throw new NotImplementedException();
    }

    public void UpdateEntity<TEntity>(TEntity entity) where TEntity : BaseEntity
    {
        throw new NotImplementedException();
    }

    public Task DeleteEntityAsync<TEntity>(TEntity entity) where TEntity : BaseEntity
    {
        throw new NotImplementedException();
    }

    public void DeleteEntity<TEntity>(TEntity entity) where TEntity : BaseEntity
    {
        throw new NotImplementedException();
    }

    public Task BulkDeleteEntitiesAsync<TEntity>(IList<TEntity> entities) where TEntity : BaseEntity
    {
        throw new NotImplementedException();
    }

    public void BulkDeleteEntities<TEntity>(IList<TEntity> entities) where TEntity : BaseEntity
    {
        throw new NotImplementedException();
    }

    public Task<int> BulkDeleteEntitiesAsync<TEntity>(Expression<Func<TEntity, bool>> predicate) where TEntity : BaseEntity
    {
        throw new NotImplementedException();
    }

    public int BulkDeleteEntities<TEntity>(Expression<Func<TEntity, bool>> predicate) where TEntity : BaseEntity
    {
        throw new NotImplementedException();
    }

    public Task BulkInsertEntitiesAsync<TEntity>(IEnumerable<TEntity> entities) where TEntity : BaseEntity
    {
        throw new NotImplementedException();
    }

    public void BulkInsertEntities<TEntity>(IEnumerable<TEntity> entities) where TEntity : BaseEntity
    {
        throw new NotImplementedException();
    }
    /// <summary>
    /// Gets the name of a foreign key
    /// </summary>
    /// <param name="foreignTable">Foreign key table</param>
    /// <param name="foreignColumn">Foreign key column name</param>
    /// <param name="primaryTable">Primary table</param>
    /// <param name="primaryColumn">Primary key column name</param>
    /// <returns>Name of a foreign key</returns>
    public virtual string CreateForeignKeyName(string foreignTable, string foreignColumn, string primaryTable, string primaryColumn)
    {
        return $"FK_{foreignTable}_{foreignColumn}_{primaryTable}_{primaryColumn}";
    }
    /// <summary>
    /// Gets the name of an index
    /// </summary>
    /// <param name="targetTable">Target table name</param>
    /// <param name="targetColumn">Target column name</param>
    /// <returns>Name of an index</returns>
    public string GetIndexName(string targetTable, string targetColumn)
    {
        return $"IX_{targetTable}_{targetColumn}";
    }

    public IQueryable<TEntity> GetTable<TEntity>() where TEntity : BaseEntity
    {
        throw new NotImplementedException();
    }

    public virtual Task<int?> GetTableIdentAsync<TEntity>() where TEntity : BaseEntity
    {
        using var tCurrentConnection = GetInternalDbConnection(GetCurrentConnectionString()) as SqlConnection; ;
        var tTableName = AuditNowMappingSchema.GetEntityDescriptor(typeof(TEntity));

        var tCommandText = $"SELECT IDENT_CURRENT('[{tTableName}]') as Value";
        var tSqlCommand = new SqlCommand(tCommandText, tCurrentConnection);
        var tResult = (int?)tSqlCommand.ExecuteScalar();

        return Task.FromResult<int?>(tResult.HasValue ? Convert.ToInt32(tResult) : 1);
    }
    /// <summary>
    /// Checks if database exists (by trying to connect to it)
    /// </summary>
    /// <returns></returns>
    public async Task<bool> DatabaseExistsAsync()
    {
        try
        {
            await using var tConnection = GetInternalDbConnection(GetCurrentConnectionString());

            // Just try to connect
            await tConnection.OpenAsync();

            return true;
        }
        catch
        {
            return false;
        }
    }
    /// <summary>
    /// Checks if database exists (by trying to connect to it)
    /// </summary>
    /// <returns></returns>
    public bool DatabaseExists()
    {
        try
        {
            using var tConnection = GetInternalDbConnection(GetCurrentConnectionString());

            // Just try to connect
            tConnection.OpenAsync();

            return true;
        }
        catch
        {
            return false;
        }
    }

    public virtual async Task BackupDatabaseAsync(string fileName)
    {
        using var tCurrentConnection = GetInternalDbConnection(GetCurrentConnectionString()) as SqlConnection;
        var tCommandText = $"BACKUP DATABASE [{tCurrentConnection?.Database}] TO DISK = '{fileName}' WITH FORMAT";
        var tSqlCommand = new SqlCommand(tCommandText, tCurrentConnection);
        await tSqlCommand.ExecuteNonQueryAsync();
    }

    public virtual async Task RestoreDatabaseAsync(string backupFileName)
    {
        using var tCurrentConnection = GetInternalDbConnection(GetCurrentConnectionString()) as SqlConnection;
        var tCommandText = string.Format(
            "DECLARE @ErrorMessage NVARCHAR(4000)\n" +
            "ALTER DATABASE [{0}] SET OFFLINE WITH ROLLBACK IMMEDIATE\n" +
            "BEGIN TRY\n" +
            "RESTORE DATABASE [{0}] FROM DISK = '{1}' WITH REPLACE\n" +
            "END TRY\n" +
            "BEGIN CATCH\n" +
            "SET @ErrorMessage = ERROR_MESSAGE()\n" +
            "END CATCH\n" +
            "ALTER DATABASE [{0}] SET MULTI_USER WITH ROLLBACK IMMEDIATE\n" +
            "IF (@ErrorMessage is not NULL)\n" +
            "BEGIN\n" +
            "RAISERROR (@ErrorMessage, 16, 1)\n" +
            "END",
            tCurrentConnection?.Database,
            backupFileName);

        var tSqlCommand = new SqlCommand(tCommandText, tCurrentConnection);
        await tSqlCommand.ExecuteNonQueryAsync();
    }
    /// <summary>
    /// Re-index database tables (if supported)
    /// </summary>
    /// <returns>A task that represents the asynchronous operation</returns>
    public virtual async Task ReIndexTablesAsync()
    {
        using var tCurrentConnection = GetInternalDbConnection(GetCurrentConnectionString()) as SqlConnection;
        var tCommandText = $@"
                    DECLARE @TableName sysname 
                    DECLARE cur_reindex CURSOR FOR
                    SELECT table_name
                    FROM [{tCurrentConnection?.Database}].INFORMATION_SCHEMA.TABLES
                    WHERE table_type = 'base table'
                    OPEN cur_reindex
                    FETCH NEXT FROM cur_reindex INTO @TableName
                    WHILE @@FETCH_STATUS = 0
                        BEGIN
                            exec('ALTER INDEX ALL ON [' + @TableName + '] REBUILD')
                            FETCH NEXT FROM cur_reindex INTO @TableName
                        END
                    CLOSE cur_reindex
                    DEALLOCATE cur_reindex";

        var tSqlCommand = new SqlCommand(tCommandText, tCurrentConnection);
        await tSqlCommand.ExecuteNonQueryAsync();
    }

    public string BuildConnectionString(IAxiosConnectionStringInfo axiosConnectionString)
    {
        Guard.Against.Null(axiosConnectionString, nameof(axiosConnectionString));

        var tBuilder = new SqlConnectionStringBuilder
        {
            DataSource = axiosConnectionString.ServerName,
            InitialCatalog = axiosConnectionString.DatabaseName,
            PersistSecurityInfo = false,
            IntegratedSecurity = axiosConnectionString.IntegratedSecurity,
            TrustServerCertificate = true,
        };

        if(!axiosConnectionString.IntegratedSecurity)
        {
            tBuilder.UserID = axiosConnectionString.Username;
            tBuilder.Password = axiosConnectionString.Password;
        }

        return tBuilder.ConnectionString;
    }

    public async Task SetTableIdentAsync<TEntity>(int ident) where TEntity : BaseEntity
    {
        using var tCurrentConnection = GetInternalDbConnection(GetCurrentConnectionString()) as SqlConnection; ;
        var tTableName = AuditNowMappingSchema.GetEntityDescriptor(typeof(TEntity));

        var tCommandText = $"DBCC CHECKIDENT([{tTableName}], RESEED, {ident})";
        var tSqlCommand = new SqlCommand(tCommandText, tCurrentConnection);
        await tSqlCommand.ExecuteNonQueryAsync();
    }

    public Task<IDictionary<int, string>> GetFieldHashesAsync<TEntity>(Expression<Func<TEntity, bool>> predicate, Expression<Func<TEntity, int>> keySelector, Expression<Func<TEntity, object>> fieldSelector) where TEntity : BaseEntity
    {
        throw new NotImplementedException();
    }

    public Task<int> ExecuteNonQueryAsync(string sql, params DbParameter[] dataParameters)
    {
        throw new NotImplementedException();
    }

    public Task<IList<T>> QueryProcAsync<T>(string procedureName, params DbParameter[] parameters)
    {
        throw new NotImplementedException();
    }

    public Task<IList<T>> QueryAsync<T>(string sql, params DbParameter[] parameters)
    {
        throw new NotImplementedException();
    }

    public Task TruncateAsync<TEntity>(bool resetIdentity = false) where TEntity : BaseEntity
    {
        throw new NotImplementedException();
    }

    public virtual string CreateDatabase(string collation, int numberOfConnectionTries = 10)
    {
        try
        {
            var tConnectionString = GetCurrentConnectionString();
            var tBuilder = new SqlConnectionStringBuilder(tConnectionString);
            var tDatabaseName = tBuilder.InitialCatalog;
            // Create a connection to the 'master' database - this always exists and is a container for databases that get created in Microsoft SQL Server
            tBuilder.InitialCatalog = "master";
            var tMasterConnectionStr = tBuilder.ToString();
            var tQuery = $"CREATE DATABASE [{tDatabaseName}]";
            if(!String.IsNullOrEmpty(collation))
                tQuery = $"{tQuery} COLLATE {collation}";

            using(var tConnection = new SqlConnection(tMasterConnectionStr))
            {
                tConnection.Open();
                using(var tCmd = new SqlCommand(tQuery, tConnection))
                    tCmd.ExecuteNonQuery();
            }

            // Test database creating by trying to connect
            if(numberOfConnectionTries <= 0)
                return String.Empty;

            for(int i = 0; i < numberOfConnectionTries; i++)
            {
                if(i == numberOfConnectionTries - 1)
                    throw new Exception("Unable to connect to the new database. Please try one more time!");
                if(!SqlServerDatabaseExists(tConnectionString))
                    Thread.Sleep(1000);
                else
                    break;
            }

            return String.Empty;
        }
        catch(Exception ex)
        {
            return $"Database Creation Error {ex.Message}";
        }
    }

    protected virtual bool SqlServerDatabaseExists(string connectionString)
    {
        try
        {
            //just try to connect
            using(var conn = new SqlConnection(connectionString))
                conn.Open();

            return true;
        }
        catch
        {
            return false;
        }
    }
    #endregion

    #region Properties

    /// <summary>
    /// Gets a value indicating whether this data provider supports backup
    /// </summary>
    public virtual bool BackupSupported => true;

    /// <summary>
    /// Gets a maximum length of the data for HASHBYTES functions, returns 0 if HASHBYTES function is not supported
    /// </summary>
    public virtual int SupportedLengthOfBinaryHash => 8000; //for SQL Server 2008 and above HASHBYTES function has a limit of 8000 characters.

    #endregion
}