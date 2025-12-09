using System.Reflection;

namespace Fluxo;

internal static class FluxoScanner
{
    public sealed record UseCaseDescriptor(
        Type UseCaseType,
        Type CommandType,
        Type ResultType,
        UseCaseAttribute Attribute);

    public sealed record PortDescriptor(Type PortInterface, Type AdapterType);

    public static IReadOnlyList<UseCaseDescriptor> FindUseCases(params Assembly[] assemblies)
    {
        var result = new List<UseCaseDescriptor>();

        foreach (var assembly in assemblies)
        {
            var types = assembly.GetTypes();

            foreach (var type in types)
            {
                if (!(type.IsClass && !type.IsAbstract))
                    continue;

                var attr = type.GetCustomAttribute<UseCaseAttribute>();
                if (attr is null) continue;

                var iface = type
                    .GetInterfaces()
                    .FirstOrDefault(i =>
                        i.IsGenericType &&
                        i.GetGenericTypeDefinition() == typeof(IUseCase<,>));

                if (iface is null)
                    continue;

                var args = iface.GetGenericArguments();
                var commandType = args[0];
                var resultType = args[1];

                result.Add(new UseCaseDescriptor(type, commandType, resultType, attr));
            }
        }

        return result;
    }

    public static IReadOnlyList<PortDescriptor> FindPortsAndAdapters(params Assembly[] assemblies)
    {
        var allTypes = assemblies.SelectMany(a => a.GetTypes()).ToArray();

        var ports = allTypes
            .Where(t => t.IsInterface && t.GetCustomAttribute<PortAttribute>() != null)
            .ToList();

        var adapters = allTypes
            .Where(t => t.IsClass && !t.IsAbstract && t.GetCustomAttribute<AdapterAttribute>() != null)
            .ToList();

        var result = new List<PortDescriptor>();

        foreach (var port in ports)
        {
            var impl = adapters.FirstOrDefault(a => port.IsAssignableFrom(a));
            if (impl is null) continue;

            result.Add(new PortDescriptor(port, impl));
        }

        return result;
    }
}
