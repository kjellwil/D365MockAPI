namespace D365.MockApi.Exceptions;

using Microsoft.AspNetCore.Diagnostics;

public class MockFailureExceptionHandler(ILogger<MockFailureExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        if (exception is not MockFailureException) return false;

        logger.LogWarning("Simulated failure on {Method} {Path}", httpContext.Request.Method, httpContext.Request.Path);

        httpContext.Response.StatusCode = StatusCodes.Status500InternalServerError;
        await httpContext.Response.WriteAsJsonAsync(new
        {
            error = new { code = "SimulatedFailure", message = exception.Message }
        }, cancellationToken);

        return true;
    }
}
