using System;
using System.Reflection;
using Microsoft.Extensions.DependencyInjection;

namespace Fluxo.AspNetCore;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddFluxo(
        this IServiceCollection services,
        params Assembly[] assemblies)
    {
        if (assemblies is null || assemblies.Length == 0)
            throw new ArgumentException("At least one assembly must be provided.", nameof(assemblies));

        var useCases = FluxoScanner.FindUseCases(assemblies);

        foreach (var uc in useCases)
        {
            var iface = typeof(IUseCase<,>).MakeGenericType(uc.CommandType, uc.ResultType);
            services.AddScoped(iface, uc.UseCaseType);
        }

        var ports = FluxoScanner.FindPortsAndAdapters(assemblies);

        foreach (var port in ports)
        {
            services.AddScoped(port.PortInterface, port.AdapterType);
        }

        return services;
    }
}
