namespace Shared.Messages;

public class PedidoCreatedMessage
{
    public Guid PedidoId { get; set; } = Guid.CreateVersion7();
    public string Cliente { get; set; } = default!;
    public string Produto { get; set; } = default!;
    public decimal Valor { get; set; }
    public DateTime DataCriacao { get; set; } = DateTime.UtcNow;
}
