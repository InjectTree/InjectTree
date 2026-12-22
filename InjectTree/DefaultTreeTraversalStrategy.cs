using System;
using System.Collections;
using System.Collections.Generic;

namespace InjectTree;

public sealed class DefaultTreeTraversalStrategy : ITreeTraversalStrategy
{
    private readonly IReadOnlyList<IBranchProvider> _branchProviders;

    public DefaultTreeTraversalStrategy(IEnumerable<IBranchProvider> branchProviders)
    {
        if (branchProviders is null)
            throw new ArgumentNullException(nameof(branchProviders));

        _branchProviders = [.. branchProviders];
    }

    public IEnumerable EnumerateNodes(object root)
    {
        if (root is null)
            throw new ArgumentNullException(nameof(root));

        var discovered = new HashSet<object>();
        var queue = new Queue<object>();

        discovered.Add(root);
        queue.Enqueue(root);

        while (queue.Count > 0)
        {
            var current = queue.Dequeue();
            yield return current;

            foreach (var branchProvider in _branchProviders)
            {
                foreach (var branch in branchProvider.GetBranches(current))
                {
                    if (discovered.Add(branch))
                        queue.Enqueue(branch);
                }
            }
        }
    }

}
