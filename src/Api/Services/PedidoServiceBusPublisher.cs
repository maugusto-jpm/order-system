namespace Api.Services;

using Shared.Messages;
using Shared.Messaging;

public class PedidoServiceBusPublisher
{
    private readonly IMessagePublisher _publisher;
    private readonly string _queueName;

    public PedidoServiceBusPublisher(IMessagePublisher publisher, IConfiguration configuration)
    {
        _publisher = publisher;
        _queueName = configuration["API__SERVICEBUS_QUEUE"] ?? "pedidos-queue";
    }

    public async Task PublishPedidoCreatedAsync(PedidoCreatedMessage message)
    {
        await _publisher.PublishAsync(message, _queueName);
    }
}
