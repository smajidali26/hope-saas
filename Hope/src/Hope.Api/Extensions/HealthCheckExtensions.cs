using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Hope.Core.Configuration;

namespace Hope.Api.Extensions;

/// <summary>
/// Health check extensions for API configuration
/// </summary>
public static class HealthCheckExtensions
{
    /// <summary>
    /// Adds comprehensive health checks to the service collection
    /// </summary>
    /// <param name="services">Service collection</param>
    /// <param name="configuration">Configuration</param>
    /// <returns>Service collection for chaining</returns>
    public static IServiceCollection AddComprehensiveHealthChecks(this IServiceCollection services, IConfiguration configuration)
    {
        var healthChecksBuilder = services.AddHealthChecks();

        // Add database health checks
        var databaseOptions = configuration.GetSection(DatabaseOptions.Section).Get<DatabaseOptions>();
        if (!string.IsNullOrEmpty(databaseOptions?.ConnectionString))
        {
            healthChecksBuilder
                .AddSqlServer(
                    connectionString: databaseOptions.ConnectionString,
                    healthQuery: "SELECT 1;",
                    name: "database",
                    failureStatus: HealthStatus.Unhealthy,
                    tags: new[] { "db", "sql", "ready" });
        }

        // Add Redis health checks
        var redisOptions = configuration.GetSection(RedisOptions.Section).Get<RedisOptions>();
        if (redisOptions?.Enabled == true && !string.IsNullOrEmpty(redisOptions.ConnectionString))
        {
            healthChecksBuilder.AddRedis(
                redisConnectionString: redisOptions.ConnectionString,
                name: "redis",
                failureStatus: HealthStatus.Degraded,
                tags: new[] { "cache", "redis", "ready" });
        }

        // Add system health checks
        healthChecksBuilder
            .AddProcessAllocatedMemoryHealthCheck(
                maximumMegabytesAllocated: 2048,
                name: "memory",
                failureStatus: HealthStatus.Degraded,
                tags: new[] { "system", "memory" })
            .AddDiskStorageHealthCheck(
                options => options.AddDrive("C:\\", 1024),
                name: "disk-storage",
                failureStatus: HealthStatus.Degraded,
                tags: new[] { "system", "storage" })
            .AddPrivateMemoryHealthCheck(
                maximumMemoryBytes: 1536 * 1024 * 1024,
                name: "private-memory",
                failureStatus: HealthStatus.Degraded,
                tags: new[] { "system", "memory" });

        // Add external service health checks
        var externalServices = configuration.GetSection("ExternalServices").GetChildren();
        foreach (var service in externalServices)
        {
            var url = service["HealthCheckUrl"];
            if (!string.IsNullOrEmpty(url))
            {
                healthChecksBuilder.AddUrlGroup(
                    uris: new[] { new Uri(url) },
                    name: $"external-{service.Key}",
                    failureStatus: HealthStatus.Degraded,
                    tags: new[] { "external", service.Key });
            }
        }

        // Add Azure service health checks (if configured)
        var azureOptions = configuration.GetSection(AzureOptions.Section).Get<AzureOptions>();
        if (azureOptions?.Enabled == true)
        {
            if (!string.IsNullOrEmpty(azureOptions.StorageConnectionString))
            {
                healthChecksBuilder.AddAzureBlobStorage(
                    connectionString: azureOptions.StorageConnectionString,
                    name: "azure-blob-storage",
                    failureStatus: HealthStatus.Degraded,
                    tags: new[] { "azure", "storage" });
            }
        }

        // Add basic application health check
        healthChecksBuilder.AddCheck("application", () => HealthCheckResult.Healthy("Application is running"), tags: new[] { "application", "ready" });

        return services;
    }

    public static WebApplication MapHealthCheckEndpoints(this WebApplication app)
    {
        // Detailed health check endpoint
        app.MapHealthChecks("/health", new HealthCheckOptions
        {
            ResponseWriter = async (context, report) =>
            {
                var result = new
                {
                    status = report.Status.ToString(),
                    timestamp = DateTime.UtcNow,
                    duration = report.TotalDuration,
                    checks = report.Entries.Select(e => new
                    {
                        name = e.Key,
                        status = e.Value.Status.ToString(),
                        duration = e.Value.Duration,
                        description = e.Value.Description,
                        data = e.Value.Data,
                        exception = e.Value.Exception?.Message,
                        tags = e.Value.Tags
                    })
                };

                context.Response.ContentType = "application/json";
                await context.Response.WriteAsync(System.Text.Json.JsonSerializer.Serialize(result, new System.Text.Json.JsonSerializerOptions
                {
                    PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase,
                    WriteIndented = true
                }));
            }
        });

        // Readiness probe for Kubernetes
        app.MapHealthChecks("/health/ready", new HealthCheckOptions
        {
            Predicate = check => check.Tags.Contains("ready"),
            ResponseWriter = async (context, report) =>
            {
                await context.Response.WriteAsync(report.Status == HealthStatus.Healthy ? "Healthy" : "Unhealthy");
            }
        });

        // Liveness probe for Kubernetes
        app.MapHealthChecks("/health/live", new HealthCheckOptions
        {
            Predicate = _ => false, // Exclude all checks - just return that the app is running
            ResponseWriter = async (context, report) =>
            {
                await context.Response.WriteAsync("Healthy");
            }
        });

        // System health check (memory, disk, etc.)
        app.MapHealthChecks("/health/system", new HealthCheckOptions
        {
            Predicate = check => check.Tags.Contains("system"),
            ResponseWriter = async (context, report) =>
            {
                var result = new
                {
                    status = report.Status.ToString(),
                    checks = report.Entries.Where(e => e.Value.Tags.Contains("system")).Select(e => new
                    {
                        name = e.Key,
                        status = e.Value.Status.ToString(),
                        data = e.Value.Data
                    })
                };

                context.Response.ContentType = "application/json";
                await context.Response.WriteAsync(System.Text.Json.JsonSerializer.Serialize(result));
            }
        });

        // Database health check
        app.MapHealthChecks("/health/database", new HealthCheckOptions
        {
            Predicate = check => check.Tags.Contains("db"),
            ResponseWriter = async (context, report) =>
            {
                await context.Response.WriteAsync(report.Status == HealthStatus.Healthy ? "Database is healthy" : "Database is unhealthy");
            }
        });

        return app;
    }
}