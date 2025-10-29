namespace Worker;

using Shared.Messaging;
using Worker.Services;

public class PedidoWorker : BackgroundService
{
    private readonly IMessageProcessor _processor;
    private readonly IServiceProvider _serviceProvider;
    private readonly string _queueName;

    public PedidoWorker(IMessageProcessor processor, IServiceProvider serviceProvider, IConfiguration configuration)
    {
        _processor = processor;
        _serviceProvider = serviceProvider;
        _queueName = configuration["API__SERVICEBUS_QUEUE"] ?? "orders-queue";
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        Console.WriteLine($"Worker iniciado, escutando fila '{_queueName}'");
        await _processor.StartProcessingAsync(_queueName, ProcessMessageAsync, stoppingToken);
    }

    private async Task ProcessMessageAsync(string messageBody)
    {
        Console.WriteLine($"Mensagem recebida: {messageBody}");
        using var scope = _serviceProvider.CreateScope();
        var messageProcessor = scope.ServiceProvider.GetRequiredService<PedidoMessageProcessor>();
        await messageProcessor.ProcessMessageAsync(messageBody);
    }

    public override async Task StopAsync(CancellationToken cancellationToken)
    {
        await _processor.StopProcessingAsync(cancellationToken);
        await base.StopAsync(cancellationToken);
    }
}
