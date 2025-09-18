namespace Order.Application.Common.Interfaces;

public interface IEventPublisher
{
    Task PublishAsync<T>(T eventData, string exchange, string routingKey, CancellationToken cancellationToken = default) where T : class;
    Task PublishAsync<T>(T eventData, string queue, CancellationToken cancellationToken = default) where T : class;
}
