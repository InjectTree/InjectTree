using System;
using System.Collections.Generic;
using System.Linq;

namespace InjectTree;

internal sealed class TreeInjection : IDisposable
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ITreeTraversalStrategy _treeTraversalStrategy;
    private readonly IBranchProvider[] _branchProviders;
    private readonly ILeafPropertyInjectionStrategy _leafPropertyInjectionStrategy;
    private readonly List<object> _nodes = new();
    private bool _disposed;

    public TreeInjection(
        IServiceProvider serviceProvider,
        ITreeTraversalStrategy treeTraversalStrategy,
        IEnumerable<IBranchProvider> branchProviders,
        ILeafPropertyInjectionStrategy leafPropertyInjectionStrategy)
    {
        _serviceProvider = serviceProvider ?? throw new ArgumentNullException(nameof(serviceProvider));
        _treeTraversalStrategy = treeTraversalStrategy ?? throw new ArgumentNullException(nameof(treeTraversalStrategy));
        _branchProviders = branchProviders?.ToArray() ?? throw new ArgumentNullException(nameof(branchProviders));
        _leafPropertyInjectionStrategy = leafPropertyInjectionStrategy ??
                                         throw new ArgumentNullException(nameof(leafPropertyInjectionStrategy));
    }

    public void Inject(object root, object[] parameters)
    {
        foreach (var node in _treeTraversalStrategy.EnumerateNodes(root, _branchProviders))
        {
            // Recorded before injection so that a partially injected node is reset too.
            _nodes.Add(node!);
            _leafPropertyInjectionStrategy.Inject(node!, _serviceProvider, parameters);
        }
    }

    public void Dispose()
    {
        if (_disposed)
            return;

        _disposed = true;

        var nullStrategy = new NullLeafPropertyInjectionStrategy();
        foreach (var node in _nodes)
            nullStrategy.Inject(node);

        _nodes.Clear();
    }
}
