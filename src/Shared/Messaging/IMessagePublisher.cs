namespace Shared.Messaging;

public interface IMessagePublisher
{
    Task PublishAsync<T>(T message, string queueName) where T : class;
}

public interface IMessageProcessor
{
    Task StartProcessingAsync(string queueName, Func<string, Task> messageHandler, CancellationToken cancellationToken = default);
    Task StopProcessingAsync(CancellationToken cancellationToken = default);
}