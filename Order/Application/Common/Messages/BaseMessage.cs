namespace Order.Application.Common.Messages;

public abstract class BaseMessage
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public string Source { get; set; } = "Order.Service";
}
