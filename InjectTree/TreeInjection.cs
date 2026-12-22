using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Microsoft.Extensions.DependencyInjection;

namespace InjectTree;

internal sealed class TreeInjection : IDisposable
{
    private readonly object _root;
    private readonly ITreeTraversalStrategy _treeTraversalStrategy;

    private bool _isDisposed;

    public TreeInjection(object root, IServiceProvider serviceProvider, object[] parameters)
    {
        _root = root;
        _treeTraversalStrategy = serviceProvider.GetRequiredService<ITreeTraversalStrategy>();
        var leafPropertyInjectionStrategy = serviceProvider.GetRequiredService<ILeafPropertyInjectionStrategy>();

        foreach (var node in _treeTraversalStrategy.EnumerateNodes(root))
        {
            leafPropertyInjectionStrategy.Inject(node, parameters);
        }
    }

    public void Dispose()
    {
        if (_isDisposed)
            return;

        _isDisposed = true;

        // The whole tree is listed first, as it is reset from the leaves to the root.
        var nodes = _treeTraversalStrategy.EnumerateNodes(_root).Cast<object>().ToList();

        var exceptions = new List<Exception>();
        for (var i = nodes.Count - 1; i >= 0; i--)
        {
            var node = nodes[i];
            if (node is null)
                continue;

            foreach (var property in node.GetType().GetProperties(BindingFlags.Instance | BindingFlags.Public))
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

                    property.SetValue(node, value);
                }
                catch (Exception exception)
                {
                    exceptions.Add(exception);
                }
            }
        }

        if (exceptions.Count > 0)
            throw new AggregateException("Some injected properties could not be reset.", exceptions);
    }
}