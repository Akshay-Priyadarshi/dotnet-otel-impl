namespace OtelTest.Api.Middlewares;

public class TracingMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext context)
    {
        var activity = System.Diagnostics.Activity.Current;
        if (activity != null)
        {
            context.Response.OnStarting(() =>
            {
                context.Response.Headers["X-Trace-Id"] = activity.TraceId.ToString();
                return Task.CompletedTask;
            });
        }
        await next(context);
    }
}
