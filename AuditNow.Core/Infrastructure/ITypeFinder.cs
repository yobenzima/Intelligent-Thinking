using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace AuditNow.Core.Infrastructure;
/// <summary>
/// Classes implementing this interface provide information about types in the application.
/// </summary>
public partial interface ITypeFinder
{
    /// <summary>
    /// Find classes of a particular type
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="onlyConcreteClasses">A value indicating whether to find only concrete classes.</param>
    /// <returns></returns>
    IEnumerable<Type> FindClassesOfType<T>(bool onlyConcreteClasses = true);
    /// <summary>
    /// Find classes of a particular type
    /// </summary>
    /// <param name="assignTypeFrom">The type of class to look for.</param>
    /// <param name="onlyConcreteClasses">A value indicating whether to find only concrete classes.</param>
    /// <returns></returns>
    IEnumerable<Type> FindClassesOfType(Type assignTypeFrom, bool onlyConcreteClasses = true);
    /// <summary>
    /// Gets the assemblies related to the current implementation.
    /// </summary>
    /// <returns></returns>
    IList<Assembly> GetAssemblies();
    /// <summary>
    /// Gets the assembly by its name.
    /// </summary>
    /// <param name="assemblyFullName"></param>
    /// <returns></returns>
    Assembly GetAssemblyByName(string assemblyFullName);
}
