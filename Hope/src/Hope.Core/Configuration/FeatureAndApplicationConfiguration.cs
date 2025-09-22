using System.ComponentModel.DataAnnotations;

namespace Hope.Core.Configuration;

/// <summary>
/// Feature flags configuration options for enabling/disabling application features
/// </summary>
public class FeatureFlagsOptions
{
    public const string Section = "FeatureFlags";
    
    public bool EnableAdvancedAnalytics { get; set; } = false;
    public bool EnableAIFeatures { get; set; } = false;
    public bool EnableRealTimeNotifications { get; set; } = false;
    public bool EnableAdvancedReporting { get; set; } = false;
    public bool EnableApiVersioning { get; set; } = true;
    public bool EnableAuditLogging { get; set; } = true;
    public bool EnablePerformanceMonitoring { get; set; } = false;
    public bool EnableMultiTenancy { get; set; } = true;
    public bool EnableGuestPortal { get; set; } = false;
    public bool EnableMobileApp { get; set; } = false;
}

/// <summary>
/// Resilience and retry configuration options for fault tolerance
/// </summary>
public class ResilienceOptions
{
    public const string Section = "Resilience";
    
    public bool EnableCircuitBreaker { get; set; } = false;
    
    [Range(1, 100, ErrorMessage = "Circuit breaker failure threshold must be between 1 and 100")]
    public int CircuitBreakerFailureThreshold { get; set; } = 10;
    
    public TimeSpan CircuitBreakerTimeout { get; set; } = TimeSpan.FromSeconds(15);
    public bool EnableRetryPolicy { get; set; } = true;
    
    [Range(1, 10, ErrorMessage = "Max retry attempts must be between 1 and 10")]
    public int MaxRetryAttempts { get; set; } = 3;
    
    public TimeSpan RetryDelay { get; set; } = TimeSpan.FromSeconds(1);
    public bool EnableTimeout { get; set; } = true;
    public TimeSpan DefaultTimeout { get; set; } = TimeSpan.FromMinutes(1);
    public bool EnableBulkhead { get; set; } = false;
    
    [Range(1, 100, ErrorMessage = "Bulkhead max parallelization must be between 1 and 100")]
    public int BulkheadMaxParallelization { get; set; } = 20;
    
    [Range(1, 1000, ErrorMessage = "Bulkhead max queued actions must be between 1 and 1000")]
    public int BulkheadMaxQueuedActions { get; set; } = 200;
}

/// <summary>
/// Application-wide configuration options
/// </summary>
public class ApplicationOptions
{
    public const string Section = "Application";
    
    public string Name { get; set; } = "Hope SaaS Platform";
    public string Version { get; set; } = "1.0.0";
    public string Environment { get; set; } = "Development";
    public bool EnableHealthChecks { get; set; } = true;
    
    [Range(1, 1000, ErrorMessage = "Default page size must be between 1 and 1000")]
    public int DefaultPageSize { get; set; } = 10;
    
    [Range(1, 1000, ErrorMessage = "Max page size must be between 1 and 1000")]
    public int MaxPageSize { get; set; } = 100;
    
    public string TimeZone { get; set; } = "UTC";
    public string Culture { get; set; } = "en-US";
}