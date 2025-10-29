using System.Text.Json.Serialization;

namespace Shared.Models;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum StatusPedido
{
    Pendente = 0,
    Processando = 1,
    Finalizado = 2
}

public class Pedido
{
    [JsonIgnore]
    public Guid Id { get; set; } = Guid.CreateVersion7();
    public string Cliente { get; set; } = default!;
    public string Produto { get; set; } = default!;
    public decimal Valor { get; set; }
    public StatusPedido Status { get; set; } = StatusPedido.Pendente;

    [JsonIgnore]
    public DateTime DataCriacao { get; set; } = DateTime.UtcNow;
}
