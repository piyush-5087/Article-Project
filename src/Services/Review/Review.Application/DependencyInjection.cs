using Blocks.Core.Mapster;
using Blocks.MediatR.Behaviours;
using Blocks.Messaging.MassTransit;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace Review.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services, IConfiguration config)
    {
        services.AddMapsterConfigsFromCurrentAssembly()                             // scanning for mapping registration
                                                                                    //.AddValidatorsFromAssemblyContaining<InviteReviewCommandValidator>()   // Register fluent validation as transient
            .AddMediatR(config =>
            {
                config.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly());
                config.AddOpenBehavior(typeof(ValidationBehavior<,>));
            })
            .AddMassTransitWithRabbitMQ(config, Assembly.GetExecutingAssembly());


        return services;
    }
}
