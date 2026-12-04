using System.Text.Json;
using vc.Ifx.Messaging;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace vc.Ifx.Messaging.RabbitMQ.UnitTests;

internal static class RabbitMqTestServices
{
    public static ServiceProvider BuildProvider(Action<RabbitMqOptions>? configure = null)
    {
        ServiceCollection services = new();
        services.AddRabbitMqMessaging(options =>
        {
            options.HostName = "localhost";
            options.Port = 5672;
            options.VirtualHost = "/";
            options.UserName = "guest";
            options.Password = "guest";
            options.ExchangeName = "ifx.messages";
            options.ExchangeType = "direct";
            options.QueueName = "ifx.messages";
            options.InitialRetryDelay = TimeSpan.Zero;
            configure?.Invoke(options);
        });

        return services.BuildServiceProvider();
    }

    public static IOptions<RabbitMqOptions> CreateOptions(Action<RabbitMqOptions>? configure = null)
    {
        RabbitMqOptions options = new()
        {
            HostName = "localhost",
            Port = 5672,
            VirtualHost = "/",
            UserName = "guest",
            Password = "guest",
            ExchangeName = "ifx.messages",
            ExchangeType = "direct",
            QueueName = "ifx.messages",
            InitialRetryDelay = TimeSpan.Zero
        };

        configure?.Invoke(options);
        return Options.Create(options);
    }
}
