using System;
using System.Collections;
using Microsoft.Extensions.DependencyInjection;

namespace InjectTree;

/// <summary>
/// Extension methods for IServiceCollection to register services using InjectTreeUtilities.
/// </summary>
public static class ServiceCollectionTreeExtensions
{
    /// <summary>
    /// Registers a singleton <see cref="IBranchProvider"/> for the specified root type, using the provided function to retrieve branches (children) from a node.
    /// </summary>
    /// <typeparam name="TRoot">The type of the root node.</typeparam>
    /// <param name="services">The <see cref="IServiceCollection"/> to add the branch provider to.</param>
    /// <param name="getBranchesFunc">A function that returns the branches (children) for a given node of type <typeparamref name="TRoot"/>.</param>
    /// <returns>The <see cref="IServiceCollection"/> for chaining.</returns>
    public static IServiceCollection AddBranchProvider<TRoot>(this IServiceCollection services, Func<TRoot, IEnumerable> getBranchesFunc)
    {
        return services.AddSingleton<IBranchProvider>(new TypedBranchProvider<TRoot>(getBranchesFunc));
    }


    /// <summary>
    /// Register default services for InjectTree.
    /// </summary>
    /// <param name="services">The IServiceCollection to add InjectTree to.</param>
    /// <returns>The IServiceCollection for chaining.</returns>
    public static IServiceCollection AddInjectTree(this IServiceCollection services)
    {
        return services
            // Transient, so that it receives the service provider of the current scope.
            .AddTransient<ILeafPropertyInjectionStrategy, DefaultLeafPropertyInjectionStrategy>()
            .AddSingleton<ITreeTraversalStrategy, DefaultTreeTraversalStrategy>()
            .AddBranchProvider<IInjectedTreeNode>(n => n.GetBranches());
    }
}