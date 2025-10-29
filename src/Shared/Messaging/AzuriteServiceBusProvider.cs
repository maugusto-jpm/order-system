namespace Shared.Messaging;

using System.Text.Json;

public class AzuriteServiceBusProvider : IMessagePublisher, IMessageProcessor
{
    private readonly string _queueFilePath;
    private readonly CancellationTokenSource _cancellationTokenSource = new();
    private Task? _processingTask;
    private Func<string, Task>? _messageHandler;

    public AzuriteServiceBusProvider()
    {
        var tempPath = Path.GetTempPath();
        _queueFilePath = Path.Combine(tempPath, "azurite-queue.json");
    }

    public async Task PublishAsync<T>(T message, string queueName) where T : class
    {
        var json = JsonSerializer.Serialize(message);
        await AddMessageToFileAsync(json);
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

    private async Task AddMessageToFileAsync(string message)
    {
        var messages = await ReadMessagesFromFileAsync();
        messages.Add(message);
        await File.WriteAllTextAsync(_queueFilePath, JsonSerializer.Serialize(messages));
    }

    private async Task<List<string>> ReadMessagesFromFileAsync()
    {
        if (!File.Exists(_queueFilePath))
        {
            return new List<string>();
        }

        var content = await File.ReadAllTextAsync(_queueFilePath);
        return string.IsNullOrEmpty(content) ? new List<string>() : JsonSerializer.Deserialize<List<string>>(content) ?? new List<string>();
    }

    private async Task ProcessMessagesAsync(CancellationToken cancellationToken)
    {
        while (!cancellationToken.IsCancellationRequested)
        {
            try
            {
                var messages = await ReadMessagesFromFileAsync();
                if (messages.Count > 0 && _messageHandler != null)
                {
                    var message = messages[0];
                    messages.RemoveAt(0);
                    await File.WriteAllTextAsync(_queueFilePath, JsonSerializer.Serialize(messages));

                    await _messageHandler(message);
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