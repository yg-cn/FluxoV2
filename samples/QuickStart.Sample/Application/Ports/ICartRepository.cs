using Fluxo;
using QuickStart.Sample.Domain;

namespace QuickStart.Sample.Application.Ports;

[Port]
public interface ICartRepository
{
    Task<Cart?> GetByIdAsync(Guid cartId, CancellationToken ct);
    Task SaveAsync(Cart cart, CancellationToken ct);
}
