using Blocks.Core.Extensions;
using MassTransit;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace Blocks.Messaging.MassTransit;

public static class DependencyInjection
{
    public static IServiceCollection AddMassTransitWithRabbitMQ(this IServiceCollection services
        ,IConfiguration config, Assembly assembly)
    {
        var rabbitMqOptions = config.GetSectionByTypeName<RabbitMqOptions>();
        var serviceName = assembly.GetServiceName();
        services.AddMassTransit(config =>
        {
            if (assembly != null)
                config.AddConsumers(assembly);

            config.SetEndpointNameFormatter(new SnakeCaseWithServiceSuffixNameFormatter(serviceName));

            config.UsingRabbitMq((context, rabbitConfig) =>
            {
                rabbitConfig.Host(new Uri(rabbitMqOptions.Host), rabbitMqOptions.VirtualHost, h =>
                {
                    h.Username(rabbitMqOptions.UserName);
                    h.Password(rabbitMqOptions.Password);
                });
                rabbitConfig.ConfigureEndpoints(context);
            });
        });
        return services;
    }
}
