using Fluxo;
using QuickStart.Sample.Application.Ports;
using QuickStart.Sample.Domain;

namespace QuickStart.Sample.Infrastructure;

[Adapter]
public sealed class InMemoryCartRepository : ICartRepository
{
    private static readonly Dictionary<Guid, Cart> Store = new();

    public Task<Cart?> GetByIdAsync(Guid cartId, CancellationToken ct)
    {
        Store.TryGetValue(cartId, out var cart);
        return Task.FromResult(cart);
    }

    public Task SaveAsync(Cart cart, CancellationToken ct)
    {
        Store[cart.Id] = cart;
        return Task.CompletedTask;
    }

    public static Cart SeedDemoCart()
    {
        var cart = new Cart(Guid.NewGuid(), "customer-123");
        cart.AddItem("SKU-APPLE");
        cart.AddItem("SKU-MILK");
        Store[cart.Id] = cart;
        return cart;
    }
}
