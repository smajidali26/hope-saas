using Hope.Infrastructure;
using Hope.Infrastructure.Configuration;
using Hope.Infrastructure.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Hope.Database.Console;

/// <summary>
/// Console application for database management operations
/// </summary>
class Program
{
    static async Task Main(string[] args)
    {
        // Build configuration
        var configuration = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", optional: false)
            .AddJsonFile("appsettings.Development.json", optional: true)
            .AddEnvironmentVariables()
            .Build();

        // Setup DI container
        var services = new ServiceCollection();
        
        services.AddLogging(builder =>
        {
            builder.AddConsole();
            builder.SetMinimumLevel(LogLevel.Information);
        });

        services.AddConfigurationValidation(configuration);
        services.AddInfrastructure(configuration);

        var serviceProvider = services.BuildServiceProvider();
        var logger = serviceProvider.GetRequiredService<ILogger<Program>>();

        try
        {
            logger.LogInformation("Hope SaaS Database Management Console");
            logger.LogInformation("=======================================");

            if (args.Length == 0)
            {
                ShowHelp();
                return;
            }

            var command = args[0].ToLowerInvariant();
            var dbInitializer = serviceProvider.GetRequiredService<IDatabaseInitializationService>();

            switch (command)
            {
                case "init":
                case "initialize":
                    logger.LogInformation("Initializing database...");
                    await dbInitializer.InitializeDatabaseAsync();
                    logger.LogInformation("Database initialization completed");
                    break;

                case "seed":
                    logger.LogInformation("Seeding initial data...");
                    await dbInitializer.SeedInitialDataAsync();
                    logger.LogInformation("Data seeding completed");
                    break;

                case "reset":
                    logger.LogWarning("This will delete all data! Are you sure? (y/N)");
                    var confirmation = Console.ReadLine();
                    if (confirmation?.ToLowerInvariant() == "y" || confirmation?.ToLowerInvariant() == "yes")
                    {
                        logger.LogInformation("Resetting database...");
                        await dbInitializer.ResetDatabaseAsync();
                        await dbInitializer.SeedInitialDataAsync();
                        logger.LogInformation("Database reset completed");
                    }
                    else
                    {
                        logger.LogInformation("Database reset cancelled");
                    }
                    break;

                case "setup":
                    logger.LogInformation("Setting up database (initialize + seed)...");
                    await dbInitializer.InitializeDatabaseAsync();
                    await dbInitializer.SeedInitialDataAsync();
                    logger.LogInformation("Database setup completed");
                    break;

                default:
                    logger.LogError("Unknown command: {Command}", command);
                    ShowHelp();
                    break;
            }
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "An error occurred during database operation");
            Environment.Exit(1);
        }
    }

    static void ShowHelp()
    {
        Console.WriteLine();
        Console.WriteLine("Available commands:");
        Console.WriteLine("  init, initialize  - Create database schema");
        Console.WriteLine("  seed             - Seed initial data");
        Console.WriteLine("  reset            - Reset database (DELETE ALL DATA)");
        Console.WriteLine("  setup            - Initialize database and seed data");
        Console.WriteLine();
        Console.WriteLine("Usage: Hope.Database.Console <command>");
        Console.WriteLine("Example: Hope.Database.Console setup");
    }
}

/// <summary>
/// Copy the appsettings.json content here for the console app
/// </summary>
public class ConsoleAppSettings
{
    public const string AppSettingsContent = @"{
  ""Database"": {
    ""ConnectionString"": ""Data Source=MAJID-ALI;Initial Catalog=HOPE;Integrated Security=True;TrustServerCertificate=True"",
    ""CommandTimeout"": 60,
    ""MaxRetryCount"": 5,
    ""EnableSensitiveDataLogging"": true,
    ""EnableDetailedErrors"": true
  }
}";
}