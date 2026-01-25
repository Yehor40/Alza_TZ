using System.Net;
using System.Text.Json;

namespace Alza_TZ.Middleware;

public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;
    private readonly IWebHostEnvironment _environment;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger,
        IWebHostEnvironment environment)
    {
        _next = next;
        _logger = logger;
        _environment = environment;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An unhandled exception occurred. Request Path: {Path}, Method: {Method}",
                context.Request.Path, context.Request.Method);

            await HandleExceptionAsync(context, ex);
        }
    }

    private Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var code = HttpStatusCode.InternalServerError;
        object errorResponse;

        switch (exception)
        {
            case ArgumentNullException:
            case ArgumentException:
                code = HttpStatusCode.BadRequest;
                errorResponse = new { error = exception.Message };
                break;

            case KeyNotFoundException:
            case InvalidOperationException when exception.Message.Contains("not found"):
                code = HttpStatusCode.NotFound;
                errorResponse = new { error = exception.Message };
                break;

            case UnauthorizedAccessException:
                code = HttpStatusCode.Unauthorized;
                errorResponse = new { error = "Unauthorized access" };
                break;

            case Microsoft.EntityFrameworkCore.DbUpdateException:
                code = HttpStatusCode.BadRequest;
                errorResponse = new { error = "Database operation failed. Please check your input." };
                break;

            case FluentValidation.ValidationException validationEx:
                code = HttpStatusCode.BadRequest;
                errorResponse = new 
                { 
                    error = "Validation failed", 
                    errors = validationEx.Errors.Select(e => new { e.PropertyName, e.ErrorMessage }) 
                };
                break;

            default:
                code = HttpStatusCode.InternalServerError;
                errorResponse = new
                {
                    error = "An error occurred while processing your request.",
                    details = _environment.IsDevelopment() ? exception.Message : null,
                    stackTrace = _environment.IsDevelopment() ? exception.StackTrace : null
                };
                break;
        }

        var result = JsonSerializer.Serialize(errorResponse, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        });

        context.Response.ContentType = "application/json";
        context.Response.StatusCode = (int)code;

        return context.Response.WriteAsync(result);
    }
}