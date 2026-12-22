using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace InjectTree;

public sealed class DefaultTreeTraversalStrategy : ITreeTraversalStrategy
{
    public IEnumerable EnumerateNodes(object root, IEnumerable<IBranchProvider> branchProviders)
    {
        if (root is null)
            throw new ArgumentNullException(nameof(root));

        if (branchProviders is null)
            throw new ArgumentNullException(nameof(branchProviders));

        var providers = branchProviders.ToArray();

        var discovered = new HashSet<object>();
        var queue = new Queue<object>();

        discovered.Add(root);
        queue.Enqueue(root);

        while (queue.Count > 0)
        {
            var current = queue.Dequeue();
            yield return current;

            foreach (var branchProvider in providers)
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
