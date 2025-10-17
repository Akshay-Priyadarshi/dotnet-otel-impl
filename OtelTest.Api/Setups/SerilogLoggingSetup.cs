using Serilog;

namespace OtelTest.Api.Setups;

/// <summary>
/// Setup extensions for Serilog logging.
/// </summary>
public static class SerilogLoggingSetup
{
    /// <summary>
    /// Setup Serilog logging.
    /// </summary>
    /// <param name="builder"></param>
    /// <returns></returns>
    public static WebApplicationBuilder SetupSerilogLogging(this WebApplicationBuilder builder)
    {
        Serilog.ILogger serilogLogger = new LoggerConfiguration()
            .ReadFrom.Configuration(builder.Configuration)
            .CreateLogger();

        builder.Logging.AddSerilog(serilogLogger);
        return builder;
    }
}
