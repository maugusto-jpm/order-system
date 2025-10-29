using Api.Data;
using Api.Services;
using Microsoft.EntityFrameworkCore;
using Shared.Models;
using Shared.Messages;
using Shared.Messaging;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter());
});

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ??
                       builder.Configuration["API__DATABASE__CONNECTION"];

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(connectionString));

builder.Services.AddHealthChecks().AddNpgSql(connectionString, name: "postgres");

// Configurar mensageria baseado no ambiente
if (builder.Environment.IsDevelopment())
{
    builder.Services.AddSingleton<IMessagePublisher, AzuriteServiceBusProvider>();
}
else
{
    var serviceBusConnectionString = builder.Configuration["SERVICEBUS_CONNECTIONSTRING"];
    builder.Services.AddSingleton<IMessagePublisher>(sp => new AzureServiceBusProvider(serviceBusConnectionString));
}

builder.Services.AddSingleton<PedidoServiceBusPublisher>();

builder.Services.AddCors(options =>
{
    if (builder.Environment.IsDevelopment())
    {
        options.AddPolicy("AllowFrontend", policy =>
        {
            policy.WithOrigins("http://localhost:5000")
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
