using Api.Data;
using Microsoft.EntityFrameworkCore;
using Shared.Models;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ??
                       builder.Configuration["API__DATABASE__CONNECTION"];

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(connectionString));

builder.Services.AddHealthChecks().AddNpgSql(connectionString, name: "postgres");

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.MapGet("/orders", async (AppDbContext db) =>
    await db.Pedidos.ToListAsync());

app.MapGet("/orders/{id:guid}", async (Guid id, AppDbContext db) =>
    await db.Pedidos.FindAsync(id) is Pedido pedido
        ? Results.Ok(pedido)
        : Results.NotFound());

app.MapPost("/orders", async (Pedido pedido, AppDbContext db) =>
{
    db.Pedidos.Add(pedido);
    await db.SaveChangesAsync();
    return Results.Created($"/orders/{pedido.Id}", pedido);
});

app.MapHealthChecks("/health");

app.Run();
