using Auth.API;
using Auth.API.Extensions;
using Auth.API.Features.Persons;
using Auth.Application;
using Auth.Persistence;
using Blocks.AspNetCore.Middlewares;
using Blocks.EntityFrameworkCore;
using FastEndpoints.Swagger;


var builder = WebApplication.CreateBuilder(args);

builder.Services.ConfigureApiOptions(builder.Configuration);

#region Add services

builder.Services
    .AddApiServices(builder.Configuration)
    .AddApplicationServices(builder.Configuration)
    .AddPersistenceServices(builder.Configuration);

#endregion

var app = builder.Build();

#region Use

app
    .UseMiddleware<GlobalExceptionMiddleware>()
    .UseHttpsRedirection()
    .UseRouting()
    .UseAuthentication()
    .UseAuthorization()
    .UseFastEndpoints()
    .UseSwaggerGen();


app.MapGrpcService<PersonGrpcService>();
app.Migrate<AuthDbContext>();
await app.SeedAdminUserAsync();
#endregion


app.Run();
