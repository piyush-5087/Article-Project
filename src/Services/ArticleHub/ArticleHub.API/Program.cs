using ArticleHub.API;
using ArticleHub.Persistence;
using Blocks.AspNetCore.Filters;
using Blocks.AspNetCore.Middlewares;
using Carter;
using Blocks.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

#region Add

builder.Services.ConfigureOptions(builder.Configuration);
builder.Services.AddApiAndApplicationServices(builder.Configuration)
    .AddPersistenceServices(builder.Configuration);

#endregion

var app = builder.Build();

#region Use

app.UseSwagger()
    .UseSwaggerUI()
    .UseMiddleware<GlobalExceptionMiddleware>()
    .UseRouting()
    .UseAuthentication()
    .UseAuthorization()
    ;
    //.UseMiddleware<RequestContextMiddleware>()
    //.UseMiddleware<ResponseTimingMiddleware>();

var api = app.MapGroup("/api").AddEndpointFilter<AssignUserIdFilter>();
api.MapCarter();

#endregion

#region Init Data

app.Migrate<ArticleHubDbContext>();

if (app.Environment.IsDevelopment())
{
    //app.SeedTestData()
}

#endregion

app.Run();
