using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuditNow.Core;
/// <summary>
/// Indicates a class that scans and registers core modules in the application.
/// Modules implementing this interface will be automatically discovered and registered during application startup.
/// </summary>
/// <remarks>This interface is typically used for assembly scanning or dependency injection purposes  to locate
/// and register types or resources specific to the core assembly.  It does not define any members and is intended
/// solely for identification.</remarks>
public interface ICoreModuleRegistrar
{
}
