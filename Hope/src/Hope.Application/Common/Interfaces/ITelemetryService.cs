namespace Hope.Application.Common.Interfaces;

/// <summary>
/// Telemetry service interface for collecting application metrics
/// </summary>
public interface ITelemetryService
{
    /// <summary>
    /// Records a custom metric
    /// </summary>
    void RecordMetric(string name, double value, Dictionary<string, object>? tags = null);

    /// <summary>
    /// Increments a counter metric
    /// </summary>
    void IncrementCounter(string name, Dictionary<string, object>? tags = null);

    /// <summary>
    /// Records a histogram value
    /// </summary>
    void RecordHistogram(string name, double value, Dictionary<string, object>? tags = null);

    /// <summary>
    /// Records the duration of an operation
    /// </summary>
    void RecordDuration(string name, TimeSpan duration, Dictionary<string, object>? tags = null);

    /// <summary>
    /// Starts a new activity for tracing
    /// </summary>
    IDisposable StartActivity(string name, Dictionary<string, object>? tags = null);

    /// <summary>
    /// Adds a tag to the current activity
    /// </summary>
    void AddTag(string key, object value);

    /// <summary>
    /// Records an exception
    /// </summary>
    void RecordException(Exception exception, Dictionary<string, object>? tags = null);

    /// <summary>
    /// Gets telemetry statistics
    /// </summary>
    TelemetryStatistics GetStatistics();
}

/// <summary>
/// Supporting class for telemetry statistics
/// </summary>
public class TelemetryStatistics
{
    public int TotalMetrics { get; set; }
    public int TotalCounters { get; set; }
    public int TotalHistograms { get; set; }
    public int TotalActivities { get; set; }
    public int TotalExceptions { get; set; }
    public DateTime LastMetricAt { get; set; }
}