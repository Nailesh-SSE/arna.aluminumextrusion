using Arna.Aluminium.Extrusion.Share.Models;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using System.Net;
using System.Text.Json;

namespace Arna.Aluminium.Extrusion.Api.Middlewares;

public class GlobalExceptionHandlerMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionHandlerMiddleware> _logger;

    public GlobalExceptionHandlerMiddleware(RequestDelegate next, ILogger<GlobalExceptionHandlerMiddleware> logger)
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
            _logger.LogError(ex, "An unhandled exception occurred: {Message}", ex.Message);
            await HandleExceptionAsync(context, ex);
        }
    }

    private static async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        if (context.Response.HasStarted)
        {
            return;
        }

        context.Response.ContentType = "application/json";

        var (statusCode, result) = exception switch
        {
            ValidationException validationEx => (
                (int)HttpStatusCode.BadRequest,
                Result.Failure(validationEx.Errors.Select(e => e.ErrorMessage).ToList(), "Validation failed.")
            ),
            JsonException => (
                (int)HttpStatusCode.BadRequest,
                Result.Failure("Invalid JSON request payload.")
            ),
            DbUpdateConcurrencyException => (
                (int)HttpStatusCode.Conflict,
                Result.Failure("The record was modified by another user. Please refresh and try again.")
            ),
            OperationCanceledException => (
                499,
                Result.Failure("The request was canceled.")
            ),
            KeyNotFoundException notFoundEx => (
                (int)HttpStatusCode.NotFound,
                Result.Failure(notFoundEx.Message)
            ),
            UnauthorizedAccessException => (
                (int)HttpStatusCode.Unauthorized,
                Result.Failure("Unauthorized access.")
            ),
            _ => (
                (int)HttpStatusCode.InternalServerError,
                Result.Failure("An unexpected internal server error occurred. Please contact system administrator.")
            )
        };

        context.Response.StatusCode = statusCode;

        var jsonOptions = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };
        await context.Response.WriteAsync(JsonSerializer.Serialize(result, jsonOptions));
    }
}
