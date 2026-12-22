using System;
using System.Linq;

namespace InjectTree;

public sealed class DefaultLeafPropertyInjectionStrategy : ILeafPropertyInjectionStrategy
{
    private readonly IServiceProvider _serviceProvider;

    public DefaultLeafPropertyInjectionStrategy(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider ?? throw new ArgumentNullException(nameof(serviceProvider));
    }

    public void Inject(object instance, params object[] parameters)
    {
        if (instance is null)
            throw new ArgumentNullException(nameof(instance));

        if (parameters is null)
            throw new ArgumentNullException(nameof(parameters));

        var instanceType = instance.GetType();
        foreach (var (property, attribute) in InjectedPropertyCache.GetInjectedProperties(instanceType))
        {
            var value = parameters.FirstOrDefault(parameter => property.PropertyType.IsInstanceOfType(parameter)) ??
                        _serviceProvider.GetService(property.PropertyType);

            if (value is null)
            {
                if (attribute.IsRequired)
                    throw new InvalidOperationException(
                        $"Required property '{property.Name}' of type '{property.PropertyType}' " +
                        $"on instance '{instanceType.FullName}' could not be resolved.");
            }
            else
            {
                property.SetValue(instance, value);
            }
        }
    }
}
