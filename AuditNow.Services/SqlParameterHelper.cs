using AuditNow.Data;
using AuditNow.Core.GuardClauses;

using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace AuditNow.Services;

public class SqlParameterHelper
{
    private readonly Dictionary<string, SqlParameter[]> mParameterCache = new();
    private readonly AuditNowDbContext mDbContext;
    public SqlParameterHelper(AuditNowDbContext dbContext)
    {
        mDbContext = dbContext;
    }

    /// <summary>
    /// Gets the tParameters of a stored procedure by name using ADO.NET and SqlCommandBuilder.DeriveParameters
    /// </summary>
    /// <param name="procedureName"></param>
    /// <returns></returns>
    private async Task<List<SqlParameter>> GetStoredProcedureParametersAsync(string procedureName)
    {
        // Just get the connection, don't dispose it here since DbContext manages it.
        var tConnection = mDbContext.Database.GetDbConnection();

        using var tCommand = tConnection.CreateCommand();

        tCommand.CommandText = procedureName;
        tCommand.CommandType = CommandType.StoredProcedure;

        // We'll open it if it's not already open, but we won't dispose it.
        if (tConnection.State != ConnectionState.Open)
            await tConnection.OpenAsync();

        /* **** A NOTE ON SqlCommandBuilder.DeriveParameters. Avoid using it if there is a better work around ****
         *          
         * SqlCommandBuilder.DeriveParameters automatically populates the Parameters collection of the SqlCommand
         * with the parameters defined in the stored procedure. This allows us to work with the parameters
         * without manually defining them. It is quite a heavy operation because it has to query the database for the stored procedure metadata, 
         * that is why we cache the results, it's only a performance hit on the first call for each stored procedure. 
         * Subsequent calls will use the cached parameters which are cloned to avoid issues with parameter reuse since SqlParameter instances cannot be reused across multiple commands simultaneously.
         */
        SqlCommandBuilder.DeriveParameters((SqlCommand)tCommand);

        return tCommand.Parameters
                  .Cast<SqlParameter>()
                  .Where(p => p.Direction != ParameterDirection.ReturnValue) // Exclude return value parameter if it exists. ADO.NET adds it by default if the stored procedure has a return value, but we don't need it for our purposes since we're using output parameters for any values we need returned.
                  .Select(p => new SqlParameter
                  {
                      ParameterName = p.ParameterName,
                      SqlDbType = p.SqlDbType,
                      Direction = p.Direction,
                      Size = p.Size
                  })
                  .ToList();
    }
    /// <summary>
    /// Gets the cached parameters for a stored procedure or retrieves them if not cached, 
    /// then clones them to avoid issues with parameter reuse since SqlParameter instances cannot be reused across multiple commands simultaneously
    /// </summary>
    /// <param name="procedureName"></param>
    /// <returns></returns>
    public async Task<SqlParameter[]> GetCachedParametersAsync(string procedureName)
    {
        // Check if parameters for the procedure are already cached
        if (mParameterCache.TryGetValue(procedureName, out var cached))
            return CloneParameters(cached);

        // If not cached, retrieve them and cache them for future use
        var tParameters =
            (await GetStoredProcedureParametersAsync(procedureName))
            .ToArray();

        // Safe to cache since we clone them before use, so they won't be reused across commands simultaneously
        mParameterCache[procedureName] = tParameters;

        // Return a clone of the parameters to avoid issues with parameter reuse since SqlParameter instances cannot be reused across multiple commands simultaneously
        return CloneParameters(tParameters);
    }

    private SqlParameter[] CloneParameters(SqlParameter[] parameters)
    {
        return parameters
            .Select(p => new SqlParameter
            {
                ParameterName = p.ParameterName,
                SqlDbType = p.SqlDbType,
                Direction = p.Direction,
                Size = p.Size
            })
            .ToArray();
    }

    /// <summary>
    /// Builds an EXEC statement using the parameters in the exact order they appear in the provided collection.
    /// Output and input-output parameters are suffixed with OUTPUT.
    /// </summary>
    public static string BuildExecuteSql(string procedureName, IReadOnlyList<SqlParameter> parameters)
    {
        Guard.Against.NullOrWhiteSpace<string>(procedureName, nameof(procedureName), "Procedure name is required.");
        Guard.Against.Null(parameters, nameof(parameters));

        if (parameters.Count == 0)
            return $"EXEC {procedureName}";

        var tPlaceholders = parameters.Select(p =>
        {
            Guard.Against.NullOrWhiteSpace<string>(p.ParameterName, nameof(p.ParameterName), "Stored procedure parameter name cannot be null or empty.");

            var isOutput = p.Direction is ParameterDirection.Output or ParameterDirection.InputOutput;
            return isOutput ? $"{p.ParameterName} OUTPUT" : p.ParameterName;
        });

        return $"EXEC {procedureName} {string.Join(", ", tPlaceholders)}";
    }

    /// <summary>
    /// Executes a stored procedure using parameter-order-safe SQL generated from the parameter list.
    /// </summary>
    public Task<int> ExecuteStoredProcedureAsync(string procedureName, SqlParameter[] parameters)
    {
        var sql = BuildExecuteSql(procedureName, parameters);
        return mDbContext.Database.ExecuteSqlRawAsync(sql, parameters.ToArray());
    }

    /// <summary>
    /// Executes a stored procedure using parameter-order-safe SQL generated from the parameter list.
    /// </summary>
    public int ExecuteStoredProcedure(string procedureName, SqlParameter[] parameters)
    {
        var sql = BuildExecuteSql(procedureName, parameters);
        return mDbContext.Database.ExecuteSqlRaw(sql, parameters.ToArray());
    }

    public static int GetOutputInt(SqlParameter[] parameters, string parameterName, int defaultValue = -1)
    {
        if (parameters == null)
            return defaultValue;

        var output = parameters.FirstOrDefault(p =>
            string.Equals(p.ParameterName, parameterName, StringComparison.OrdinalIgnoreCase));

        if (output?.Value is null || output.Value == DBNull.Value)
            return defaultValue;

        return Convert.ToInt32(output.Value);
    }

}
