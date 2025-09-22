using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Logging;
using Hope.Application.Common.Interfaces;

namespace Hope.Infrastructure.HealthChecks;

/// <summary>
/// Application-specific health check
/// </summary>
public class ApplicationHealthCheck : IHealthCheck
{
    private readonly ILogger<ApplicationHealthCheck> _logger;
    private readonly ITenantContext _tenantContext;

    public ApplicationHealthCheck(
        ILogger<ApplicationHealthCheck> logger,
        ITenantContext tenantContext)
    {
        _logger = logger;
        _tenantContext = tenantContext;
    }

    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var data = new Dictionary<string, object>
            {
                ["timestamp"] = DateTime.UtcNow,
                ["environment"] = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Unknown",
                ["machineName"] = Environment.MachineName,
                ["processId"] = Environment.ProcessId,
                ["workingSet"] = Environment.WorkingSet,
                ["managedMemory"] = GC.GetTotalMemory(false),
                ["gcGen0Collections"] = GC.CollectionCount(0),
                ["gcGen1Collections"] = GC.CollectionCount(1),
                ["gcGen2Collections"] = GC.CollectionCount(2),
                ["threadCount"] = Environment.ProcessorCount
            };

            // Check critical application services
            var issues = new List<string>();

            // Validate tenant context is functioning
            try
            {
                var hasValidContext = _tenantContext != null;
                data["tenantContextAvailable"] = hasValidContext;
                
                if (!hasValidContext)
                {
                    issues.Add("Tenant context is not available");
                }
            }
            catch (Exception ex)
            {
                issues.Add($"Tenant context error: {ex.Message}");
                data["tenantContextError"] = ex.Message;
            }

            // Check memory usage
            var memoryUsageMB = Environment.WorkingSet / 1024.0 / 1024.0;
            data["memoryUsageMB"] = memoryUsageMB;
            
            if (memoryUsageMB > 2048) // 2GB threshold
            {
                issues.Add($"High memory usage: {memoryUsageMB:F0}MB");
            }

            // Check GC pressure
            var gen2Collections = GC.CollectionCount(2);
            data["gen2Collections"] = gen2Collections;
            
            if (gen2Collections > 100)
            {
                issues.Add($"High GC pressure: {gen2Collections} Gen2 collections");
            }

            // Determine health status
            if (issues.Any())
            {
                return HealthCheckResult.Degraded(
                    "Application health check completed with issues",
                    data: data);
            }

            return HealthCheckResult.Healthy(
                "Application is running normally",
                data: data);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Application health check failed");
            
            return HealthCheckResult.Unhealthy(
                "Application health check failed",
                ex,
                new Dictionary<string, object>
                {
                    ["timestamp"] = DateTime.UtcNow,
                    ["error"] = ex.Message
                });
        }
    }
}