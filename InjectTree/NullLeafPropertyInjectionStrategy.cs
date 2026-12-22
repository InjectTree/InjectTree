using System;
using System.Collections.Generic;
using System.Reflection;

namespace InjectTree;

internal sealed class NullLeafPropertyInjectionStrategy
{
    /// <summary>
    /// Resets the nodes from last to first, so that children come before their parents.
    /// A failure does not stop the reset of the remaining properties.
    /// </summary>
    /// <exception cref="AggregateException">One or more properties could not be reset.</exception>
    public void InjectAll(IReadOnlyList<object> nodes)
    {
        var exceptions = new List<Exception>();
        for (var i = nodes.Count - 1; i >= 0; i--)
            Inject(nodes[i], exceptions);

        if (exceptions.Count > 0)
            throw new AggregateException("Some injected properties could not be reset.", exceptions);
    }

    private static void Inject(object instance, List<Exception> exceptions)
    {
        if (instance is null)
            throw new ArgumentNullException(nameof(instance));

        var instanceType = instance.GetType();
        foreach (var property in instanceType.GetProperties(BindingFlags.Instance | BindingFlags.Public))
        {
            if (!property.CanWrite)
                continue;

            var attribute = property.GetCustomAttribute<InjectedLeafPropertyAttribute>();
            if (attribute is null)
                continue;

            try
            {
                object? value = null;
                var propertyType = property.PropertyType;
                if (propertyType.IsValueType && Nullable.GetUnderlyingType(propertyType) is null)
                    value = Activator.CreateInstance(propertyType);

                property.SetValue(instance, value);
            }
            catch (Exception exception)
            {
                exceptions.Add(exception);
            }
        }
    }
}