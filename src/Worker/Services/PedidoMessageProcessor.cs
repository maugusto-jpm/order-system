namespace Worker.Services;

using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Shared.Messages;
using Shared.Models;
using Worker.Data;

public class PedidoMessageProcessor
{
    private readonly IServiceProvider _serviceProvider;

    public PedidoMessageProcessor(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public async Task ProcessMessageAsync(string messageBody)
    {
        var msg = JsonSerializer.Deserialize<PedidoCreatedMessage>(messageBody);
        if (msg == null) return;

        using var scope = _serviceProvider.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<WorkerDbContext>();

        var pedido = await db.Pedidos.FirstOrDefaultAsync(p => p.Id == msg.PedidoId);
        if (pedido == null) return;

        pedido.Status = StatusPedido.Processando;
        await db.SaveChangesAsync();

        await Task.Delay(5000);

        pedido.Status = StatusPedido.Finalizado;
        await db.SaveChangesAsync();
    }
}