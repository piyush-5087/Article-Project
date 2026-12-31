using Blocks.AspNetCore.Filters;
using Blocks.AspNetCore.Middlewares;
using Blocks.EntityFrameworkCore;
using Submission.API;
using Submission.API.Endpoints;
using Submission.Application;
using Submission.Persistence;

var builder = WebApplication.CreateBuilder(args);

builder.Services.ConfigureApiOptions(builder.Configuration);
#region add services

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
    .UseAuthorization();

app.MapAllEndpoints();
app.MapGroup("/api").AddEndpointFilter<AssignUserIdFilter>();
app.Migrate<SubmissionDbContext>();
//todo migrate - create the first migration


if (app.Environment.IsDevelopment())
{
    // todo - test data
}
#endregion


app.Run();
