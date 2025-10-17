using System.Reflection;
using OtelTest.Api.Middlewares;
using Scalar.AspNetCore;

namespace OtelTest.Api.Setups;

public static class AppSetup
{
    /// <summary>
    /// Setup the WebApplicationBuilder with configurations, logging, OpenTelemetry, and services.
    /// </summary>
    /// <param name="builder"></param>
    /// <returns></returns>
    public static WebApplicationBuilder Setup(this WebApplicationBuilder builder)
    {
        builder.Configuration.AddEnvironmentVariables();
        builder.Configuration.AddUserSecrets(Assembly.GetExecutingAssembly());

        builder.Logging.ClearProviders();

        builder.SetupOpenTelemetry();

        builder.SetupSerilogLogging();

        // Add services to the container.
        // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
        builder.Services.AddOpenApi();

        builder.Services.AddControllers();
        // Removed the builder.Build() call to avoid making the service collection read-only.
        return builder;
    }

    /// <summary>
    /// Setup the WebApplication with middleware, controllers, and OpenAPI.
    /// </summary>
    /// <param name="app"></param>
    /// <returns></returns>
    public static WebApplication Setup(this WebApplication app)
    {
        app.MapOpenApi();
        app.MapControllers();
        app.MapScalarApiReference();
        app.UseMiddleware<TracingMiddleware>();

        return app;
    }
}
