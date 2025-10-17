using System.Reflection;
using OpenTelemetry.Logs;
using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using Scalar.AspNetCore;

namespace OtelTest.Api.Setups;

public static class AppSetup
{
    public static WebApplicationBuilder Setup(this WebApplicationBuilder builder)
    {
        builder.Configuration.AddEnvironmentVariables();
        builder.Configuration.AddUserSecrets(Assembly.GetExecutingAssembly());

        builder.Logging.ClearProviders();
        builder.Logging.AddOpenTelemetry(loggingBuilder =>
        {
            loggingBuilder.IncludeFormattedMessage = true;
            loggingBuilder.IncludeScopes = true;
            loggingBuilder.ParseStateValues = true;
            loggingBuilder.SetResourceBuilder(
                ResourceBuilder.CreateDefault().AddService("OtelTest.Api")
            );
            loggingBuilder.AddConsoleExporter();
            loggingBuilder.AddOtlpExporter();
        });

        builder
            .Services.AddOpenTelemetry()
            .WithTracing(tracingBuilder =>
                tracingBuilder
                    .SetResourceBuilder(ResourceBuilder.CreateDefault().AddService("OtelTest.Api"))
                    .AddAspNetCoreInstrumentation()
                    .AddHttpClientInstrumentation()
                    .AddOtlpExporter()
            )
            .WithMetrics(metricsBuilder =>
                metricsBuilder
                    .SetResourceBuilder(ResourceBuilder.CreateDefault().AddService("OtelTest.Api"))
                    .AddAspNetCoreInstrumentation()
                    .AddHttpClientInstrumentation()
                    .AddOtlpExporter()
            );

        // Add services to the container.
        // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
        builder.Services.AddOpenApi();

        builder.Services.AddControllers();
        // Removed the builder.Build() call to avoid making the service collection read-only.
        return builder;
    }

    public static WebApplication Setup(this WebApplication app)
    {
        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();
        }

        app.MapControllers();
        app.MapScalarApiReference();

        return app;
    }
}
