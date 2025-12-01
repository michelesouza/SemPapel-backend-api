using Microsoft.ApplicationInsights.Extensibility;
using Serilog;
using Serilog.Exceptions;
using AtendimentoSemPapel.WebApi.Utils.DefaultLogger;
using AtendimentoSemPapel.WebApi.Utils.DefaultLogger.Interfaces;

namespace AtendimentoSemPapel.WebApi.Utils.Extensions.Startup;

/// <summary>
/// Classe utilizada para configurar o log em Serilog + application insights. Quando em localhost, o log será apenas em console.
/// </summary>
public static class LogExtensions
{
    #region Propriedades

    private static string LoggerOutPutTemplate => "[{Timestamp:HH:mm:ss} {Level:u3}] {Message:lj}{NewLine}{Exception}";

    #endregion


    #region Métodos públicos

    public static IHostBuilder AdicionarLog(
        this IHostBuilder hostBuilder,
        IServiceCollection services,
        IConfiguration configuration
    )
    {
        // ou pega da variável de ambiente ou da configuration
        var appInsightsKey = Environment.GetEnvironmentVariable("APPLICATIONINSIGHTS_CONNECTION_STRING") ??
            configuration.GetValue<string>("APPLICATIONINSIGHTS_CONNECTION_STRING");

        // log only in console when in localhost
        if (string.IsNullOrEmpty(appInsightsKey))
        {
            hostBuilder.UseSerilog((hostContext, serviceProvider, loggerConfiguration) =>
            {
                loggerConfiguration
                    .ReadFrom.Configuration(configuration)
                    .Enrich.WithCorrelationIdHeader("IdRequisicao")
                    .Enrich.WithExceptionDetails()
                    .Destructure.ToMaximumCollectionCount(10)
                    .Destructure.ToMaximumDepth(4)
                    .WriteTo.Console(outputTemplate: LoggerOutPutTemplate);
            });
        }
        else
        {
            services.AddApplicationInsightsTelemetry(opt =>
            {
                // ou pega da variável de ambiente ou da configuration
                opt.EnableAdaptiveSampling = Environment.GetEnvironmentVariable("APPLICATIONINSIGHTS_ENABLE_ADAPTIVE_SAMPLING") == "true" ||
                    configuration.GetValue<bool>("APPLICATIONINSIGHTS_ENABLE_ADAPTIVE_SAMPLING");
            });

            hostBuilder.UseSerilog((hostContext, serviceProvider, loggerConfiguration) =>
            {
                loggerConfiguration
                    .ReadFrom.Configuration(configuration)
                    .Enrich.WithCorrelationIdHeader("IdRequisicao")
                    .Enrich.WithExceptionDetails()
                    .Destructure.ToMaximumCollectionCount(10)
                    .Destructure.ToMaximumDepth(4)
                    .WriteTo.ApplicationInsights(serviceProvider.GetRequiredService<TelemetryConfiguration>(), TelemetryConverter.Traces)
                    .WriteTo.Console(outputTemplate: LoggerOutPutTemplate);
            });
        }

        services.AddSingleton<IDefaultAppLogger, DefaultAppLogger>();

        return hostBuilder;
    }

    #endregion
}
