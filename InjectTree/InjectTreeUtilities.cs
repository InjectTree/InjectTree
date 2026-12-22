using System;

namespace InjectTree;

/// <summary>
/// Provides utility methods to create and inject object trees marked with
/// <see cref="InjectedLeafPropertyAttribute"/>.
/// </summary>
public static class InjectTreeUtilities
{
    /// <summary>
    /// Traverses the tree starting from the root object, injecting properties
    /// and recursively processing branches.
    /// </summary>
    /// <param name="root">The root object to start tree traversal and injection from.</param>
    /// <param name="serviceProvider">The service provider used to resolve dependencies.</param>
    /// <param name="parameters">Optional extra parameters to pass to the injection process.</param>
    public static IDisposable InjectTree(object root, IServiceProvider serviceProvider, params object[] parameters)
    {
        if (root is null)
            throw new ArgumentNullException(nameof(root));

        if (serviceProvider is null)
            throw new ArgumentNullException(nameof(serviceProvider));

        if (parameters is null)
            throw new ArgumentNullException(nameof(parameters));

        return new TreeInjection(root, serviceProvider, parameters);
    }
}