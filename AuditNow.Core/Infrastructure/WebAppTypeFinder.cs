using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Text.RegularExpressions;
using System.Security.Cryptography.X509Certificates;
using System.Diagnostics;

namespace AuditNow.Core.Infrastructure;
/// <summary>
/// Provides information about types in the current web application. 
/// Optionally this class can look at all assemblies in the bin folder.
/// </summary>
public partial class WebAppTypeFinder : ITypeFinder
{
    #region Constants
    /// <summary>Gets the pattern for DLLs that we know don't need to be investigated.</summary>
    protected const string ASSEMBLY_SKIP_LOADING_PATTERN = "^System|^mscorlib|^Microsoft|^AjaxControlToolkit|^Antlr3|^Autofac|^AutoMapper|^Castle|^ComponentArt|^CppCodeProvider|^DotNetOpenAuth|^EntityFramework|^EPPlus|^FluentValidation|^ImageResizer|^itextsharp|^log4net|^MaxMind|^MbUnit|^MiniProfiler|^Mono.Math|^MvcContrib|^Newtonsoft|^NHibernate|^nunit|^Org.Mentalis|^PerlRegex|^QuickGraph|^Recaptcha|^Remotion|^RestSharp|^Rhino|^Telerik|^Iesi|^TestDriven|^TestFu|^UserAgentStringLibrary|^VJSharpCodeProvider|^WebActivator|^WebDev|^WebGrease";
    #endregion

    #region Fields
    protected static readonly Dictionary<string, Assembly> mAssemblies = new(StringComparer.InvariantCulture);
    protected static bool mLoaded;
    protected static readonly object mLocker = new();

    private readonly IAxiosFileProvider mFileProvider;
    #endregion

    #region Ctor
    /// <summary>
    /// Creates a new instance of the WebAppTypeFinder class.
    /// Assigns the FileProvider the DefaultFileProvider  .
    /// </summary>
    public WebAppTypeFinder()
    {
        mFileProvider = CommonHelper.DefaultFileProvider;
    }
    /// <summary>
    /// Load assemblies, by subscribing to the AssemblyLoad event.    /// 
    /// </summary>
    static WebAppTypeFinder()
    {
        AppDomain.CurrentDomain.AssemblyLoad += OnAssemblyLoad; ;
    }
    #endregion

