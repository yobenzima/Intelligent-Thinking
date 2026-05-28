using System;
using System.Threading.Tasks;

namespace AuditNow.Web;

public interface IStateCache
{
    void Reset();

    void PurgeAll();

    bool HasFetchCallBack(string key);

    void AddOrUpdateFetchCallBack<T>(string key, Func<Task<T>> fetchCallBack, bool purgeCurrent = false);

    Task<(bool IsSuccess, T? Result, Exception? Exception)> TryGetItem<T>(string key, bool forceRefresh = false);
    Task<T> GetItem<T>(string key, bool forceRefresh = false);

    bool RemoveItem(string key);
}
