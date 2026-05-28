using AuditNow.Core.Data;

using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AuditNow.Core;

namespace AuditNow.Data;

public abstract partial class BaseDataProvider
{
    #region Utilities

    /// <summary>
    /// Gets a connection to the database for a current data provider
    /// </summary>
    /// <param name="connectionString">Connection string</param>
    /// <returns>Connection to a database</returns>
    protected abstract DbConnection GetInternalDbConnection(string connectionString);

    /// <summary>
    /// Creates the database connection
    /// </summary>
    protected virtual DbConnection CreateDbConnection()
    {
        return CreateDbConnection(GetCurrentConnectionString());
    }

    /// <summary>
    /// Creates a connection to a database
    /// </summary>
    /// <param name="connectionString">Connection string</param>
    /// <returns>Connection to a database</returns>
    protected virtual DbConnection CreateDbConnection(string? connectionString = null)
    {
        return GetInternalDbConnection(!string.IsNullOrEmpty(connectionString) ? connectionString : GetCurrentConnectionString());
    }

    /// <summary>
    /// Gets scalar value from the database
    /// </summary>
    /// <param name="sql">The text tCommand to run</param>
    /// <param name="parameters">Database parameters</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The first column of the first row in the first result set.
    /// </returns>
    protected virtual async Task<string> GetSqlStringValueAsync(string sql, params DbParameter[] parameters)
    {
        ArgumentException.ThrowIfNullOrEmpty(sql);

        await using var tDbConnection = CreateDbConnection();
        await using var tCommand = tDbConnection.CreateCommand();
        tCommand.Connection = tDbConnection;
        tCommand.CommandText = sql;
        tCommand.Parameters.AddRange(parameters);
        await tDbConnection.OpenAsync();

        var value = await tCommand.ExecuteScalarAsync();

        return value?.ToString() ?? string.Empty;
    }
    #endregion

    /// <summary>
    /// Database connection string
    /// </summary>
    protected static string GetCurrentConnectionString()
    {
        return DataSettingsManager.LoadSettings().ConnectionString;
    }
}

