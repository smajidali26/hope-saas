using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using System.Reflection;
using Hope.Core.Configuration;
using Microsoft.Extensions.Options;

namespace Hope.Api.Controllers;

/// <summary>
/// Controller for telemetry and monitoring dashboards
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Tags("Monitoring")]
public class TelemetryController : ControllerBase
{
    private readonly ILogger<TelemetryController> _logger;
    private readonly OpenTelemetryOptions _telemetryOptions;
    private readonly PerformanceOptions _performanceOptions;

    /// <summary>
    /// Initializes a new instance of the TelemetryController
    /// </summary>
    /// <param name="logger">Logger</param>
    /// <param name="telemetryOptions">OpenTelemetry options</param>
    /// <param name="performanceOptions">Performance options</param>
    public TelemetryController(
        ILogger<TelemetryController> logger,
        IOptions<OpenTelemetryOptions> telemetryOptions,
        IOptions<PerformanceOptions> performanceOptions)
    {
        _logger = logger;
        _telemetryOptions = telemetryOptions.Value;
        _performanceOptions = performanceOptions.Value;
    }

    /// <summary>
    /// Get application metrics dashboard
    /// </summary>
    [HttpGet("dashboard")]
    public ActionResult<object> GetDashboard()
    {
        var dashboard = new
        {
            Application = new
            {
                Name = "Hope SaaS Platform",
                Version = Assembly.GetExecutingAssembly().GetName().Version?.ToString(),
                Environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT"),
                StartTime = Process.GetCurrentProcess().StartTime,
                Uptime = DateTime.UtcNow - Process.GetCurrentProcess().StartTime
            },
            System = new
            {
                MachineName = Environment.MachineName,
                ProcessorCount = Environment.ProcessorCount,
                WorkingSet = GC.GetTotalMemory(false),
                GCCollections = new
                {
                    Gen0 = GC.CollectionCount(0),
                    Gen1 = GC.CollectionCount(1),
                    Gen2 = GC.CollectionCount(2)
                }
            },
            Telemetry = new
            {
                OpenTelemetryEnabled = _telemetryOptions.Enabled,
                ServiceName = _telemetryOptions.ServiceName,
                ServiceVersion = _telemetryOptions.ServiceVersion,
                Exporters = new
                {
                    Console = _telemetryOptions.EnableConsoleExporter,
                    OTLP = _telemetryOptions.EnableOtlpExporter,
                    Jaeger = _telemetryOptions.EnableJaegerExporter,
                    Prometheus = _telemetryOptions.EnablePrometheusExporter
                }
            },
            Performance = new
            {
                MiniProfilerEnabled = _performanceOptions.EnableMiniProfiler,
                DatabaseProfilingEnabled = _performanceOptions.EnableDatabaseProfiling,
                BenchmarkingEnabled = _performanceOptions.EnableBenchmarking,
                SlowQueryThreshold = _performanceOptions.SlowQueryThresholdMs,
                LogSlowQueries = _performanceOptions.LogSlowQueries
            },
            Links = new
            {
                Health = "/health",
                Profiler = _performanceOptions.EnableMiniProfiler ? "/profiler/results-index" : null,
                Metrics = _telemetryOptions.EnablePrometheusExporter ? _telemetryOptions.PrometheusEndpoint : null
            }
        };

        return Ok(dashboard);
    }

    /// <summary>
    /// Get system performance metrics
    /// </summary>
    [HttpGet("metrics/system")]
    public ActionResult<object> GetSystemMetrics()
    {
        var process = Process.GetCurrentProcess();
        
        var metrics = new
        {
            Timestamp = DateTime.UtcNow,
            Memory = new
            {
                WorkingSet = process.WorkingSet64,
                PrivateMemory = process.PrivateMemorySize64,
                VirtualMemory = process.VirtualMemorySize64,
                ManagedMemory = GC.GetTotalMemory(false),
                AvailableMemory = GC.GetTotalMemory(true)
            },
            CPU = new
            {
                ProcessorTime = process.TotalProcessorTime.TotalMilliseconds,
                UserProcessorTime = process.UserProcessorTime.TotalMilliseconds,
                Threads = process.Threads.Count
            },
            GarbageCollection = new
            {
                Gen0Collections = GC.CollectionCount(0),
                Gen1Collections = GC.CollectionCount(1),
                Gen2Collections = GC.CollectionCount(2),
                TotalMemory = GC.GetTotalMemory(false),
                MaxGeneration = GC.MaxGeneration
            },
            Process = new
            {
                Id = process.Id,
                Name = process.ProcessName,
                StartTime = process.StartTime,
                Uptime = DateTime.UtcNow - process.StartTime,
                HandlesCount = process.HandleCount
            }
        };

        return Ok(metrics);
    }

