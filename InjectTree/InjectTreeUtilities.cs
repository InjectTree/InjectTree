using System;
using Microsoft.Extensions.DependencyInjection;

namespace InjectTree;

/// <summary>
/// Provides utility methods to create and inject object trees marked with
/// <see cref="InjectedLeafPropertyAttribute"/>.
/// </summary>
public static class InjectTreeUtilities
{
    /// <summary>
    /// Creates an instance of the specified type and recursively injects all
    /// injectable leaves within its object tree, using both the service provider
    /// and optional extra parameters.
    /// </summary>
    /// <typeparam name="TRoot">The type of the root object to create and inject.</typeparam>
    /// <param name="serviceProvider">The service provider used to resolve dependencies.</param>
    /// <param name="instance">The created and injected instance.</param>
    /// <param name="parameters">Optional extra parameters to pass to the injection process.</param>
    /// <returns>
    /// A handle that resets the injected properties when disposed, without using the service provider.
    /// </returns>
    public static IDisposable CreateInstance<TRoot>(IServiceProvider serviceProvider, out TRoot instance,
        params object[] parameters)
        where TRoot : class
    {
        if (serviceProvider is null)
            throw new ArgumentNullException(nameof(serviceProvider));

        if (parameters is null)
            throw new ArgumentNullException(nameof(parameters));

        instance = ActivatorUtilities.CreateInstance<TRoot>(serviceProvider);
        return InjectTree(instance, serviceProvider, parameters);
    }

    /// <summary>
    /// Traverses the tree starting from the root object, injecting properties
    /// and recursively processing branches.
    /// </summary>
    /// <param name="root">The root object to start tree traversal and injection from.</param>
    /// <param name="serviceProvider">The service provider used to resolve dependencies.</param>
    /// <param name="parameters">Optional extra parameters to pass to the injection process.</param>
    /// <returns>
    /// A handle that resets the injected properties when disposed, without using the service provider.
    /// </returns>
    public static IDisposable InjectTree(object root, IServiceProvider serviceProvider, params object[] parameters)
    {
        if (root is null)
            throw new ArgumentNullException(nameof(root));

        if (serviceProvider is null)
            throw new ArgumentNullException(nameof(serviceProvider));

        if (parameters is null)
            throw new ArgumentNullException(nameof(parameters));

        var injection = ActivatorUtilities.CreateInstance<TreeInjection>(serviceProvider);
        try
        {
            injection.Inject(root, parameters);
        }
        catch
        {
            injection.Dispose();
            throw;
        }

        return injection;
    }
}
