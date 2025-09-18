namespace Order.Application.Common.Interfaces;

public interface IMessageConsumer
{
    Task StartConsumingAsync<T>(string queue, Func<T, CancellationToken, Task> handler, CancellationToken cancellationToken = default) where T : class;
    Task StopConsumingAsync(CancellationToken cancellationToken = default);
}
