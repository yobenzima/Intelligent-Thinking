using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuditNow.Core.Infrastructure;
/// <summary>
/// Provides a singleton list for a certain type.
/// </summary>
/// <typeparam name="T">The type of list to store.</typeparam>
public partial class SingletonList<T>: Singleton<IList<T>>
{
    static SingletonList()
    {
        Singleton<List<T>>.Instance = new List<T>();
    }
    /// <summary>
    /// The singleton instance for the specified type T. Only one instance (at the time) of this list for each type of T.
    /// </summary>
    public static new IList<T> Instance => Singleton<List<T>>.Instance;
}
