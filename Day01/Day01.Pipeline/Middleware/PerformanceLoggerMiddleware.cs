using System.Diagnostics;

namespace Day01.Pipeline.Middleware
{
    public class PerformanceLoggerMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<PerformanceLoggerMiddleware> _logger;

        public PerformanceLoggerMiddleware(RequestDelegate next, ILogger<PerformanceLoggerMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var stopwatch = new Stopwatch();
            stopwatch.Start();

            _logger.LogInformation($"Request started: Method:{context.Request.Method}, Path:{context.Request.Path}, Protocol:{context.Request.Protocol}");
            await _next(context);
            stopwatch.Stop();
            _logger.LogInformation($"Request finished, it took: {stopwatch.Elapsed}");
        }
    }
}
