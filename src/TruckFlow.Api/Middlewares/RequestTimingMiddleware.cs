using System.Diagnostics;
using Microsoft.Extensions.Options;
using TruckFlow.Api.Configuration;

namespace TruckFlow.Api.Middlewares;

public sealed class RequestTimingMiddleware
{
    private readonly RequestDelegate _next;

    private readonly ILogger<RequestTimingMiddleware> _logger;

    private readonly IOptionsMonitor<RequestLoggingOptions>
        _options;

    public RequestTimingMiddleware(
        RequestDelegate next,
        ILogger<RequestTimingMiddleware> logger,
        IOptionsMonitor<RequestLoggingOptions> options)
    {
        _next = next;

        _logger = logger;

        _options = options;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var traceId = context.TraceIdentifier;

        context.Response.OnStarting(() =>
        {
            context.Response.Headers["X-Request-Id"] =
                traceId;

            return Task.CompletedTask;
        });

        using var scope = _logger.BeginScope(
            new Dictionary<string, object>
            {
                ["RequestId"] = traceId
            });

        var options = _options.CurrentValue;

        if (!options.LoggingEnabled)
        {
            await _next(context);

            return;
        }

        var stopwatch = Stopwatch.StartNew();

        try
        {
            await _next(context);
        }
        finally
        {
            stopwatch.Stop();

            var elapsed = stopwatch.ElapsedMilliseconds;

            var method = context.Request.Method;

            var path = context.Request.Path;

            var statusCode = context.Response.StatusCode;

            if (elapsed >= options.SlowRequestThresholdMs)
            {
                _logger.LogWarning(
                    "Slow request: {Method} {Path} returned {StatusCode} in {ElapsedMs} ms. RequestId: {RequestId}",
                    method,
                    path,
                    statusCode,
                    elapsed,
                    traceId);
            }
            else
            {
                _logger.LogInformation(
                    "HTTP {Method} {Path} returned {StatusCode} in {ElapsedMs} ms. RequestId: {RequestId}",
                    method,
                    path,
                    statusCode,
                    elapsed,
                    traceId);
            }
        }
    }
}