using Fluxo;
using QuickStart.Sample.Application.Ports;

namespace QuickStart.Sample.Application.UseCases;

[UseCase(Route = "/checkout", HttpMethod = "POST")]
public sealed class CheckoutCart
    : IUseCase<CheckoutCart.Command, CheckoutCart.Result>
{
    public sealed record Command(Guid CartId, string CustomerId);
    public sealed record Result(Guid CartId, string CustomerId, int ItemCount, bool Success);

    private readonly ICartRepository _carts;

    public CheckoutCart(ICartRepository carts)
    {
        _carts = carts;
    }

    public async Task<Result> ExecuteAsync(Command command, CancellationToken ct)
    {
        var cart = await _carts.GetByIdAsync(command.CartId, ct);
        if (cart is null)
            throw new InvalidOperationException("Cart not found.");

        if (cart.CustomerId != command.CustomerId)
            throw new UnauthorizedAccessException("Cart does not belong to customer.");

        return new Result(cart.Id, cart.CustomerId, cart.Items.Count, true);
    }
}
