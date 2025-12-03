using System.Diagnostics;

namespace Day01.Pipeline.Middleware
{
    public class StronglyTypedPerformanceLoggerMiddleware : IMiddleware
    {
        private readonly ILogger _logger;

        public StronglyTypedPerformanceLoggerMiddleware(ILogger logger)
        {
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context, RequestDelegate next)
        {
            var stopwatch = new Stopwatch();
            stopwatch.Start();

            _logger.LogInformation($"Request started: Method: {context.Request.Method}, Path:{context.Request.Path}, Protocol:{context.Request.Protocol}");
            await next(context);
            stopwatch.Stop();
            _logger.LogInformation($"Request finished, it took: {stopwatch.Elapsed}");
        }
    }
}
