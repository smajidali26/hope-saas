using System.Diagnostics;
using System.Diagnostics.Metrics;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using OpenTelemetry.Trace;

namespace Hope.Infrastructure.Observability;

/// <summary>
/// Telemetry service for application metrics and tracing
/// </summary>
public class TelemetryService : ITelemetryService, IDisposable
{
    private readonly ILogger<TelemetryService> _logger;
    private readonly ActivitySource _activitySource;
    private readonly Meter _meter;
    
    // Counters
    private readonly Counter<int> _requestCounter;
    private readonly Counter<int> _errorCounter;
    private readonly Counter<int> _cacheHitCounter;
    private readonly Counter<int> _cacheMissCounter;
    
    // Histograms
    private readonly Histogram<double> _requestDurationHistogram;
    private readonly Histogram<double> _databaseQueryDurationHistogram;
    
    public TelemetryService(ILogger<TelemetryService> logger)
    {
        _logger = logger;
        _activitySource = new ActivitySource("Hope.Infrastructure");
        _meter = new Meter("Hope.Infrastructure");
        
        // Initialize counters
        _requestCounter = _meter.CreateCounter<int>("hope_requests_total", "Total number of HTTP requests");
        _errorCounter = _meter.CreateCounter<int>("hope_errors_total", "Total number of errors");
        _cacheHitCounter = _meter.CreateCounter<int>("hope_cache_hits_total", "Total number of cache hits");
        _cacheMissCounter = _meter.CreateCounter<int>("hope_cache_misses_total", "Total number of cache misses");
        
        // Initialize histograms
        _requestDurationHistogram = _meter.CreateHistogram<double>("hope_request_duration_seconds", "HTTP request duration");
        _databaseQueryDurationHistogram = _meter.CreateHistogram<double>("hope_database_query_duration_seconds", "Database query duration");
    }

    public Activity? StartActivity(string name, ActivityKind kind = ActivityKind.Internal)
    {
        return _activitySource.StartActivity(name, kind);
    }

    public void RecordRequest(string method, string endpoint, int statusCode, double duration)
    {
        var tags = new TagList
        {
            { "method", method },
            { "endpoint", endpoint },
            { "status_code", statusCode.ToString() }
        };

        _requestCounter.Add(1, tags);
        _requestDurationHistogram.Record(duration, tags);
    }

    public void RecordError(string errorType, string operation)
    {
        var tags = new TagList
        {
            { "error_type", errorType },
            { "operation", operation }
        };

        _errorCounter.Add(1, tags);
        _logger.LogError("Error recorded: {ErrorType} in {Operation}", errorType, operation);
    }

    public void RecordCacheHit(string cacheKey, string cacheType = "memory")
    {
        var tags = new TagList
        {
            { "cache_key", cacheKey },
            { "cache_type", cacheType }
        };

        _cacheHitCounter.Add(1, tags);
    }

    public void RecordCacheMiss(string cacheKey, string cacheType = "memory")
    {
        var tags = new TagList
        {
            { "cache_key", cacheKey },
            { "cache_type", cacheType }
        };

        _cacheMissCounter.Add(1, tags);
    }

    public void RecordDatabaseQuery(string operation, double duration, bool success = true)
    {
        var tags = new TagList
        {
            { "operation", operation },
            { "success", success.ToString() }
        };

        _databaseQueryDurationHistogram.Record(duration, tags);
    }

    public void RecordCustomMetric(string name, double value, TagList? tags = null)
    {
        using var activity = _activitySource.StartActivity($"custom_metric_{name}");
        activity?.SetTag("metric_name", name);
        activity?.SetTag("metric_value", value);
        
        if (tags.HasValue)
        {
            foreach (var tag in tags.Value)
            {
                activity?.SetTag(tag.Key, tag.Value);
            }
        }

        _logger.LogInformation("Custom metric recorded: {MetricName} = {Value}", name, value);
    }

    public void Dispose()
    {
        _activitySource?.Dispose();
        _meter?.Dispose();
    }
}

/// <summary>
/// Telemetry service interface
/// </summary>
public interface ITelemetryService
{
    Activity? StartActivity(string name, ActivityKind kind = ActivityKind.Internal);
    void RecordRequest(string method, string endpoint, int statusCode, double duration);
    void RecordError(string errorType, string operation);
    void RecordCacheHit(string cacheKey, string cacheType = "memory");
    void RecordCacheMiss(string cacheKey, string cacheType = "memory");
    void RecordDatabaseQuery(string operation, double duration, bool success = true);
    void RecordCustomMetric(string name, double value, TagList? tags = null);
}