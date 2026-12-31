using Articles.Security;
using Auth.Grpc;
using Blocks.AspNetCore.Grpc;
using Blocks.Core.Extensions;
using Blocks.Messaging;
using Carter;
using EmailService.Contracts;
using EmailService.Smtp;
using FileStorage.MongoGridFS;
using Microsoft.AspNetCore.Http.Json;
using Review.API.FileStorage;
using Review.Application.Options;
using System.Text.Json.Serialization;


namespace Review.API;

public static class DependencyInjection
{

    public static void ConfigureApiOptions(this IServiceCollection services, IConfiguration configuration)
    {
         
        services
            .AddAndValidateOptions<AppUrlsOptions>(configuration)
            .AddAndValidateOptions<EmailOptions>(configuration)
            .AddAndValidateOptions<RabbitMqOptions>(configuration)
            .Configure<JsonOptions>(opt =>
            {
                opt.SerializerOptions.PropertyNameCaseInsensitive = true;
                opt.SerializerOptions.Converters.Add(new JsonStringEnumConverter());
            });


    }
    public static IServiceCollection AddApiServices(this IServiceCollection services, IConfiguration config)
    {
        services
            .AddMemoryCache()            // Basic caching
            .AddCarter()                // Register minimal api endpoints
            .AddHttpContextAccessor()   // for accessing http request
            .AddEndpointsApiExplorer()  // minimal api swagger docs
            .AddSwaggerGen()            // swagger setup
            .AddJwtAuthentication(config) // Jwt Authentication
            .AddAuthorization();         // Authorization configurations


        //external services or moudles
        services.AddMongoFileStorageAsSingleton(config);
        services.AddMongoFileStorageAsScoped<SubmissionFileStorageOptions>(config);
        services.AddFileServiceFactory();

        services.AddSmtpEmailService(config);


        // grpc services
        var grpcOptions = config.GetSectionByTypeName<GrpcServicesOptions>();
        services.AddCodeFirstGrpcClient<IPersonService>(grpcOptions, "Person");


        return services;
    }
}
