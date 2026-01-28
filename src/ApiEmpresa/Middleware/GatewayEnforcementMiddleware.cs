namespace ApiEmpresa.Middleware;

public class GatewayEnforcementMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GatewayEnforcementMiddleware> _logger;

    public GatewayEnforcementMiddleware(RequestDelegate next, ILogger<GatewayEnforcementMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        // Allow Swagger and health endpoints
        if (context.Request.Path.StartsWithSegments("/swagger") ||
            context.Request.Path.StartsWithSegments("/health"))
        {
            await _next(context);
            return;
        }

        // Check for gateway header
        if (!context.Request.Headers.TryGetValue("X-Gateway-Request", out var gatewayHeader) ||
            gatewayHeader != "true")
        {
            _logger.LogWarning("Direct access attempt blocked from {RemoteIp}",
                context.Connection.RemoteIpAddress);

            context.Response.StatusCode = StatusCodes.Status403Forbidden;
            await context.Response.WriteAsJsonAsync(new
            {
                error = "Forbidden",
                message = "Direct access is not allowed. Please use the API Gateway."
            });
            return;
        }

        await _next(context);
    }
}

public static class GatewayEnforcementMiddlewareExtensions
{
    public static IApplicationBuilder UseGatewayEnforcement(this IApplicationBuilder builder)
    {
        return builder.UseMiddleware<GatewayEnforcementMiddleware>();
    }
}
