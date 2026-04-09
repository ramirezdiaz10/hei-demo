// src/Hei.Api/Middleware/GlobalExceptionMiddleware.cs
using System.Net;
using System.Text.Json;
using Hei.Domain.Exceptions;
using Hei.Shared;

namespace Hei.Api.Middleware;

/// <summary>Middleware global para manejo de excepciones.</summary>
public class GlobalExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionMiddleware> _logger;

    public GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger)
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
            await HandleExceptionAsync(context, ex);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var correlationId = context.Items["CorrelationId"]?.ToString() ?? Guid.NewGuid().ToString();
        _logger.LogError(exception, "Error no controlado. CorrelationId: {CorrelationId}", correlationId);

        var (statusCode, response) = exception switch
        {
            EntityNotFoundException ex => (HttpStatusCode.NotFound, ApiResponse.Fail(ex.Message)),
            BusinessRuleException ex => (HttpStatusCode.UnprocessableEntity, ApiResponse.Fail(ex.Message)),
            AssessmentClosureException ex => (HttpStatusCode.UnprocessableEntity, ApiResponse.Fail(ex.Violations.ToList())),
            UnauthorizedAccessException ex => (HttpStatusCode.Unauthorized, ApiResponse.Fail(ex.Message)),
            ArgumentOutOfRangeException ex => (HttpStatusCode.BadRequest, ApiResponse.Fail(ex.Message)),
            ArgumentException ex => (HttpStatusCode.BadRequest, ApiResponse.Fail(ex.Message)),
            InvalidOperationException ex => (HttpStatusCode.BadRequest, ApiResponse.Fail(ex.Message)),
            _ => (HttpStatusCode.InternalServerError, ApiResponse.Fail("Error interno del servidor."))
        };

        response.CorrelationId = correlationId;
        context.Response.ContentType = "application/json";
        context.Response.StatusCode = (int)statusCode;

        var json = JsonSerializer.Serialize(response, new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });
        await context.Response.WriteAsync(json);
    }
}
