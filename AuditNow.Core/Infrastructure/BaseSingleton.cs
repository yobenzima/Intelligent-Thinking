using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuditNow.Core.Infrastructure;
/// <summary>
/// Provides access to all singletons stored in the application using <see cref="Singleton{T}"/> class."/>
/// 
/// NOTE: This is not singleton in the sense of the design pattern, but a way to keep a collection classes that only need to be loaded once in the 
/// lifetime of the application.
/// </summary>
public partial class BaseSingleton
{
    static BaseSingleton()
    {
        AllSingletons = new Dictionary<Type, object>();
    }
    /// <summary>
    /// Dictionary of Type to Singleton instances.
    /// </summary>
    public static Dictionary<Type, object> AllSingletons { get; }
}
