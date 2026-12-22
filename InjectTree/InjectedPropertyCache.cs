using System;
using System.Collections.Concurrent;
using System.Linq;
using System.Reflection;

namespace InjectTree;

/// <summary>
/// Caches, per type, the writable properties marked with <see cref="InjectedLeafPropertyAttribute"/>.
/// </summary>
internal static class InjectedPropertyCache
{
    private static readonly ConcurrentDictionary<Type, (PropertyInfo Property, InjectedLeafPropertyAttribute Attribute)[]>
        Cache = new();

    public static (PropertyInfo Property, InjectedLeafPropertyAttribute Attribute)[] GetInjectedProperties(Type type)
    {
        return Cache.GetOrAdd(type, static t => t
            .GetProperties(BindingFlags.Instance | BindingFlags.Public)
            .Where(property => property.CanWrite)
            .Select(property => (Property: property,
                Attribute: property.GetCustomAttribute<InjectedLeafPropertyAttribute>()!))
            .Where(entry => entry.Attribute is not null)
            .ToArray());
    }
}
