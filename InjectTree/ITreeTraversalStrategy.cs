using System.Collections;
using System.Collections.Generic;

namespace InjectTree;

/// <summary>
/// Defines how a tree of injectable objects is traversed.
/// </summary>
public interface ITreeTraversalStrategy
{
    /// <summary>
    /// Enumerates all nodes of a tree starting from the given root.
    /// </summary>
    /// <param name="root">The root node.</param>
    /// <param name="branchProviders">The providers used to discover the branches of each node.</param>
    /// <returns>An enumerable sequence of all nodes in the tree.</returns>
    IEnumerable EnumerateNodes(object root, IEnumerable<IBranchProvider> branchProviders);
}