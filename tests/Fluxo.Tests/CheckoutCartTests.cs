using System;
using System.Threading;
using System.Threading.Tasks;
using Fluxo;
using Fluxo.AspNetCore;
using Microsoft.Extensions.DependencyInjection;
using QuickStart.Sample.Application;
using QuickStart.Sample.Application.Ports;
using QuickStart.Sample.Application.UseCases;
using QuickStart.Sample.Domain;
using QuickStart.Sample.Infrastructure;
using Xunit;

namespace Fluxo.Tests;

public class CheckoutCartTests
{
    private ServiceProvider BuildServiceProvider()
    {
        var services = new ServiceCollection();

        services.AddFluxo(
            typeof(CheckoutCart).Assembly,
            typeof(InMemoryCartRepository).Assembly);

        services.AddScoped(typeof(IUseCaseBehavior<,>), typeof(LoggingBehavior<,>));

        return services.BuildServiceProvider();
    }

    [Fact]
    public async Task CheckoutCart_WithValidCart_ReturnsSuccess()
    {
        var sp = BuildServiceProvider();

        var repo = (InMemoryCartRepository)sp.GetRequiredService<ICartRepository>();
        var cart = new Cart(Guid.NewGuid(), "customer-123");
        cart.AddItem("SKU-APPLE");
        cart.AddItem("SKU-MILK");
        await repo.SaveAsync(cart, CancellationToken.None);

        var useCase = sp.GetRequiredService<IUseCase<CheckoutCart.Command, CheckoutCart.Result>>();
        var command = new CheckoutCart.Command(cart.Id, "customer-123");

        var result = await useCase.ExecuteAsync(command, CancellationToken.None);

        Assert.True(result.Success);
        Assert.Equal(cart.Id, result.CartId);
        Assert.Equal(cart.CustomerId, result.CustomerId);
        Assert.Equal(2, result.ItemCount);
    }

    [Fact]
    public async Task CheckoutCart_WithWrongCustomer_ThrowsUnauthorized()
    {
        var sp = BuildServiceProvider();

        var repo = (InMemoryCartRepository)sp.GetRequiredService<ICartRepository>();
        var cart = new Cart(Guid.NewGuid(), "customer-123");
        cart.AddItem("SKU-APPLE");
        await repo.SaveAsync(cart, CancellationToken.None);

        var useCase = sp.GetRequiredService<IUseCase<CheckoutCart.Command, CheckoutCart.Result>>();
        var command = new CheckoutCart.Command(cart.Id, "other-customer");

        await Assert.ThrowsAsync<UnauthorizedAccessException>(
            () => useCase.ExecuteAsync(command, CancellationToken.None));
    }
}
