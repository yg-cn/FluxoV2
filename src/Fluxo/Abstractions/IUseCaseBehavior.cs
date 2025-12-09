namespace Fluxo;

public interface IUseCaseBehavior<TCommand, TResult>
{
    Task<TResult> HandleAsync(
        TCommand command,
        CancellationToken ct,
        Func<TCommand, CancellationToken, Task<TResult>> next);
}
