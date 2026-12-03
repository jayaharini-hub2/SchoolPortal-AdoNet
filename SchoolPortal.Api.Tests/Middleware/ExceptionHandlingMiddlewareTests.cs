using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging.Abstractions;
using SchoolPortal.Api.Exceptions;
using SchoolPortal.Api.Middleware;
using SchoolPortal.Api.Tests.Helpers;

namespace SchoolPortal.Api.Tests.Middleware;

/// <summary>Checks that each exception type becomes the right HTTP status code + JSON message.</summary>
public class ExceptionHandlingMiddlewareTests
{
    private static async Task<(int Status, string Body)> RunWith(Exception exception)
    {
        var context = new DefaultHttpContext();
        context.Response.Body = new MemoryStream();

        var middleware = new ExceptionHandlingMiddleware(
            _ => throw exception,
            NullLogger<ExceptionHandlingMiddleware>.Instance);

        await middleware.InvokeAsync(context);

        context.Response.Body.Position = 0;
        var body = await new StreamReader(context.Response.Body).ReadToEndAsync();
        return (context.Response.StatusCode, body);
    }

    [Fact]
    public async Task BadRequestException_Returns400()
    {
        var (status, body) = await RunWith(new BadRequestException("Credits must be between 1 and 10."));

        Assert.Equal(StatusCodes.Status400BadRequest, status);
        Assert.Contains("Credits must be between 1 and 10.", body);
    }

    [Fact]
    public async Task NotFoundException_Returns404()
    {
        var (status, _) = await RunWith(new NotFoundException("Course with id 9 was not found."));

        Assert.Equal(StatusCodes.Status404NotFound, status);
    }

    [Fact]
    public async Task DataAccessException_Returns500_WithSafeMessage()
    {
        var (status, body) = await RunWith(new DataAccessException("Could not load courses.", SqlExceptionFactory.Create()));

        Assert.Equal(StatusCodes.Status500InternalServerError, status);
        Assert.Contains("Could not load courses.", body);
    }

    [Fact]
    public async Task UnknownException_Returns500_WithoutLeakingDetails()
    {
        var (status, body) = await RunWith(new InvalidOperationException("secret internal detail"));

        Assert.Equal(StatusCodes.Status500InternalServerError, status);
        Assert.DoesNotContain("secret internal detail", body);
    }
}