    /// <summary>
    /// Get application health summary
    /// </summary>
    [HttpGet("health/summary")]
    public async Task<ActionResult<object>> GetHealthSummary([FromServices] IServiceProvider serviceProvider)
    {
        try
        {
            var healthCheckService = serviceProvider.GetService<Microsoft.Extensions.Diagnostics.HealthChecks.HealthCheckService>();
            if (healthCheckService == null)
            {
                return Ok(new { Status = "Health checks not configured" });
            }

            var healthReport = await healthCheckService.CheckHealthAsync();
            
            var summary = new
            {
                Status = healthReport.Status.ToString(),
                TotalDuration = healthReport.TotalDuration.TotalMilliseconds,
                Timestamp = DateTime.UtcNow,
                ChecksCount = healthReport.Entries.Count,
                HealthyChecks = healthReport.Entries.Count(e => e.Value.Status == Microsoft.Extensions.Diagnostics.HealthChecks.HealthStatus.Healthy),
                DegradedChecks = healthReport.Entries.Count(e => e.Value.Status == Microsoft.Extensions.Diagnostics.HealthChecks.HealthStatus.Degraded),
                UnhealthyChecks = healthReport.Entries.Count(e => e.Value.Status == Microsoft.Extensions.Diagnostics.HealthChecks.HealthStatus.Unhealthy),
                Categories = healthReport.Entries
                    .SelectMany(e => e.Value.Tags)
                    .Distinct()
                    .Select(tag => new
                    {
                        Category = tag,
                        Count = healthReport.Entries.Count(e => e.Value.Tags.Contains(tag)),
                        Status = healthReport.Entries
                            .Where(e => e.Value.Tags.Contains(tag))
                            .All(e => e.Value.Status == Microsoft.Extensions.Diagnostics.HealthChecks.HealthStatus.Healthy) 
                            ? "Healthy" : "Degraded"
                    })
            };

            return Ok(summary);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting health summary");
            return StatusCode(500, new { Error = "Failed to get health summary" });
        }
    }

    /// <summary>
    /// Record custom application metric
    /// </summary>
    [HttpPost("metrics/custom")]
    public ActionResult RecordCustomMetric([FromBody] CustomMetricRequest request)
    {
        try
        {
            _logger.LogInformation("Custom metric recorded: {MetricName} = {Value}", request.Name, request.Value);
            return Ok(new { Message = "Metric recorded successfully" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error recording custom metric: {MetricName}", request.Name);
            return BadRequest(new { Error = "Failed to record metric" });
        }
    }

    /// <summary>
    /// Get telemetry configuration
    /// </summary>
    [HttpGet("config")]
    public ActionResult<object> GetTelemetryConfig()
    {
        var config = new
        {
            OpenTelemetry = new
            {
                Enabled = _telemetryOptions.Enabled,
                ServiceName = _telemetryOptions.ServiceName,
                ServiceVersion = _telemetryOptions.ServiceVersion,
                Exporters = new
                {
                    Console = _telemetryOptions.EnableConsoleExporter,
                    OTLP = new
                    {
                        Enabled = _telemetryOptions.EnableOtlpExporter,
                        Endpoint = _telemetryOptions.OtlpEndpoint
                    },
                    Jaeger = new
                    {
                        Enabled = _telemetryOptions.EnableJaegerExporter,
                        Endpoint = _telemetryOptions.JaegerEndpoint
                    },
                    Prometheus = new
                    {
                        Enabled = _telemetryOptions.EnablePrometheusExporter,
                        Endpoint = _telemetryOptions.PrometheusEndpoint
                    }
                }
            },
            Performance = new
            {
                MiniProfiler = _performanceOptions.EnableMiniProfiler,
                DatabaseProfiling = _performanceOptions.EnableDatabaseProfiling,
                Benchmarking = _performanceOptions.EnableBenchmarking,
                SlowQueryThreshold = _performanceOptions.SlowQueryThresholdMs,
                LogSlowQueries = _performanceOptions.LogSlowQueries
            }
        };

        return Ok(config);
    }
}

/// <summary>
/// Request model for custom metrics
/// </summary>
public class CustomMetricRequest
{
    /// <summary>
    /// Name of the metric
    /// </summary>
    public string Name { get; set; } = string.Empty;
    
    /// <summary>
    /// Value of the metric
    /// </summary>
    public double Value { get; set; }
    
    /// <summary>
    /// Optional tags for the metric
    /// </summary>
    public Dictionary<string, object?>? Tags { get; set; }
}