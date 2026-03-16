using Microsoft.Extensions.Configuration;
using Serilog;
using Serilog.Events;
using Serilog.Sinks.Spectre;

namespace OpenIdentity.Infrastructure.Logging;

/// <summary>
/// Initializes Serilog logger with environment-specific configuration
/// </summary>
internal static class LoggingInitializer
{
    public static void Initialize(IConfiguration configuration)
    {
        var environment = configuration.GetValue<string>("Environment") ?? "Production";

        var loggerConfiguration = new LoggerConfiguration()
            .MinimumLevel.Information()
            .MinimumLevel.Override("Microsoft.AspNetCore", LogEventLevel.Warning)
            .MinimumLevel.Override("Microsoft.EntityFrameworkCore", LogEventLevel.Warning)
            .Enrich.FromLogContext()
            .Enrich.WithProperty("Application", "OpenIdentity")
            .Enrich.WithProperty("Environment", environment);

        loggerConfiguration
            .WriteTo.Spectre();

        Log.Logger = loggerConfiguration.CreateLogger();
    }
}
