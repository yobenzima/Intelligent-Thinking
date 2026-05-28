using AuditNow.Core.Exceptions;
using AuditNow.Core.Infrastructure;
using AuditNow.Core.Configuration;
using AuditNow.Core.Data;

namespace AuditNow.Data;
/// <summary>
/// Represents the data provider manager
/// </summary>
public partial class DataProviderManager : IDataProviderManager
{
    #region Properties
    public IDataProvider DataProvider
    {
        get
        {
            var tDataProviderType = Singleton<DataConfig>.Instance.DataProvider;

            return GetDataProvider(tDataProviderType);
        }
    }
    #endregion

    #region Methods
    /// <summary>
    /// Gets data provider by specific type
    /// </summary>
    /// <param name="dataProviderType">Data provider type: SqlServer, PostgreSQL etc</param>
    /// <returns>Dataprovider</returns>
    public static IDataProvider GetDataProvider(DataProviderType dataProviderType)
    {
        return dataProviderType switch
        {
            DataProviderType.SqlServer => new SqlServerDataProvider(),
            //DataProviderType.PostgreSQL => new PostgreSqlDataProvider(),
            //DataProviderType.MySql => new MySqlDataProvider(),
            _ => throw new AuditNowException($"Not supported data provider name: {dataProviderType}")            
        };
    }
    #endregion
}
