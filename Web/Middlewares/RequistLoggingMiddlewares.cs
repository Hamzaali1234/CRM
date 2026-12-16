namespace WebAPI.Middlewares;

public class RequestLoggingMiddleware(ILogger<RequestLoggingMiddleware> logger,
    RequestDelegate next)
{
    private readonly ILogger<RequestLoggingMiddleware> _logger = logger;
    private readonly RequestDelegate _next = next;

    public async Task InvokeAsync(HttpContext context)
    {
        System.Console.WriteLine(context.Connection.RemoteIpAddress);
        _logger.LogInformation($"Request: {context.Request.Path} {DateTime.Now}");
        await _next(context);
        _logger.LogInformation($"Response: {context.Response.StatusCode} {DateTime.Now}");
    }
}
