using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Order.Application.Common.Interfaces;
using Order.Application.Common.Mappings;
using Order.Domain.Repositories;
using Order.Domain.Services;
using Order.Infrastructure.Data;
using Order.Infrastructure.Messaging;
using Order.Infrastructure.Repositories;
using Order.Infrastructure.Services;
using System.Reflection;

namespace Order.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        // Database
        services.AddDbContext<OrderDbContext>(options =>
            options.UseSqlite(
                configuration.GetConnectionString("DefaultConnection")));

        // Repositories
        services.AddScoped<IOrderRepository, OrderRepository>();
        services.AddScoped<ICurrencyRepository, CurrencyRepository>();

        // Services
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<IOrderDomainService, OrderDomainService>();
        services.AddScoped<IDomainEventService, DomainEventService>();

        // External services
        services.AddHttpClient<ITourService, TourService>(client =>
        {
            client.BaseAddress = new Uri(configuration["TourService:BaseUrl"] ?? "http://localhost:5224/");
            client.Timeout = TimeSpan.FromSeconds(30);
        });

        // RabbitMQ Configuration
        services.Configure<RabbitMQSettings>(configuration.GetSection("RabbitMQ"));
        
        // RabbitMQ Services
        services.AddSingleton<IMessagePublisher, RabbitMQMessagePublisher>();
        services.AddSingleton<IMessageConsumer, RabbitMQMessageConsumer>();
        services.AddHostedService<RabbitMQBackgroundService>();

        // Test Services (for development/testing)
        services.AddScoped<Order.Examples.RabbitMQTestScript>();

        return services;
    }
}
