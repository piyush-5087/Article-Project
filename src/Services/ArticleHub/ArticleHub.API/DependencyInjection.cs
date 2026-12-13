using Articles.Security;
using Blocks.Core.Extensions;
using Blocks.Messaging;
using Carter;
using Microsoft.AspNetCore.Http.Json;
using System.Text.Json.Serialization;
using Blocks.Mapster;
using Blocks.Messaging.MassTransit;
using System.Reflection;
using ArticleHub.Persistence;

namespace ArticleHub.API;

public static class DependencyInjection
{
    public static void ConfigureOptions(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddAndValidateOptions<RabbitMqOptions>(configuration)
            .AddAndValidateOptions<HasuraOptions>(configuration)
            .Configure<JsonOptions>(opt =>
            {
                opt.SerializerOptions.PropertyNameCaseInsensitive = true;
                opt.SerializerOptions.Converters.Add(new JsonStringEnumConverter());
            });
    }

    public static IServiceCollection AddApiAndApplicationServices(this IServiceCollection services, IConfiguration configuration)
    {
        // APi + infra
        services
            .AddCarter()                        
            .AddHttpContextAccessor()                   // For accessing httpcontext
            .AddEndpointsApiExplorer()                  // Minimal API docs (swagger)
            .AddSwaggerGen()                            // Swagger setup
            .AddJwtAuthentication(configuration)        // AUthorization setup
            .AddAuthorization();

        services
            .AddMemoryCache()
            .AddMapsterConfigsFromCurrentAssembly()
            .AddMassTransitWithRabbitMQ(configuration, Assembly.GetExecutingAssembly());

        return services;
    }
}
