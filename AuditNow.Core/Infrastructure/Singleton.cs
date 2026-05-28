using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuditNow.Core.Infrastructure;
/// <summary>
/// A statically compiled "singleton" used to store objects throughout the 
/// lifetime of the app domain. Not so much singleton in the pattern's 
/// sense of the word as a standardized way to store single instances.
/// </summary>
/// <typeparam name="T">The type of object to store.</typeparam>
/// <remarks>Access to the instance is not synchronized.</remarks>
public partial class Singleton<T>: BaseSingleton
{
    private static T mInstance; 
    //private static Lazy<T> mInstance = new Lazy<T>(() =>
    //{
    //    var tType = typeof(T);
    //    if (AllSingletons.ContainsKey(tType))
    //    {
    //        return (T)AllSingletons[tType];
    //    }

    //    var tInstance = Activator.CreateInstance<T>();
    //    AllSingletons.Add(tType, tInstance);
    //    return tInstance;
    //});

    /// <summary>
    /// Gets the instance of the singleton
    /// </summary>
    public static T Instance
    {
        get => mInstance;
        set
        {
            mInstance =  value;
            AllSingletons[typeof(T)] = value;
        }
    }   
}

