namespace Shared.Messaging;

using System.Text.Json;
using Azure.Storage.Queues;

public class AzuriteServiceBusProvider : IMessagePublisher, IMessageProcessor
{
    private readonly QueueServiceClient _queueServiceClient;
    private readonly CancellationTokenSource _cancellationTokenSource = new();
    private Task? _processingTask;
    private Func<string, Task>? _messageHandler;
    private QueueClient? _queueClient;

    public AzuriteServiceBusProvider(string? azuriteUrl = null)
    {
        var connectionString = azuriteUrl != null 
            ? $"DefaultEndpointsProtocol=http;AccountName=devstoreaccount1;AccountKey=Eby8vdM02xNOcqFlqUwJPLlmEtlCDXJ1OUzFT50uSRZ6IFsuFq2UVErCz4I6tq/K1SZFPTOtr/KBHBeksoGMGw==;QueueEndpoint={azuriteUrl}/devstoreaccount1;"
            : "UseDevelopmentStorage=true";
        _queueServiceClient = new QueueServiceClient(connectionString);
    }

    public async Task PublishAsync<T>(T message, string queueName) where T : class
    {
        var queueClient = _queueServiceClient.GetQueueClient(queueName);
        await queueClient.CreateIfNotExistsAsync();
        
        var json = JsonSerializer.Serialize(message);
        await queueClient.SendMessageAsync(json);
    }

    public async Task StartProcessingAsync(string queueName, Func<string, Task> messageHandler, CancellationToken cancellationToken = default)
    {
        _messageHandler = messageHandler;
        _queueClient = _queueServiceClient.GetQueueClient(queueName);
        await _queueClient.CreateIfNotExistsAsync();
        
        _processingTask = ProcessMessagesAsync(_cancellationTokenSource.Token);
    }

    public async Task StopProcessingAsync(CancellationToken cancellationToken = default)
    {
        _cancellationTokenSource.Cancel();
        if (_processingTask != null)
        {
            await _processingTask;
        }
    }

    private async Task ProcessMessagesAsync(CancellationToken cancellationToken)
    {
        while (!cancellationToken.IsCancellationRequested && _queueClient != null)
        {
            try
            {
                var response = await _queueClient.ReceiveMessageAsync(cancellationToken: cancellationToken);
                if (response.Value != null && _messageHandler != null)
                {
                    await _messageHandler(response.Value.MessageText);
                    await _queueClient.DeleteMessageAsync(response.Value.MessageId, response.Value.PopReceipt, cancellationToken);
                }
                else
                {
                    await Task.Delay(1000, cancellationToken);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[AzuriteServiceBus] Erro processando mensagem: {ex.Message}");
                await Task.Delay(1000, cancellationToken);
            }
        }
    }
}