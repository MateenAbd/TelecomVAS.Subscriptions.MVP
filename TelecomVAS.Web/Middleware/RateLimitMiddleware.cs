using System.Collections.Concurrent;
using System.Net;
using System.Text.Json;
using Microsoft.Extensions.Options;

namespace TelecomVAS.Web.Middleware;

public sealed class RateLimitOptions
{
    public int InboundPerMinute { get; set; } = 60;
    public int DlrPerMinute { get; set; } = 120;
}

internal sealed class FixedWindowCounter
{
    public DateTime WindowStartUtc;
    public int Count;
}

public class RateLimitMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<RateLimitMiddleware> _logger;
    private readonly RateLimitOptions _options;

    // window key -> counter
    private static readonly ConcurrentDictionary<string, FixedWindowCounter> Counters = new();

    public RateLimitMiddleware(RequestDelegate next, ILogger<RateLimitMiddleware> logger, IOptions<RateLimitOptions> options)
    {
        _next = next;
        _logger = logger;
        _options = options.Value;
    }

    public async Task Invoke(HttpContext context)
    {
        var path = context.Request.Path.Value ?? string.Empty;

        var isInbound = path.Equals("/api/inbound/sms", StringComparison.OrdinalIgnoreCase);
        var isDlr = path.Equals("/api/messages/dlr", StringComparison.OrdinalIgnoreCase);

        if (!isInbound && !isDlr)
        {
            await _next(context);
            return;
        }

        var ip = context.Connection.RemoteIpAddress?.ToString() ?? "unknown";
        var limit = isInbound ? _options.InboundPerMinute : _options.DlrPerMinute;
        var prefix = isInbound ? "inbound" : "dlr";

        var now = DateTime.UtcNow;
        var windowId = $"{prefix}:{ip}:{now:yyyyMMddHHmm}";
        var counter = Counters.GetOrAdd(windowId, _ => new FixedWindowCounter { WindowStartUtc = new DateTime(now.Year, now.Month, now.Day, now.Hour, now.Minute, 0, DateTimeKind.Utc), Count = 0 });

        var current = Interlocked.Increment(ref counter.Count);
        if (current > limit)
        {
            context.Response.StatusCode = (int)HttpStatusCode.TooManyRequests;
            context.Response.ContentType = "application/json";
            var payload = new
            {
                error = "rate_limited",
                message = $"Rate limit exceeded. Allowed {limit} requests per minute.",
                path,
                ip
            };
            _logger.LogWarning("Rate limit exceeded for {IP} on {Path} ({Current}/{Limit})", ip, path, current, limit);
            await context.Response.WriteAsync(JsonSerializer.Serialize(payload));
            return;
        }

        // Occasional cleanup to avoid unbounded growth
        if (Counters.Count > 10000)
        {
            var cutoff = now.AddMinutes(-5);
            foreach (var kv in Counters)
            {
                if (kv.Value.WindowStartUtc < cutoff)
                {
                    Counters.TryRemove(kv.Key, out _);
                }
            }
        }

        await _next(context);
    }
}