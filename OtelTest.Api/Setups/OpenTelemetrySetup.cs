using OpenTelemetry;
using OpenTelemetry.Logs;
using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;

namespace OtelTest.Api.Setups;

/// <summary>
/// Setup extensions for OpenTelemetry.
/// </summary>
public static class OpenTelemetrySetup
{
    /// <summary>
    /// Setup OpenTelemetry for logging, tracing and metrics.
    /// </summary>
    /// <param name="builder"></param>
    /// <returns></returns>
    public static WebApplicationBuilder SetupOpenTelemetry(this WebApplicationBuilder builder)
    {
        var isDevelopment = builder.Environment.IsDevelopment();

        // Setup OpenTelemetry Logging
        builder.Logging.AddOpenTelemetry(loggingBuilder =>
        {
            loggingBuilder.IncludeFormattedMessage = true;
            loggingBuilder.IncludeScopes = true;
            loggingBuilder.ParseStateValues = true;
            loggingBuilder.SetResourceBuilder(
                ResourceBuilder.CreateDefault().AddService("OtelTest.Api")
            );
        });

        OpenTelemetryBuilder otelBuilder = builder.Services.AddOpenTelemetry();

        // Setup Tracing and Metrics
        otelBuilder
            .WithTracing(tracingBuilder =>
                tracingBuilder
                    .SetResourceBuilder(ResourceBuilder.CreateDefault().AddService("OtelTest.Api"))
                    .AddAspNetCoreInstrumentation()
                    .AddHttpClientInstrumentation()
            )
            .WithMetrics(metricsBuilder =>
                metricsBuilder
                    .SetResourceBuilder(ResourceBuilder.CreateDefault().AddService("OtelTest.Api"))
                    .AddAspNetCoreInstrumentation()
                    .AddHttpClientInstrumentation()
            );

        // Use OTLP exporter only in non-development environments
        if (!isDevelopment)
        {
            otelBuilder.UseOtlpExporter();
        }

        return builder;
    }
}
