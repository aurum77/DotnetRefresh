using Day01.Pipeline.Middleware;

var builder = WebApplication.CreateBuilder(args);

var app = builder.Build();

app.MapGet("/", async () =>
{
    await Task.Delay(5000); // sleep for 5 seconds
    return "hello, world!";
});

app.UseMiddleware<PerformanceLoggerMiddleware>();

app.Run();
