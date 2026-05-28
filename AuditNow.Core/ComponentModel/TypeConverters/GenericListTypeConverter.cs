using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;
using Newtonsoft.Json.Linq;
using System.Text.RegularExpressions;
using System.Globalization;

namespace AuditNow.Core.ComponentModel.TypeConverters;
/// <summary>
/// Generic List type converter
/// </summary>
/// <typeparam name="T">Type</typeparam>
public partial class GenericListTypeConverter<T> : TypeConverter
{
    /// <summary>
    /// Type converter
    /// </summary>
    protected readonly TypeConverter mTypeConverter;

    /// <summary>
    /// Constructor
    /// </summary>
    public GenericListTypeConverter()
    {
        mTypeConverter = TypeDescriptor.GetConverter(typeof(T));
        if (mTypeConverter == null)
            throw new InvalidOperationException($"No type converter for {typeof(T).FullName} exists!");
    }

    /// <summary>
    /// Get string array from comma-separated string.
    /// </summary>
    /// <param name="value"></param>
    /// <returns>Array</returns>
    protected virtual string[] GetStringArray(string value)
    {
        return string.IsNullOrEmpty(value) ? Array.Empty<string>() : value.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(x => x.Trim()).ToArray();
    }
    /// <summary>
    /// Gets a value indicating whether this converter can        
    /// convert an object in the given source type to the native type of the converter
    /// using the context.
    /// </summary>
    /// <param name="context">Context</param>
    /// <param name="sourceType">Source type</param>
    /// <returns>Result</returns>
    public override bool CanConvertFrom(ITypeDescriptorContext? context, Type sourceType)
    {
        // If source type is not string, then use base class to try to convert
        if (sourceType != typeof(string))
            return base.CanConvertFrom(context, sourceType);

        // Get string array
        var tItems = GetStringArray(sourceType.ToString());

        // Check if any item exists, then conversion supported
        return tItems.Any();
    }
    /// <summary>
    /// Converts the given object to the converter's native type.
    /// </summary>
    /// <param name="context">Context</param>
    /// <param name="culture">Culture</param>
    /// <param name="value">Value</param>
    /// <returns>Result</returns>
    public override object ConvertFrom(ITypeDescriptorContext? context, CultureInfo culture, object value)
    {
        // If value is not string, then use base class to try to convert
        if (value is not string tValue)
            return base.ConvertFrom(context, culture, value);

        // Get string array
        var tItems = GetStringArray(tValue);

        // Convert each item to T
        var tResult = new List<T>();
        foreach (var tItem in tItems)
        {
            // Convert item to string using invariant culture
            var tItemValue = mTypeConverter.ConvertFromInvariantString(tItem);
            if (tItemValue != null)
                tResult.Add((T)tItemValue);
        }

        return tResult;
    }
    /// <summary>
    /// Converts the given value object to the specified destination type using the specified context and arguments
    /// </summary>
    /// <param name="context">Context</param>
    /// <param name="culture">Culture</param>
    /// <param name="value">Value</param>
    /// <param name="destinationType">Destination type</param>
    /// <returns>Result</returns>
    public override object ConvertTo(ITypeDescriptorContext? context, CultureInfo culture, object value, Type destinationType)
    {
        if (destinationType != typeof(string))
            return base.ConvertTo(context, culture, value, destinationType);

        var tResult = string.Empty;
        if (value == null)
            return tResult;

        //We don't use string.Join() because it doesn't support invariant culture
        for (var i = 0; i < ((IList<T>)value).Count; i++)
        {
            var tStr = Convert.ToString(((IList<T>)value)[i], CultureInfo.InvariantCulture);
            tResult += tStr;
            //don't add comma after the last element
            if (i != ((IList<T>)value).Count - 1)
                tResult += ",";
        }

        return tResult;
    }
}
