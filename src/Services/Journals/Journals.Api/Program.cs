
using Blocks.AspNetCore.Middlewares;
using Blocks.FastEndpoints;
using FastEndpoints;
using FastEndpoints.Swagger;
using Journals.Api;
using Journals.Api.Features.Journals;
using Journals.Persistence;

var builder = WebApplication.CreateBuilder(args);

builder.Services.ConfigureApiOptions(builder.Configuration);

#region Add services

builder.Services
    .AddApiServices(builder.Configuration)
    .AddPersistenceServices(builder.Configuration);

#endregion

var app = builder.Build();

#region Use

app
    .UseSwagger()
    .UseSwaggerUI()
    .UseRedis()
    .UseMiddleware<GlobalExceptionMiddleware>()
    .UseHttpsRedirection()
    .UseRouting()
    .UseAuthentication()
    .UseAuthorization()
    .UseFastEndpoints(config =>
    {
        config.Endpoints.Configurator = ed =>
        {
            ed.PreProcessor<AssignUserIdPreProcessor>(Order.Before);
        };
    })
    .UseSwaggerGen()
    ;

app.MapGrpcService<JournalGrpcService>();
#endregion


app.Run();
