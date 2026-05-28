using AuditNow.Core.ComponentModel.TypeConverters;
using AuditNow.Core.Infrastructure;

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuditNow.Core;

public partial class TypeConverterRegistrationStartUpTask : IStartupTask
{
    /// <summary>
    /// Gets order of this startup task implementation
    /// </summary>
    public int Order  => 1;
    /// <summary>
    /// Executes a task
    /// </summary>
    public void Execute()
    {
        TypeDescriptor.AddAttributes(typeof(List<int>), new TypeConverterAttribute(typeof(GenericListTypeConverter<int>)));
        TypeDescriptor.AddAttributes(typeof(List<decimal>), new TypeConverterAttribute(typeof(GenericListTypeConverter<decimal>)));
        TypeDescriptor.AddAttributes(typeof(List<string>), new TypeConverterAttribute(typeof(GenericListTypeConverter<string>)));

        //dictionaries
        TypeDescriptor.AddAttributes(typeof(Dictionary<int, int>), new TypeConverterAttribute(typeof(GenericDictionaryTypeConverter<int, int>)));
    }
}
