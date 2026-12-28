using OrderManagement.Api.Infrastructure;
using OrderManagement.Api.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddSingleton<IOrderRepository, InMemoryOrderRepository>();
builder.Services.AddScoped<IOrderService, OrderService>();

var app = builder.Build();

app.MapGet("/health", () => Results.Ok(new
{
    status = "Healthy",
    service = "OrderManagement.Api",
    timestampUtc = DateTimeOffset.UtcNow
}));

app.MapControllers();

app.Run();
