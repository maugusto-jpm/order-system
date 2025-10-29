namespace Worker.Services;

using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Shared.Messages;
using Shared.Models;
using Worker.Data;

public class PedidoMessageProcessor
{
    private readonly WorkerDbContext _db;

    public PedidoMessageProcessor(WorkerDbContext db)
    {
        _db = db;
    }

    public async Task ProcessMessageAsync(string messageBody)
    {
        var msg = JsonSerializer.Deserialize<PedidoCreatedMessage>(messageBody);
        if (msg == null)
        {
            Console.WriteLine("Mensagem inválida");
            return;
        }

        var pedido = await _db.Pedidos.FirstOrDefaultAsync(p => p.Id == msg.PedidoId);
        if (pedido == null)
        {
            Console.WriteLine($"Pedido {msg.PedidoId} não encontrado");
            return;
        }

        pedido.Status = StatusPedido.Processando;
        await _db.SaveChangesAsync();

        await Task.Delay(5000);

        pedido.Status = StatusPedido.Finalizado;
        await _db.SaveChangesAsync();
    }
}