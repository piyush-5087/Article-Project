using Blocks.EntityFrameworkCore.Interceptors;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Review.Persistence.Repositories;
using System.Data.Common;

namespace Review.Persistence;

public static class DependencyInjection
{
    public static IServiceCollection AddPersistenceServices(this IServiceCollection services, IConfiguration config)
    {
        var connectionString = config.GetConnectionString("Database");
        services.AddScoped<ISaveChangesInterceptor, DispatchDomainEventsInterceptor>();
        // decide if we need the same DBConnection/Transaction when we are saving the Timeline
        services.AddScoped<DbConnection>(provider =>
        {
            return new SqlConnection(connectionString);
        });
        services.AddDbContext<ReviewDbContext>((provider, options) =>
        {
            var dbConnection = provider.GetRequiredService<DbConnection>();
            
            options.AddInterceptors(provider.GetServices<ISaveChangesInterceptor>());
            options.UseSqlServer(dbConnection);
        });

        services.AddScoped(typeof(Repository<>));
        services.AddConcreteImplementationOfGeneric(typeof(Repository<>));  //inherits from repository
        services.AddScoped<AssetTypeDefinitionRepository>();

        return services;
    }
}
