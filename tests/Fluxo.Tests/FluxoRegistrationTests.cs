using Fluxo;
using Fluxo.AspNetCore;
using Microsoft.Extensions.DependencyInjection;
using QuickStart.Sample.Application.Ports;
using QuickStart.Sample.Application.UseCases;
using QuickStart.Sample.Infrastructure;
using Xunit;

namespace Fluxo.Tests;

public class FluxoRegistrationTests
{
    [Fact]
    public void AddFluxo_RegistersUseCaseAndPort()
    {
        var services = new ServiceCollection();

        services.AddFluxo(
            typeof(CheckoutCart).Assembly,
            typeof(InMemoryCartRepository).Assembly);

        var sp = services.BuildServiceProvider();

        var useCase = sp.GetService<IUseCase<CheckoutCart.Command, CheckoutCart.Result>>();
        var repo = sp.GetService<ICartRepository>();

        Assert.NotNull(useCase);
        Assert.NotNull(repo);
    }
}
