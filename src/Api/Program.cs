using Api.Data;
using Api.Services;
using Microsoft.EntityFrameworkCore;
using Shared.Models;
using Shared.Messages;
using Shared.Messaging;
using System.Text.Json.Serialization;
using DotNetEnv;

// Carrega variáveis do arquivo .env apenas se não estiverem definidas
var envPath = Path.Combine(Directory.GetCurrentDirectory(), "../../.env");
if (File.Exists(envPath))
{
    LoadOptions.NoClobber().Load(envPath);
}

var builder = WebApplication.CreateBuilder(args);

builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter());
});

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ??
                       builder.Configuration["API__DATABASE__CONNECTION"] ??
                       throw new InvalidOperationException("Database connection string is required");

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(connectionString));

builder.Services.AddHealthChecks().AddNpgSql(connectionString, name: "postgres");

if (builder.Environment.IsDevelopment())
{
    var azuriteUrl = builder.Configuration["AZURITE_URL"];
    builder.Services.AddSingleton<IMessagePublisher>(sp => new AzuriteServiceBusProvider(azuriteUrl));
}
else
{
    var serviceBusConnectionString = builder.Configuration["SERVICEBUS_CONNECTIONSTRING"] ??
        throw new InvalidOperationException("SERVICEBUS_CONNECTIONSTRING is required in production");

    builder.Services.AddSingleton<IMessagePublisher>(sp => new AzureServiceBusProvider(serviceBusConnectionString));
}

builder.Services.AddSingleton<PedidoServiceBusPublisher>();

builder.Services.AddCors(options =>
{
    if (builder.Environment.IsDevelopment())
    {
        options.AddPolicy("AllowFrontend", policy =>
        {
            policy
                .WithOrigins(builder.Configuration["FRONTEND_URL"] ?? throw new InvalidOperationException("FRONTEND_URL não está definido"))
                .AllowAnyHeader()
                .AllowAnyMethod();
        });
    }
    else
    {
        options.AddPolicy("AllowFrontend", policy =>
        {
            policy.WithOrigins(builder.Configuration["CORS:AllowedOrigins"]?.Split(',') ?? Array.Empty<string>())
                  .WithHeaders("Content-Type", "Authorization")
                  .WithMethods("GET", "POST", "PATCH", "PUT", "DELETE");
        });
    }
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
else
{
    app.UseHttpsRedirection();
}

app.UseCors("AllowFrontend");

var apiGroup = app.MapGroup("/api");

apiGroup.MapGet("/orders", async (AppDbContext db) =>
    await db.Pedidos.ToListAsync());

apiGroup.MapGet("/orders/{id:guid}", async (Guid id, AppDbContext db) =>
    await db.Pedidos.FindAsync(id) is Pedido pedido
        ? Results.Ok(pedido)
        : Results.NotFound());

apiGroup.MapPost("/orders", async (Pedido pedido, AppDbContext db, PedidoServiceBusPublisher publisher) =>
{
    db.Pedidos.Add(pedido);
    await db.SaveChangesAsync();

    var message = new PedidoCreatedMessage
    {
        PedidoId = pedido.Id,
        Cliente = pedido.Cliente,
        Produto = pedido.Produto,
        Valor = pedido.Valor,
        DataCriacao = pedido.DataCriacao
    };

    await publisher.PublishPedidoCreatedAsync(message);

    return Results.Created($"/api/orders/{pedido.Id}", pedido);
});

app.MapHealthChecks("/health");

app.Run();
