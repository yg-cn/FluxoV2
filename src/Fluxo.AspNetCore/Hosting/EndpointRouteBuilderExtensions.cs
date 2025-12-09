using System.Net.Mime;
using System.Reflection;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Fluxo.AspNetCore;

public static class EndpointRouteBuilderExtensions
{
    public static IEndpointRouteBuilder MapFluxoEndpoints(
        this IEndpointRouteBuilder app,
        params Assembly[] assemblies)
    {
        var useCases = FluxoScanner.FindUseCases(assemblies);

        foreach (var uc in useCases)
        {
            var route = uc.Attribute.Route ?? $"/usecases/{uc.UseCaseType.Name}";
            var method = uc.Attribute.HttpMethod?.ToUpperInvariant() ?? "POST";
            var httpMethods = new[] { method };

            app.MapMethods(route, httpMethods, async (HttpContext ctx, CancellationToken ct) =>
            {
                var sp = ctx.RequestServices;

                var command = await ctx.Request.ReadFromJsonAsync(uc.CommandType, cancellationToken: ct);
                if (command is null)
                {
                    ctx.Response.StatusCode = StatusCodes.Status400BadRequest;
                    await ctx.Response.WriteAsync("Invalid request body.", ct);
                    return;
                }

                var result = await UseCasePipelineRunner.RunAsync(
                    uc.CommandType,
                    uc.ResultType,
                    sp,
                    command,
                    ct);

                ctx.Response.ContentType = MediaTypeNames.Application.Json;
                await ctx.Response.WriteAsJsonAsync(result, uc.ResultType, cancellationToken: ct);
            })
            .WithDisplayName($"Fluxo.UseCase.{uc.UseCaseType.Name}");
        }

        return app;
    }
}
