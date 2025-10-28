namespace Worker;

using Shared.Messaging;
using Worker.Services;

public class PedidoWorker : BackgroundService
{
    private readonly IMessageProcessor _processor;
    private readonly PedidoMessageProcessor _messageProcessor;
    private readonly string _queueName;

    public PedidoWorker(IMessageProcessor processor, PedidoMessageProcessor messageProcessor, IConfiguration configuration)
    {
        _processor = processor;
        _messageProcessor = messageProcessor;
        _queueName = configuration["API__SERVICEBUS_QUEUE"] ?? "orders-queue";
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await _processor.StartProcessingAsync(_queueName, _messageProcessor.ProcessMessageAsync, stoppingToken);
    }

    public override async Task StopAsync(CancellationToken cancellationToken)
    {
        await _processor.StopProcessingAsync(cancellationToken);
        await base.StopAsync(cancellationToken);
    }
}
