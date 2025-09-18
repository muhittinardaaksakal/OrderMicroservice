namespace Order.Infrastructure.Messaging;

public class RabbitMQSettings
{
    public string HostName { get; set; } = "localhost";
    public int Port { get; set; } = 5672;
    public string UserName { get; set; } = "guest";
    public string Password { get; set; } = "guest";
    public string VirtualHost { get; set; } = "/";
    public string OrderExchange { get; set; } = "order.exchange";
    public string TourExchange { get; set; } = "tour.exchange";
    public string OrderQueue { get; set; } = "order.queue";
    public string TourQueue { get; set; } = "tour.queue";
    public string ValidationQueue { get; set; } = "validation.queue";
}
