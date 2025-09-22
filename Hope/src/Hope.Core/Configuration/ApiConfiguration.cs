using System.ComponentModel.DataAnnotations;

namespace Hope.Core.Configuration;

/// <summary>
/// API configuration options for web services
/// </summary>
public class ApiOptions
{
    public const string Section = "Api";
    
    public bool EnableSwagger { get; set; } = true;
    public bool EnableVersioning { get; set; } = true;
    public string DefaultVersion { get; set; } = "1.0";
    public bool EnableCompression { get; set; } = false;
    public bool EnableResponseCaching { get; set; } = false;
    public int DefaultCacheTimeSeconds { get; set; } = 60;
}

/// <summary>
/// Security configuration options for authentication and authorization
/// </summary>
public class SecurityOptions
{
    public const string Section = "Security";
    
    public bool EnableCors { get; set; } = true;
    public bool EnableRateLimiting { get; set; } = false;
    
    [Range(1, int.MaxValue, ErrorMessage = "Rate limit requests must be greater than 0")]
    public int RateLimitRequests { get; set; } = 100;
    
    public TimeSpan RateLimitWindow { get; set; } = TimeSpan.FromMinutes(1);
    public string[] AllowedOrigins { get; set; } = Array.Empty<string>();
    public bool EnableDataProtection { get; set; } = true;
    public string DataProtectionKeyPath { get; set; } = "keys";
    public bool UseAzureKeyVault { get; set; } = false;
}

/// <summary>
/// Performance monitoring configuration options
/// </summary>
public class PerformanceOptions
{
    public const string Section = "Performance";
    
    public bool EnableMiniProfiler { get; set; } = false;
    public bool EnableDatabaseProfiling { get; set; } = false;
    public bool EnableBenchmarking { get; set; } = false;
    
    [Range(1, int.MaxValue, ErrorMessage = "Slow query threshold must be greater than 0")]
    public int SlowQueryThresholdMs { get; set; } = 1000;
    
    public bool LogSlowQueries { get; set; } = false;
}