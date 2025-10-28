namespace Shared.Messaging;

using System.Collections.Concurrent;
using System.Text.Json;

public class AzuriteServiceBusProvider : IMessagePublisher, IMessageProcessor
{
    private readonly ConcurrentQueue<string> _messageQueue = new();
    private readonly CancellationTokenSource _cancellationTokenSource = new();
    private Task? _processingTask;
    private Func<string, Task>? _messageHandler;

    public Task PublishAsync<T>(T message, string queueName) where T : class
    {
        var json = JsonSerializer.Serialize(message);
        _messageQueue.Enqueue(json);
        return Task.CompletedTask;
    }

    public Task StartProcessingAsync(string queueName, Func<string, Task> messageHandler, CancellationToken cancellationToken = default)
    {
        _messageHandler = messageHandler;
        _processingTask = ProcessMessagesAsync(_cancellationTokenSource.Token);
        return Task.CompletedTask;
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
        while (!cancellationToken.IsCancellationRequested)
        {
            if (_messageQueue.TryDequeue(out var message) && _messageHandler != null)
            {
                try
                {
                    await _messageHandler(message);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Erro processando mensagem: {ex.Message}");
                }
            }
            else
            {
                await Task.Delay(1000, cancellationToken);
            }
        }
    }
}