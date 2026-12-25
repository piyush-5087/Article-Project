using Articles.Grpc.Contracts.Journals;
using Articles.Security;
using Auth.Grpc;
using Blocks.AspNetCore.Grpc;
using Blocks.Core.Extensions;
using Blocks.Messaging;
using FileStorage.MongoGridFS;
using Microsoft.AspNetCore.Http.Json;
using System.Text.Json.Serialization;

namespace Submission.API;

public static class DependencyInjection
{
    public static IServiceCollection ConfigureApiOptions(this IServiceCollection services, IConfiguration config)
    {
        // use it for configuring options
        services
            .AddAndValidateOptions<RabbitMqOptions>(config)
            .AddAndValidateOptions<JwtOptions>(config)
            .Configure<JsonOptions>(opt =>
            {
                opt.SerializerOptions.PropertyNameCaseInsensitive = true;
                opt.SerializerOptions.Converters.Add(new JsonStringEnumConverter());
            });

        return services;
    }
    public static IServiceCollection AddApiServices(this IServiceCollection services, IConfiguration config)
    {
        services
            .AddMemoryCache()            // Basic cache
            .AddEndpointsApiExplorer()
            .AddSwaggerGen()
            .AddJwtAuthentication(config) // Jwt Authentication
            .AddAuthorization();         // Authorization configurations;

        services.AddMongoFileStorageAsSingleton(config);
        var grpcOptions = config.GetSectionByTypeName<GrpcServicesOptions>();

        services.AddCodeFirstGrpcClient<IPersonService>(grpcOptions, "Person");
        services.AddCodeFirstGrpcClient<IJournalService>(grpcOptions, "Journal");


        return services;
    }
}
