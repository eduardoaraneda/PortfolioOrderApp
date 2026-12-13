using System.Diagnostics;

namespace PortfolioOrderApp.Infrastructure;

public sealed class RequestTimingMiddleware(RequestDelegate next, ILogger<RequestTimingMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        var timer = Stopwatch.StartNew();
        try { await next(context); }
        finally
        {
            timer.Stop();
            logger.LogInformation("{Method} {Path} respondió {StatusCode} en {ElapsedMilliseconds} ms; TraceId={TraceId}",
                context.Request.Method, context.Request.Path, context.Response.StatusCode,
                timer.ElapsedMilliseconds, context.TraceIdentifier);
        }
    }
}
