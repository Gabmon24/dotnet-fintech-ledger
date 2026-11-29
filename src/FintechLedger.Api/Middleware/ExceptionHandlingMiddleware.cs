using System.Net;
using System.Text.Json;
using FintechLedger.Domain.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace FintechLedger.Api.Middleware;

public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unhandled exception occurred during request execution: {Message}", ex.Message);
            await HandleExceptionAsync(context, ex);
        }
    }

    private static Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var statusCode = HttpStatusCode.InternalServerError;
        var title = "An unexpected error occurred.";

        switch (exception)
        {
            case InsufficientFundsException:
                statusCode = HttpStatusCode.BadRequest;
                title = "Insufficient Funds";
                break;

            case CurrencyMismatchException:
                statusCode = HttpStatusCode.BadRequest;
                title = "Currency Mismatch";
                break;

            case InvalidAmountException:
                statusCode = HttpStatusCode.BadRequest;
                title = "Invalid Amount";
                break;

            case InactiveAccountException:
                statusCode = HttpStatusCode.Forbidden;
                title = "Account Inactive";
                break;

            case KeyNotFoundException:
                statusCode = HttpStatusCode.NotFound;
                title = "Resource Not Found";
                break;

            case InvalidOperationException:
                statusCode = HttpStatusCode.Conflict;
                title = "Conflict Operation";
                break;
        }

        var problemDetails = new ProblemDetails
        {
            Status = (int)statusCode,
            Title = title,
            Detail = exception.Message,
            Instance = context.Request.Path
        };

        context.Response.ContentType = "application/problem+json";
        context.Response.StatusCode = (int)statusCode;

        var json = JsonSerializer.Serialize(problemDetails);
        return context.Response.WriteAsync(json);
    }
}
