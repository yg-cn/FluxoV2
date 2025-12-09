namespace Fluxo;

public interface IUseCase<TCommand, TResult>
{
    Task<TResult> ExecuteAsync(TCommand command, CancellationToken ct);
}
