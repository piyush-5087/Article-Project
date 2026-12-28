using Articles.Security;
using Auth.API.Features.Persons;
using Auth.Domain.Users;
using Auth.Persistence;
using Blocks.AspNetCore.Grpc;
using Blocks.AspNetCore.Providers;
using Blocks.Core.Extensions;
using Blocks.Core.Security;
using EmailService.Smtp;
using FastEndpoints;
using FastEndpoints.Swagger;
using Microsoft.AspNetCore.Identity;
using ProtoBuf.Grpc.Server;
using System.IO.Compression;
using System.Security.Claims;
using System.Text.Json.Serialization;

namespace Auth.API;

public static class DependenciesConfiguration
{
    public static IServiceCollection ConfigureApiOptions(this IServiceCollection services, IConfiguration configuration)
    {
        // use it for configuring options
        services.AddAndValidateOptions<JwtOptions>(configuration);
        return services;
    }


    public static IServiceCollection AddApiServices(this IServiceCollection services, IConfiguration configuration)
    {
        services
            .AddFastEndpoints()
            .SwaggerDocument(o =>
            {
                o.SerializerSettings = s =>
                    s.Converters.Add(new JsonStringEnumConverter());
            })
            .AddJwtAuthentication(configuration)
            .AddJwtIdentity(configuration)
            .AddAuthorization();
        services.AddHttpContextAccessor();
        services.AddScoped<IClaimsProvider, HttpContextProvider>();
        services.AddSmtpEmailService(configuration);

        services.AddSingleton<GrpcTypeAdaptorConfig>();
        services.AddCodeFirstGrpc(options =>
        {
            options.ResponseCompressionLevel = CompressionLevel.Fastest;
            options.EnableDetailedErrors = true;
            options.Interceptors.Add<AssignUserIdInterceptor>();
        });

        return services;
    }

    public static IServiceCollection AddJwtIdentity(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddIdentityCore<User>(options =>
        {
            //Lockout settings
            options.Lockout.AllowedForNewUsers = true;
            options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
            options.Lockout.MaxFailedAccessAttempts = 5;


        })
        .AddRoles<Auth.Domain.Role.Role>()
        .AddEntityFrameworkStores<AuthDbContext>()
        .AddSignInManager<SignInManager<User>>()
        .AddDefaultTokenProviders();

        services.Configure<IdentityOptions>(options =>
        {
            options.ClaimsIdentity.RoleClaimType= ClaimTypes.Role;
        });

        return services;
    }

}
