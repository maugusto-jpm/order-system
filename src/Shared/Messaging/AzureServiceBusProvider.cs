namespace Shared.Messaging;

using System.Text.Json;
using Azure.Messaging.ServiceBus;

public class AzureServiceBusProvider : IMessagePublisher, IMessageProcessor
{
    private readonly ServiceBusClient _client;
    private ServiceBusProcessor? _processor;

    public AzureServiceBusProvider(string connectionString)
    {
        _client = new ServiceBusClient(connectionString);
    }

    public async Task PublishAsync<T>(T message, string queueName) where T : class
    {
        var sender = _client.CreateSender(queueName);
        var json = JsonSerializer.Serialize(message);
        var sbMessage = new ServiceBusMessage(json);
        await sender.SendMessageAsync(sbMessage);
    }

    public async Task StartProcessingAsync(string queueName, Func<string, Task> messageHandler, CancellationToken cancellationToken = default)
    {
        _processor = _client.CreateProcessor(queueName);
        
        _processor.ProcessMessageAsync += async args =>
        {
            var body = args.Message.Body.ToString();
            await messageHandler(body);
            await args.CompleteMessageAsync(args.Message);
        };

        _processor.ProcessErrorAsync += args =>
        {
            Console.WriteLine($"Erro no processamento: {args.Exception.Message}");
            return Task.CompletedTask;
        };

        await _processor.StartProcessingAsync(cancellationToken);
    }

    public async Task StopProcessingAsync(CancellationToken cancellationToken = default)
    {
        if (_processor != null)
        {
            await _processor.StopProcessingAsync(cancellationToken);
        }
    }
}