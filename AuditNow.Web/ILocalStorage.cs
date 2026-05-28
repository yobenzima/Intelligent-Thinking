using System.Threading.Tasks;

namespace AuditNow.Web
{
    public interface ILocalStorage
    {
        Task<T?> GetItem<T>(string key) where T : notnull;
        Task SetItem<T>(string key, T item) where T : notnull;
        Task ClearItem(string key);
    }
}