    #region Utilities
    /// <summary>
    /// Load assemblies. 
    /// These are filtered by the Matches method so we only load the ones we want.
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="args"></param>
    private static void OnAssemblyLoad(object sender, AssemblyLoadEventArgs args)
    {
        // Load the assembly
        var tAssembly = args.LoadedAssembly;

        // Check if the assembly is null, if so return
        if(tAssembly == null)
            return;

        // Check if the assembly name is null, if so return
        if(tAssembly.FullName == null)
            return;

        // Check if the assembly is a dynamic assembly, if so return
        if(mAssemblies.ContainsKey(tAssembly.FullName))
            return;

        if(!Matches(tAssembly.FullName))
            return;

        // Add the assembly to the dictionary
        //mAssemblies[tAssembly.FullName] = tAssembly; 
        mAssemblies.TryAdd(tAssembly.FullName, tAssembly); // Thread safe and can be used to add or update and return the resulting value
    }
    /// <summary>
    /// Check if a dll is one of the shipped dlls that we know don't need to be investigated.
    /// </summary>
    /// <param name="assemblyFullName">
    /// The name of the assembly to check.
    /// </param>
    /// <returns>
    /// True if the assembly should be loaded into AuditNow.
    /// </returns>
    protected static bool Matches(string assemblyFullName)
    {
        return !String.IsNullOrEmpty(assemblyFullName) && !Regex.IsMatch(assemblyFullName, ASSEMBLY_SKIP_LOADING_PATTERN, RegexOptions.IgnoreCase | RegexOptions.Compiled);
    }
    /// <summary>
    /// Does type implement generic?
    /// </summary>
    /// <param name="type"></param>
    /// <param name="openGeneric"></param>
    /// <returns></returns>
    protected virtual bool DoesTypeImplementOpenGeneric(Type type, Type openGeneric)
    {
        try
        {
            // Get the generic definition
            var tGenericDefinition = openGeneric.GetGenericTypeDefinition();
            // Check if the type implements the generic definition
            return type.FindInterfaces((tObjType, tObjCriteria) => true, null)
                .Where(tImplementedInterface => tImplementedInterface.IsGenericType)
                .Any(tImplementedInterface => tGenericDefinition.IsAssignableFrom(tImplementedInterface.GetGenericTypeDefinition()));
        }
        catch
        {
            return false;
        }
    }
    /// <summary>
    /// Initialize the assemblies data.
    /// This only loads our assemblies.
    /// </summary>
    protected virtual void InitData()
    {
        // Check if the data is already loaded
        if(mLoaded)
            return;

        // Lock the object
        lock(mLocker)
        {
            // Check if the data is already loaded. Could have been loaded just before the lock
            if(mLoaded)
                return;

            // Get the assemblies
            var tAssemblies = AppDomain.CurrentDomain.GetAssemblies();

            foreach(var tAssembly in tAssemblies)
            {
                // Check if the assembly is dynamic
                if(tAssembly.ManifestModule.Name == "<In Memory Module>")
                    continue;

                // Check if the assembly is not one of the shipped assemblies but our own
                if(!Matches(tAssembly.FullName))
                    continue;

                // Add the assembly to the dictionary
                mAssemblies.TryAdd(tAssembly.FullName, tAssembly);
            }

            foreach(var tDirectoryToLoadAssembly in DirectoriesToLoadAssemblies)
            {
                // Directory must exist
                if(!mFileProvider.DirectoryExists(tDirectoryToLoadAssembly))
                    continue;

                // Get the (.dll) files in the directory
                var tDllFiles = mFileProvider.GetFiles(tDirectoryToLoadAssembly, "*.dll", true);

                // Loop through the files
                foreach(var tDllFile in tDllFiles)
                {
                    try
                    {
                        // Get the assembly name
                        var tAssemblyName = AssemblyName.GetAssemblyName(tDllFile);

                        // Check if the assembly is already loaded, ignore it if it is
                        if(mAssemblies.ContainsKey(tAssemblyName.FullName))
                            continue;

                        // Check if the assembly is not one of the shipped assemblies
                        if(!Matches(tAssemblyName.FullName))
                            continue;

                        // Load the assembly
                        Assembly tAssembly;
                        try
                        {
                            // Load the assembly from the current domain
                            tAssembly = AppDomain.CurrentDomain.Load(tAssemblyName);
                        }
                        catch
                        {
                            // Load the assembly from the file if it fails to load from the domain
                            tAssembly = Assembly.LoadFrom(tDllFile);
                        }

                        // Check if the assembly is dynamic
                        if(tAssembly.ManifestModule.Name == "<In Memory Module>")
                            continue;

                        // Add the assembly to the dictionary
                        mAssemblies.TryAdd(tAssembly.FullName, tAssembly);
                    }
                    catch(BadImageFormatException ex)
                    {
                        Trace.TraceError(ex.ToString());
                    }
                }
            }

            // Push the loaded flag to true
            mLoaded = true;
        }
    }
    #endregion

