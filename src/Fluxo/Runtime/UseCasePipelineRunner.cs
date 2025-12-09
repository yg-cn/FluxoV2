using System.Reflection;
using Microsoft.Extensions.DependencyInjection;

namespace Fluxo;

public static class UseCasePipelineRunner
{
    public static Task<object?> RunAsync(
        Type commandType,
        Type resultType,
        IServiceProvider serviceProvider,
        object? command,
        CancellationToken ct)
    {
        var method = typeof(UseCasePipelineRunner)
            .GetMethod(nameof(RunTypedAsync), BindingFlags.NonPublic | BindingFlags.Static)
            ?? throw new InvalidOperationException("RunTypedAsync not found.");

        var generic = method.MakeGenericMethod(commandType, resultType);
        var task = (Task<object?>)generic.Invoke(null, new[] { serviceProvider, command, ct })!;
        return task;
    }

    private static async Task<object?> RunTypedAsync<TCommand, TResult>(
        IServiceProvider sp,
        object? commandObj,
        CancellationToken ct)
    {
        if (commandObj is null)
            throw new ArgumentNullException(nameof(commandObj));

        var command = (TCommand)commandObj;

        var handler = sp.GetRequiredService<IUseCase<TCommand, TResult>>();
        var behaviors = sp.GetServices<IUseCaseBehavior<TCommand, TResult>>().ToList();

        Func<TCommand, CancellationToken, Task<TResult>> next = handler.ExecuteAsync;

        foreach (var behavior in behaviors.AsEnumerable().Reverse())
        {
            var innerNext = next;
            next = (cmd, token) => behavior.HandleAsync(cmd, token, innerNext);
        }

        var result = await next(command, ct);
        return (object?)result;
    }
}
