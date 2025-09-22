using System.Diagnostics;
using System.Diagnostics.Metrics;
using Microsoft.Extensions.Logging;
using Hope.Application.Common.Interfaces;

namespace Hope.Infrastructure.Observability;

/// <summary>
/// Adapter to bridge between the Application and Infrastructure telemetry service interfaces
/// </summary>
public class TelemetryServiceAdapter : Hope.Application.Common.Interfaces.ITelemetryService
{
    private readonly Hope.Infrastructure.Observability.ITelemetryService _infrastructureTelemetry;
    private readonly ILogger<TelemetryServiceAdapter> _logger;
    private readonly ActivitySource _activitySource;
    private readonly TelemetryStatistics _statistics;

    public TelemetryServiceAdapter(
        Hope.Infrastructure.Observability.ITelemetryService infrastructureTelemetry,
        ILogger<TelemetryServiceAdapter> logger)
    {
        _infrastructureTelemetry = infrastructureTelemetry;
        _logger = logger;
        _activitySource = new ActivitySource("Hope.Application");
        _statistics = new TelemetryStatistics();
    }

    public void RecordMetric(string name, double value, Dictionary<string, object>? tags = null)
    {
        var tagList = ConvertToTagList(tags);
        _infrastructureTelemetry.RecordCustomMetric(name, value, tagList);
        _statistics.TotalMetrics++;
        _statistics.LastMetricAt = DateTime.UtcNow;
    }

    public void IncrementCounter(string name, Dictionary<string, object>? tags = null)
    {
        var tagList = ConvertToTagList(tags);
        _infrastructureTelemetry.RecordCustomMetric($"{name}_total", 1, tagList);
        _statistics.TotalCounters++;
        _statistics.LastMetricAt = DateTime.UtcNow;
    }

    public void RecordHistogram(string name, double value, Dictionary<string, object>? tags = null)
    {
        var tagList = ConvertToTagList(tags);
        _infrastructureTelemetry.RecordCustomMetric($"{name}_histogram", value, tagList);
        _statistics.TotalHistograms++;
        _statistics.LastMetricAt = DateTime.UtcNow;
    }

    public void RecordDuration(string name, TimeSpan duration, Dictionary<string, object>? tags = null)
    {
        var tagList = ConvertToTagList(tags);
        _infrastructureTelemetry.RecordCustomMetric($"{name}_duration_seconds", duration.TotalSeconds, tagList);
        _statistics.TotalMetrics++;
        _statistics.LastMetricAt = DateTime.UtcNow;
    }

    public IDisposable StartActivity(string name, Dictionary<string, object>? tags = null)
    {
        var activity = _infrastructureTelemetry.StartActivity(name, ActivityKind.Internal);
        
        if (activity != null && tags != null)
        {
            foreach (var tag in tags)
            {
                activity.SetTag(tag.Key, tag.Value?.ToString());
            }
        }

        _statistics.TotalActivities++;
        return new ActivityWrapper(activity);
    }

    public void AddTag(string key, object value)
    {
        Activity.Current?.SetTag(key, value?.ToString());
    }

    public void RecordException(Exception exception, Dictionary<string, object>? tags = null)
    {
        _infrastructureTelemetry.RecordError(exception.GetType().Name, exception.Message);
        
        using var activity = _infrastructureTelemetry.StartActivity("exception", ActivityKind.Internal);
        activity?.SetTag("exception.type", exception.GetType().Name);
        activity?.SetTag("exception.message", exception.Message);
        activity?.SetTag("exception.stacktrace", exception.StackTrace);

        if (tags != null)
        {
            foreach (var tag in tags)
            {
                activity?.SetTag(tag.Key, tag.Value?.ToString());
            }
        }

        _statistics.TotalExceptions++;
        _logger.LogError(exception, "Exception recorded: {ExceptionType} - {Message}", exception.GetType().Name, exception.Message);
    }

    public TelemetryStatistics GetStatistics()
    {
        return _statistics;
    }

    private static TagList? ConvertToTagList(Dictionary<string, object>? tags)
    {
        if (tags == null || !tags.Any())
            return null;

        var tagList = new TagList();
        foreach (var tag in tags)
        {
            tagList.Add(tag.Key, tag.Value?.ToString());
        }
        return tagList;
    }

    private class ActivityWrapper : IDisposable
    {
        private readonly Activity? _activity;

        public ActivityWrapper(Activity? activity)
        {
            _activity = activity;
        }

        public void Dispose()
        {
            _activity?.Dispose();
        }
    }
}