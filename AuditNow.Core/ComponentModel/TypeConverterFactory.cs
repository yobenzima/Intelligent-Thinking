using AuditNow.Core.ComponentModel.TypeConverters;
using AuditNow.Core.GuardClauses;

using System.Collections.Concurrent;

namespace AuditNow.Core.ComponentModel;

public static class TypeConverterFactory
{
    private static readonly List<ITypeConverterProvider> mProviders = [];
    private static readonly ConcurrentDictionary<Type, ITypeConverter> _typeConverters = new();

    static TypeConverterFactory()
    {
        CreateDefaultProviders();
    }

    private static void CreateDefaultProviders()
    {
        mProviders.Add(new AttributedTypeConverterProvider());
        mProviders.Add(new SimpleTypeConverterProvider());
        mProviders.Add(new DictionaryTypeConverterProvider());
        mProviders.Add(new CollectionTypeConverterProvider());
    }

    public static IList<ITypeConverterProvider> Providers
    {
        get { return mProviders; }
    }

    public static ITypeConverter GetConverter<T>()
    {
        return GetConverter(typeof(T));
    }

    public static ITypeConverter GetConverter(object component)
    {
        Guard.Against.Null(component);

        return GetConverter(component.GetType());
    }

    public static ITypeConverter GetConverter(Type type)
    {
        Guard.Against.Null(type);

        return _typeConverters.GetOrAdd(type, Get);

        ITypeConverter Get(Type t)
        {
            for (var i = 0; i < mProviders.Count; i++)
            {
                var converter = mProviders[i].GetConverter(t);
                if (converter != null)
                {
                    return converter;
                }
            }

            // Default fallback
            return new DefaultTypeConverter(type);
        }
    }
}
