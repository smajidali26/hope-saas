using System.ComponentModel.DataAnnotations;

namespace Hope.Core.Configuration;

/// <summary>
/// Background job processing configuration options
/// </summary>
public class BackgroundJobOptions
{
    public const string Section = "BackgroundJobs";
    
    public bool EnableQuartz { get; set; } = false;
    public bool EnableHangfire { get; set; } = false;
    
    [Required(ErrorMessage = "Hangfire connection string is required when Hangfire is enabled")]
    public string HangfireConnectionString { get; set; } = string.Empty;
    
    [Range(1, 50, ErrorMessage = "Max concurrent jobs must be between 1 and 50")]
    public int MaxConcurrentJobs { get; set; } = 5;
    
    public bool EnableDashboard { get; set; } = false;
    public string DashboardPath { get; set; } = "/hangfire";
}

/// <summary>
/// OpenTelemetry observability configuration options
/// </summary>
public class OpenTelemetryOptions
{
    public const string Section = "OpenTelemetry";
    
    public bool Enabled { get; set; } = false;
    public string ServiceName { get; set; } = "Hope.Api";
    public string ServiceVersion { get; set; } = "1.0.0";
    public bool EnableConsoleExporter { get; set; } = false;
    public bool EnableOtlpExporter { get; set; } = false;
    public string OtlpEndpoint { get; set; } = string.Empty;
    public bool EnableJaegerExporter { get; set; } = false;
    public string JaegerEndpoint { get; set; } = string.Empty;
    public bool EnablePrometheusExporter { get; set; } = false;
    public string PrometheusEndpoint { get; set; } = "/metrics";
}