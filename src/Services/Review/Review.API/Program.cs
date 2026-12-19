using Blocks.AspNetCore.Middlewares;
using Carter;
using Review.API;
using Review.Application;
using Review.Persistence;
using Blocks.EntityFrameworkCore;
var builder = WebApplication.CreateBuilder(args);

#region add services

builder.Services.ConfigureApiOptions(builder.Configuration);

builder.Services
    .AddApiServices(builder.Configuration)
    .AddApplicationServices(builder.Configuration)
    .AddPersistenceServices(builder.Configuration);

#endregion
var app = builder.Build();

#region use services

app.UseSwagger()
    .UseSwaggerUI()
    .UseMiddleware<GlobalExceptionMiddleware>()
    .UseRouting()
    .UseAuthentication()
    .UseAuthorization()
    ;

app.MapCarter();
app.Migrate<ReviewDbContext>();

//todo migrate - create the first migration


if (app.Environment.IsDevelopment())
{
    // todo - test data
}
#endregion


app.Run();
