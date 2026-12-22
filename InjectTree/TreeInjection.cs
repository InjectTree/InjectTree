using System;
using System.Collections.Generic;
using System.Reflection;
using Microsoft.Extensions.DependencyInjection;

namespace InjectTree;

internal sealed class TreeInjection : IDisposable
{
    private readonly List<object> _nodes = new();

    private bool _isDisposed;

    public TreeInjection(object root, IServiceProvider serviceProvider, object[] parameters)
    {
        var treeTraversalStrategy = serviceProvider.GetRequiredService<ITreeTraversalStrategy>();
        var leafPropertyInjectionStrategy = serviceProvider.GetRequiredService<ILeafPropertyInjectionStrategy>();

        try
        {
            foreach (var node in treeTraversalStrategy.EnumerateNodes(root))
            {
                // Recorded before injection, so that a partially injected node is reset too.
                _nodes.Add(node!);
                leafPropertyInjectionStrategy.Inject(node!, parameters);
            }
        }
        catch (Exception injectionException)
        {
            try
            {
                Dispose();
            }
            catch (AggregateException resetException)
            {
                throw new AggregateException(injectionException, resetException);
            }

            throw;
        }
    }

    public void Dispose()
    {
        if (_isDisposed)
            return;

        _isDisposed = true;

        // Nodes are reset in reverse order, from the leaves to the root.
        var exceptions = new List<Exception>();
        for (var i = _nodes.Count - 1; i >= 0; i--)
        {
            var node = _nodes[i];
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

        _nodes.Clear();

        if (exceptions.Count > 0)
            throw new AggregateException("Some injected properties could not be reset.", exceptions);
    }
}