namespace OrdersApi.Middleware;

public static class MiddlewareExtensions
{
    public static IApplicationBuilder UseExceptionHandlingMiddleware(this IApplicationBuilder app)
        => app.UseMiddleware<ExceptionHandlingMiddleware>();

    public static IApplicationBuilder UseLoggingMiddleware(this IApplicationBuilder app)
        => app.UseMiddleware<LoggingMiddleware>();
}
