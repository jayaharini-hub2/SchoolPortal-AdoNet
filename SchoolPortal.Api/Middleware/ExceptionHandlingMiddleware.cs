using SchoolPortal.Api.Exceptions;

namespace SchoolPortal.Api.Middleware;

/// <summary>
/// Catches exceptions from controllers/services and returns JSON like
/// { "message": "Course with id 5 was not found." } with the right status code.
/// This keeps try/catch out of every controller action.
/// </summary>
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
            await HandleExceptionAsync(context, ex);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception ex)
    {
        (int statusCode, string message) = ex switch
        {
            BadRequestException => (StatusCodes.Status400BadRequest, ex.Message),
            UnauthorizedException => (StatusCodes.Status401Unauthorized, ex.Message),
            NotFoundException => (StatusCodes.Status404NotFound, ex.Message),
            ConflictException => (StatusCodes.Status409Conflict, ex.Message),
            DataAccessException => (StatusCodes.Status500InternalServerError, ex.Message),
            _ => (StatusCodes.Status500InternalServerError, "An unexpected error occurred. Please try again.")
        };

        if (statusCode >= 500)
            _logger.LogError(ex, "Request {Path} failed", context.Request.Path);
        else
            _logger.LogWarning("Request {Path} returned {StatusCode}: {Message}", context.Request.Path, statusCode, ex.Message);

        context.Response.StatusCode = statusCode;
        context.Response.ContentType = "application/json";
        await context.Response.WriteAsJsonAsync(new { message });
    }
}
