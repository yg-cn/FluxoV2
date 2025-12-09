using Fluxo;
using Microsoft.Extensions.Logging;

namespace QuickStart.Sample.Application;

public sealed class LoggingBehavior<TCommand, TResult>
    : IUseCaseBehavior<TCommand, TResult>
{
    private readonly ILogger<LoggingBehavior<TCommand, TResult>> _logger;

    public LoggingBehavior(ILogger<LoggingBehavior<TCommand, TResult>> logger)
    {
        _logger = logger;
    }

    public async Task<TResult> HandleAsync(
        TCommand command,
        CancellationToken ct,
        Func<TCommand, CancellationToken, Task<TResult>> next)
    {
        _logger.LogInformation("Handling use case {UseCase} with command {@Command}",
            typeof(TCommand).Name, command);

        var result = await next(command, ct);

        _logger.LogInformation("Handled use case {UseCase} → {@Result}",
            typeof(TCommand).Name, result);

        return result;
    }
}
