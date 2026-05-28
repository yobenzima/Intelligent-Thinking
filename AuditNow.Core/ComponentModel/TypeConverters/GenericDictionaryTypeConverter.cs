using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuditNow.Core.ComponentModel.TypeConverters;
/// <summary>
/// Generic Dictionary type converted
/// </summary>
/// <typeparam name="TKey">Key type (simple)</typeparam>
/// <typeparam name="TValue">Value type (simple)</typeparam>
public partial class GenericDictionaryTypeConverter<TKey, TValue> : TypeConverter
{
    /// <summary>
    /// Type converter key
    /// </summary>
    protected readonly TypeConverter mTypeConverterKey;
    /// <summary>
    /// Type converter value
    /// </summary>
    protected readonly TypeConverter mTypeConverterValue;

    public GenericDictionaryTypeConverter()
    {
        mTypeConverterKey = TypeDescriptor.GetConverter(typeof(TKey));
        if (mTypeConverterKey == null)
            throw new InvalidOperationException($"No type converter for {typeof(TKey).FullName} exists!");

        mTypeConverterValue = TypeDescriptor.GetConverter(typeof(TValue));
        if (mTypeConverterValue == null)
            throw new InvalidOperationException($"No type converter for {typeof(TValue).FullName} exists!");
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
        if (sourceType == typeof(string))
            return true;

        return base.CanConvertFrom(context, sourceType);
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
        if (value is not string tValue)
            return base.ConvertFrom(context, culture, value);

        var tInput = tValue.Trim();
        var tItems = string.IsNullOrEmpty(tInput) ? Array.Empty<string>() : tInput.Split(';').Select(x => x.Trim()).ToArray();

        Dictionary<TKey, TValue> tResult = new Dictionary<TKey, TValue>();

        foreach (var tItem in tItems)
        {
            var tKeyValuePair = string.IsNullOrEmpty(tItem) ? Array.Empty<string>() : tItem.Split(',').Select(x => x.Trim()).ToArray();

            // Check if key-value pair exists (must be 2 parts)
            if (tKeyValuePair.Length != 2)
                continue;

            object tDictionaryKey = (TKey)mTypeConverterKey.ConvertFromInvariantString(tKeyValuePair[0]);
            object tDictionaryValue = (TValue)mTypeConverterValue.ConvertFromInvariantString(tKeyValuePair[1]);

            // Check if key or value is null (conversion failed)
            if (tDictionaryKey == null || tDictionaryValue == null)
                continue;

            // Check if key already exists in tKeyValuePair (duplicates not allowed)
            if (tResult.ContainsKey((TKey)tDictionaryKey))
                continue;

            tResult.Add((TKey)tDictionaryKey, (TValue)tDictionaryValue);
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
        var tCounter = 0;
        var tKeyValuePair = (IDictionary<TKey, TValue>)value;
        foreach (var keyValue in tKeyValuePair)
        {
            tResult += $"{Convert.ToString(keyValue.Key, CultureInfo.InvariantCulture)}, {Convert.ToString(keyValue.Value, CultureInfo.InvariantCulture)}";
            //Don't add ; after the last element
            if (tCounter != tKeyValuePair.Count - 1)
                tResult += ";";
            tCounter++;
        }

        return tResult;
    }


    private List<KeyValuePair<TKey, TValue>> GetItems(string value)
    {
        var tItems = value.Split(',', StringSplitOptions.RemoveEmptyEntries)
                .Select(x => x.Trim())
                .Select(x => x.Split(':'))
                .Select(x => new KeyValuePair<TKey, TValue>(
                                       (TKey)mTypeConverterKey.ConvertFromString(x[0]),
                                       (TValue)mTypeConverterValue.ConvertFromString(x[1]))).ToList();
        return tItems;
    }

}
