using AuditNow.Core.ComponentModel;
using AuditNow.Core.Infrastructure;

namespace AuditNow.Data.Mapping;

/// <summary>
/// Helper class for maintaining backward compatibility of table naming
/// </summary>
public static partial class NameCompatibilityManager
{
    #region Fields
    private static readonly Dictionary<Type, string> mTableNames = new();
    private static readonly Dictionary<(Type, string), string> mColumnName = new();
    private static readonly IList<Type> mLoadedFor = new List<Type>();
    private static bool mIsInitialized;
    private static readonly ReaderWriterLockSlim mLocker = new();
    #endregion

    #region Utilities

    private static void Initialize()
    {
        // Perform with locked access to resources
        using (new ReaderWriteLockDisposable(mLocker))
        {
            if (mIsInitialized)
                return;

            var tTypeFinder = Singleton<ITypeFinder>.Instance;
            var tCompatibilities = tTypeFinder.FindClassesOfType<INameCompatibility>()
                ?.Select(type => EngineContext.Current.ResolveUnregistered(type) as INameCompatibility).ToList() ?? new List<INameCompatibility?>();

            tCompatibilities.AddRange(AdditionalNameCompatibilities.Select(type => EngineContext.Current.ResolveUnregistered(type) as INameCompatibility));

            foreach (var tNameCompatibility in tCompatibilities.Distinct())
            {
                // Skip if null
                if (tNameCompatibility is null)
                    continue;

                if (mLoadedFor.Contains(tNameCompatibility.GetType()))
                    continue;

                mLoadedFor.Add(tNameCompatibility.GetType());

                foreach (var (key, value) in tNameCompatibility.TableNames.Where(tableName =>
                             !mTableNames.ContainsKey(tableName.Key)))
                    mTableNames.Add(key, value);

                foreach (var (key, value) in tNameCompatibility.ColumnName.Where(columnName =>
                             !mColumnName.ContainsKey(columnName.Key)))
                    mColumnName.Add(key, value);
            }

            mIsInitialized = true;
        }
    }
    #endregion

    #region Methods
    /// <summary>
    /// Gets table name for mapping with the type
    /// </summary>
    /// <param name="type">Type to get the table name</param>
    /// <returns>Table name</returns>
    public static string GetTableName(Type type)
    {
        if (!mIsInitialized)
            Initialize();

        return mTableNames.TryGetValue(type, out var tValue) ? tValue : type.Name;
    }
    /// <summary>
    /// Gets column name for mapping with the entity's property
    /// </summary>
    /// <param name="type">Type of entity</param>
    /// <param name="propertyName">Property name</param>
    /// <returns>Column name</returns>
    public static string GetColumnName(Type type, string propertyName)
    {
        if (!mIsInitialized)
            Initialize();

        return mColumnName.ContainsKey((type, propertyName)) ? mColumnName[(type, propertyName)] : propertyName;
    }
    #endregion

    #region Properties
    /// <summary>
    /// Additional name compatibility types
    /// </summary>
    public static List<Type> AdditionalNameCompatibilities { get; } = new List<Type>();
    #endregion
}