
using Blocks.Mapster;
using Blocks.MediatR.Behaviours;
using Blocks.Messaging.MassTransit;
using FluentValidation;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Review.Application.Features.Invitations.InviteReviewer;
using System.Reflection;

namespace Review.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services, IConfiguration config)
    {
        services.AddMapsterConfigsFromCurrentAssembly()                             // scanning for mapping registration
                .AddValidatorsFromAssemblyContaining<InviteReviewerCommandValidator>()   // Register fluent validation as transient
            .AddMediatR(config =>
            {
                config.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly());
                config.AddOpenBehavior(typeof(ValidationBehavior<,>));
                config.AddOpenBehavior(typeof(AssignUserIdBehaviour<,>));
            })
            .AddMassTransitWithRabbitMQ(config, Assembly.GetExecutingAssembly());


        return services;
    }
}
