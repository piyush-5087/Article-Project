
using Blocks.Domain;
using Blocks.Exceptions;
using FluentValidation;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System.Net;
using System.Text.Json;

namespace Blocks.AspNetCore.Middlewares;

public sealed class GlobalExceptionMiddleware(
    RequestDelegate next,
    ILogger<GlobalExceptionMiddleware> logger,
    IHostEnvironment env)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (OperationCanceledException) when (context.RequestAborted.IsCancellationRequested)
        {
            if (!context.Response.HasStarted)
                context.Response.StatusCode = 499;
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception ex)
    {
        if (context.Response.HasStarted)
            return;

        var (statusCode, title) = ex switch
        {
            ValidationException => (StatusCodes.Status400BadRequest, "One or more validation errors occurred."),
            BadRequestException or DomainException or ArgumentException
                                => (StatusCodes.Status400BadRequest, "Bad Request"),
            NotFoundException => (StatusCodes.Status404NotFound, "Resource Not Found"),
            _ => (StatusCodes.Status500InternalServerError, "An unexpected error occurred.")
        };

        // Log once, at the right severity
        if (statusCode >= 500)
            logger.LogError(ex, "Unhandled exception. TraceId = {TraceId}", context.TraceIdentifier);
        else
            logger.LogWarning("Handled {ExceptionType}: {Message}. TraceId = {TraceId}",
                ex.GetType().Name, ex.Message, context.TraceIdentifier);

        ProblemDetails problem = ex is ValidationException vex
            ? new HttpValidationProblemDetails(
                vex.Errors
                    .GroupBy(e => e.PropertyName)
                    .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray()))
            : new ProblemDetails();

        problem.Status = statusCode;
        problem.Title = title;
        problem.Instance = context.Request.Path;
        problem.Detail = statusCode == 500 && !env.IsDevelopment()
            ? "An unexpected error occurred. Reference the traceId when reporting this issue."
            : ex.Message;

        problem.Extensions["traceId"] = context.TraceIdentifier;

        if (env.IsDevelopment())
            problem.Extensions["stackTrace"] = ex.StackTrace;

        context.Response.StatusCode = statusCode;
        context.Response.ContentType = "application/problem+json";
        await context.Response.WriteAsJsonAsync(problem, problem.GetType());
    }
}
//public sealed class GlobalExceptionMiddleware(RequestDelegate _next, ILogger<GlobalExceptionMiddleware> _logger)
//{
//    private static HttpStatusCode MapStatusCode(Exception ex) => ex switch
//    {
//        ValidationException => HttpStatusCode.BadRequest,
//        ArgumentException => HttpStatusCode.BadRequest,
//        BadRequestException => HttpStatusCode.BadRequest,
//        NotFoundException => HttpStatusCode.NotFound,
//        DomainException => HttpStatusCode.BadRequest,
//        _ => HttpStatusCode.InternalServerError
//    };
//    public async Task InvokeAsync(HttpContext context)
//    {
//        try
//        {
//            await _next(context);
//        }
//        catch (ValidationException ex)
//        {
//            await HandleValidationExceptionAsync(context, ex, HttpStatusCode.BadRequest);
//        }
//        catch(OperationCanceledException)
//        {
//            if (!context.Response.HasStarted)
//                context.Response.StatusCode = 499;
//        }
//        catch (Exception ex)
//        {
//            _logger.LogError(ex, "Unhandled exception. TraceId = {TraceId}", context.TraceIdentifier);
//            await HandleExceptionAsync(context, ex);
//        }
//    }

//    private Task HandleExceptionAsync(HttpContext context, Exception exception)
//    {
//        var statusCode = MapStatusCode(exception);

//        if (statusCode == HttpStatusCode.InternalServerError)
//            _logger.LogError(exception, "Unhandled exception. TraceId = {TraceId}", context.TraceIdentifier);
//        else
//            _logger.LogDebug(exception, exception.Message, context.TraceIdentifier);

//        context.Response.StatusCode = (int)statusCode;
//        context.Response.ContentType = "application/json";

//        var response = new
//        {
//            context.Response.StatusCode,
//            exception.Message,
//            Details = exception.StackTrace
//        };

//        var responseJson = JsonSerializer.Serialize(response);
//        return context.Response.WriteAsync(responseJson);

//    }

//    private static Task HandleValidationExceptionAsync(HttpContext context, ValidationException exception, HttpStatusCode statusCode)
//    {
//        context.Response.StatusCode = (int)statusCode;
//        context.Response.ContentType = "application/json";
//        var validationErrors = exception.Errors.Select(e => new
//        {
//            e.PropertyName,
//            e.ErrorMessage
//        });
//        var response = new
//        {
//            context.Response.StatusCode,
//            exception.Message,
//            Details = exception.StackTrace,
//            Errors = validationErrors
//        };

//        var responseJson = JsonSerializer.Serialize(response);
//        return context.Response.WriteAsync(responseJson);

//    }
//}
