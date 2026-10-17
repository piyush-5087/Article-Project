using Articles.Grpc.Contracts.Journals;
using Auth.Grpc;
using Blocks.AspNetCore.Grpc;
using Blocks.Core.Extensions;
using FileStorage.MongoGridFS;

namespace Submission.API;

public static class DependencyInjection
{
    public static IServiceCollection AddApiServices(this IServiceCollection services, IConfiguration config)
    {
        services
            .AddMemoryCache()            // Basic cache
            .AddEndpointsApiExplorer()
            .AddSwaggerGen();

        services.AddMongoFileStorage(config);
        var grpcOptions = config.GetSectionByTypeName<GrpcServicesOptions>();

        services.AddCodeFirstGrpcClient<IPersonService>(grpcOptions, "Person");
        services.AddCodeFirstGrpcClient<IJournalService>(grpcOptions, "Journal");


        return services;
    }
}
