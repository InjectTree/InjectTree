using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using CacheEntry = (System.Reflection.PropertyInfo Property, InjectTree.InjectedLeafPropertyAttribute Attribute);

namespace InjectTree;

/// <summary>
/// Caches, per type, the writable properties marked with <see cref="InjectedLeafPropertyAttribute"/>.
/// </summary>
internal static class InjectedPropertyCache
{
    private static readonly ConcurrentDictionary<Type, IReadOnlyList<CacheEntry>> Cache = new();

    public static IReadOnlyList<CacheEntry> GetInjectedProperties(Type type)
    {
        return Cache.GetOrAdd(type, CreateEntry);
    }

    private static IReadOnlyList<CacheEntry> CreateEntry(Type t) =>
    [
        .. t.GetProperties(BindingFlags.Instance | BindingFlags.Public)
            .Where(property => property.CanWrite)
            .Select(property => (
                Property: property,
                Attribute: property.GetCustomAttribute<InjectedLeafPropertyAttribute>()))
            .Where(entry => entry.Attribute is not null)
    ];
}
