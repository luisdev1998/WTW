using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Serilog;
using ClaimsReserving.Constants;
using ClaimsReserving.Interfaces;
using ClaimsReserving.Repositories;
using ClaimsReserving.Services;
using ClaimsReserving.Validation;
using ClaimsReserving.Writers;

namespace ClaimsReserving;

class Program
{
    static async Task<int> Main(string[] args)
    {
        var configuration = BuildConfiguration();
        ConfigureSerilog(configuration);

        try
        {
            var runId = Guid.NewGuid().ToString("N")[..8];

            if (args.Length < 2)
            {
                Log.Warning("Insufficient arguments. Expected: input_file output_file");
                return AppConstants.ExitCodes.InvalidArguments;
            }

            Log.Information("Input file:  {input_file}", args[0]);
            Log.Information("Output file: {output_file}", args[1]);

            using var provider = ConfigureServices(args[0], args[1]);

            var processor = provider.GetRequiredService<IClaimsProcessor>();
            var exitCode = await processor.ProcessAsync();

            Log.Information("=== Run {RunId} finished with exit code {ExitCode} ===", runId, exitCode);
            return exitCode;
        }
        catch (FileNotFoundException ex)
        {
            Log.Error(ex, "File not found: {Message}", ex.Message);
            return AppConstants.ExitCodes.FileNotFound;
        }
        catch (InvalidOperationException ex)
        {
            Log.Error(ex, "Invalid data: {Message}", ex.Message);
            return AppConstants.ExitCodes.InvalidData;
        }
        catch (OverflowException ex)
        {
            Log.Error(ex, "Arithmetic overflow: {Message}", ex.Message);
            return AppConstants.ExitCodes.Overflow;
        }
        catch (Exception ex)
        {
            Log.Fatal(ex, "Unexpected error: {Message}", ex.Message);
            return AppConstants.ExitCodes.UnexpectedError;
        }
        finally
        {
            Log.Information("Exit");
            await Log.CloseAndFlushAsync();
        }
    }

    private static IConfiguration BuildConfiguration()
    {
        return new ConfigurationBuilder()
            .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
            .AddJsonFile(AppConstants.Settings.FileName, optional: false)
            .Build();
    }

    private static void ConfigureSerilog(IConfiguration configuration)
    {
        string logPath = configuration[AppConstants.Settings.LogFilePathKey]
                         ?? AppConstants.Settings.DefaultLogFilePath;

        string levelStr = configuration[AppConstants.Settings.MinimumLevelKey]
                          ?? AppConstants.Settings.DefaultMinimumLevel;

        if (!Enum.TryParse<Serilog.Events.LogEventLevel>(levelStr, ignoreCase: true, out var level))
            level = Serilog.Events.LogEventLevel.Information;

        Log.Logger = new LoggerConfiguration()
            .MinimumLevel.Is(level)
            .WriteTo.Console(
                outputTemplate: AppConstants.Logging.ConsoleTemplate)
            .WriteTo.File(logPath,
                rollingInterval: RollingInterval.Day,
                outputTemplate: AppConstants.Logging.FileTemplate)
            .CreateLogger();

        Log.Information("Serilog configured. Log file: {LogPath}, Level: {Level}", logPath, level);
    }

    private static ServiceProvider ConfigureServices(string inputPath, string outputPath)
    {
        var services = new ServiceCollection();

        services.AddLogging(builder => builder.AddSerilog());

        services.AddSingleton<ClaimLineParser>();

        services.AddSingleton<IClaimsRepository>(sp =>
            new CsvClaimsRepository(
                inputPath,
                sp.GetRequiredService<ClaimLineParser>(),
                sp.GetRequiredService<ILogger<CsvClaimsRepository>>()));

        services.AddSingleton<ITriangleService, CumulativeTriangleService>();

        services.AddSingleton<IResultWriter>(sp =>
            new CsvResultWriter(
                outputPath,
                sp.GetRequiredService<ILogger<CsvResultWriter>>()));

        services.AddSingleton<IClaimsProcessor, ClaimsProcessor>();

        return services.BuildServiceProvider();
    }
}
