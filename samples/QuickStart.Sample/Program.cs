using Fluxo;
using Fluxo.AspNetCore;
using QuickStart.Sample.Application;
using QuickStart.Sample.Application.UseCases;
using QuickStart.Sample.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddFluxo(
    typeof(CheckoutCart).Assembly,
    typeof(InMemoryCartRepository).Assembly);

builder.Services.AddScoped(typeof(IUseCaseBehavior<,>), typeof(LoggingBehavior<,>));

var app = builder.Build();

var demoCart = InMemoryCartRepository.SeedDemoCart();
app.Logger.LogInformation("Demo cart seeded with Id = {CartId}", demoCart.Id);

app.MapFluxoEndpoints(typeof(CheckoutCart).Assembly);

app.MapGet("/", () => new { message = "Fluxo QuickStart Sample", cartId = demoCart.Id });

app.Run();