    #region Methods
    /// <summary>
    /// Gets assemblies related to the current implementation.
    /// </summary>
    /// <returns></returns>
    public virtual IList<Assembly> GetAssemblies()
    {
        // Initialize the data (if not already done so)
        if(!mLoaded)
            InitData();

        // Return the assemblies
        return mAssemblies.Values.ToList();
    }
    /// <summary>
    /// Find classes of type
    /// </summary>
    /// <typeparam name="T">Type</typeparam>
    /// <param name="onlyConcreteClasses">A value indicating whether to find only concrete classes</param>
    /// <returns>Result</returns>    
    public virtual IEnumerable<Type> FindClassesOfType<T>(bool onlyConcreteClasses = true)
    {
        return FindClassesOfType(typeof(T), onlyConcreteClasses);
    }
    /// <summary>
    /// Find classes of type
    /// </summary>
    /// <param name="assignTypeFrom">Assign type from</param>
    /// <param name="onlyConcreteClasses">A value indicating whether to find only concrete classes</param>
    /// <returns>Result</returns>
    /// <returns></returns>
    public virtual IEnumerable<Type> FindClassesOfType(Type assignTypeFrom, bool onlyConcreteClasses = true)
    {
        return FindClassesOfType(assignTypeFrom, GetAssemblies(), onlyConcreteClasses);
    }
    /// <summary>
    /// Find classes of type
    /// </summary>
    /// <param name="assignTypeFrom">Assign type from</param>
    /// <param name="assemblies">Assemblies</param>
    /// <param name="onlyConcreteClasses">A value indicating whether to find only concrete classes</param>
    /// <returns>Result</returns>
    public virtual IEnumerable<Type> FindClassesOfType(Type assignTypeFrom, IEnumerable<Assembly> assemblies, bool onlyConcreteClasses = true)
    {
        // Create a list to store the types
        var tResult = new List<Type>();
        try
        {
            foreach(var tAssembly in assemblies)
            {
                Type[] tTypes = null;
                try
                {
                    // Get the types from the assembly
                    tTypes = tAssembly.GetTypes();
                }

                catch(Exception ex)
                {
                    // Log the exception
                    // Log.Error(ex.Message, ex);
                    // Continue to the next assembly
                    continue;
                }

                // If the types are null, continue to the next assembly
                if(tTypes == null)
                    continue;

                // Loop through the types
                foreach(var tType in tTypes)
                {

                    // Check if the type is assignable from the assign type from
                    if(!assignTypeFrom.IsAssignableFrom(tType) && (!assignTypeFrom.IsGenericTypeDefinition || DoesTypeImplementOpenGeneric(tType, assignTypeFrom)))
                        continue;

                    // Check if the type is an interface, ignore it if it is and continue to the next type
                    if(tType.IsInterface)
                        continue;

                    // Check if we only want concrete classes
                    if(onlyConcreteClasses)
                    {
                        // Check if the type is a concrete class and not an abstract class
                        if(tType.IsClass && !tType.IsAbstract)
                            // Add the type to the result
                            tResult.Add(tType);
                    }
                    else
                        // Add the type to the result
                        tResult.Add(tType);

                }
            }
        }
        catch(ReflectionTypeLoadException ex)
        {
            // Get the exception message
            var tMessage = String.Empty;

            // Get the loader exceptions.
            var tLoaderExceptions = ex.LoaderExceptions;

            // Check if there are any loader exceptions
            if(tLoaderExceptions.Any())
            {
                // Create a message from the loader exceptions
                tMessage = tLoaderExceptions.Where(tLoaderException => tLoaderException != null)
                    .Aggregate(tMessage, (tCurrent, tException) => $"{tCurrent}{tException.Message}" + Environment.NewLine);

                // Log the exception
                Console.WriteLine(tMessage, ex);
            }
        }

        return tResult;
    }
    /// <summary>
    /// Gets the assembly by it full name
    /// </summary>
    /// <returns>A list of assemblies</returns>
    public virtual Assembly GetAssemblyByName(string assemblyFullName)
    {
        // Initialize the data (if not already done so)
        if(!mLoaded)
            InitData();

        // Try to get the assembly from the dictionary of loaded assemblies
        mAssemblies.TryGetValue(assemblyFullName, out var tAssembly);

        // Return the assembly if it is not null
        if(tAssembly != null)
            return tAssembly;

        // Get the assembly name
        var tAssemblyName = new AssemblyName(assemblyFullName);
        // Get the key of the assembly
        string tKey = mAssemblies.Keys.FirstOrDefault(t => t.StartsWith(tAssemblyName.Name ?? assemblyFullName.Split(' ')[0], StringComparison.InvariantCultureIgnoreCase));

        // Try to get the assembly from the dictionary of loaded assemblies using the key
        return String.IsNullOrEmpty(tKey) ? null : mAssemblies[tKey];
    }
    #endregion

    #region Properties
    /// <summary>
    /// Gets or sets the list of directories to load assemblies on initialize 
    /// </summary>
    /// <remarks>
    /// For example, the web application's bin folder should be specifically checked for being loaded on the application load. 
    /// This is needed in situations where plugins need to be loaded in the AppDomain after the application has been reloaded
    /// </remarks>
    public virtual List<string> DirectoriesToLoadAssemblies { get; set; } = new()
    {
        AppContext.BaseDirectory
    };

    #endregion
}
