using System;
using System.Collections.Generic;
using System.Linq;

namespace InjectTree;

/// <summary>
/// Injects an object tree and resets it when disposed. Disposing does not use the
/// service provider, so it works even after the provider has been disposed.
/// An instance handles a single tree.
/// </summary>
public sealed class TreeInjection : IDisposable
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ITreeTraversalStrategy _treeTraversalStrategy;
    private readonly IBranchProvider[] _branchProviders;
    private readonly ILeafPropertyInjectionStrategy _leafPropertyInjectionStrategy;
    private readonly List<object> _nodes = new();
    private bool _injected;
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

    /// <summary>
    /// Injects all the nodes of the tree starting at <paramref name="root"/>.
    /// </summary>
    /// <param name="root">The root node.</param>
    /// <param name="parameters">Optional extra parameters to pass to the injection process.</param>
    public void Inject(object root, params object[] parameters)
    {
        if (_disposed)
            throw new ObjectDisposedException(nameof(TreeInjection));

        if (root is null)
            throw new ArgumentNullException(nameof(root));

        if (parameters is null)
            throw new ArgumentNullException(nameof(parameters));

        if (_injected)
            throw new InvalidOperationException("This instance has already injected a tree.");

        _injected = true;

        foreach (var node in _treeTraversalStrategy.EnumerateNodes(root, _branchProviders))
        {
            // Recorded before injection so that a partially injected node is reset too.
            _nodes.Add(node!);
            _leafPropertyInjectionStrategy.Inject(node!, _serviceProvider, parameters);
        }
    }

    /// <summary>
    /// Resets the injected properties of every node visited by <see cref="Inject"/>.
    /// </summary>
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
