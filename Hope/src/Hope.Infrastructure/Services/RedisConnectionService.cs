using Hope.Core.Configuration;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Logging;
using StackExchange.Redis;

namespace Hope.Infrastructure.Services;

/// <summary>
/// Redis configuration and connection management service
/// </summary>
public class RedisConnectionService : IRedisConnectionService, IDisposable
{
    private readonly RedisOptions _options;
    private readonly ILogger<RedisConnectionService> _logger;
    private IConnectionMultiplexer? _connection;
    private IDatabase? _database;
    private readonly object _lock = new();
    private bool _disposed = false;

    public RedisConnectionService(IOptions<RedisOptions> options, ILogger<RedisConnectionService> logger)
    {
        _options = options.Value;
        _logger = logger;
    }

    public IConnectionMultiplexer Connection
    {
        get
        {
            if (_connection == null || !_connection.IsConnected)
            {
                lock (_lock)
                {
                    if (_connection == null || !_connection.IsConnected)
                    {
                        InitializeConnection();
                    }
                }
            }
            return _connection!;
        }
    }

    public IDatabase Database
    {
        get
        {
            if (_database == null)
            {
                lock (_lock)
                {
                    _database ??= Connection.GetDatabase(_options.Database);
                }
            }
            return _database;
        }
    }

    public bool IsEnabled => _options.Enabled;

    public bool IsConnected => _connection?.IsConnected ?? false;

    private void InitializeConnection()
    {
        try
        {
            if (!_options.Enabled || string.IsNullOrEmpty(_options.ConnectionString))
            {
                _logger.LogWarning("Redis is disabled or connection string is not configured");
                return;
            }

            var configuration = ConfigurationOptions.Parse(_options.ConnectionString);
            configuration.ConnectTimeout = _options.ConnectTimeout;
            configuration.SyncTimeout = _options.SyncTimeout;
            configuration.AbortOnConnectFail = false;
            configuration.ConnectRetry = 3;
            configuration.ReconnectRetryPolicy = new ExponentialRetry(1000, 5000);

            // Add connection event handlers
            configuration.ConfigurationChannel = "__redis_configuration";

            _connection = ConnectionMultiplexer.Connect(configuration);

            _connection.ConnectionFailed += (sender, args) =>
            {
                _logger.LogError("Redis connection failed: {EndPoint} - {FailureType}", 
                    args.EndPoint, args.FailureType);
            };

            _connection.ConnectionRestored += (sender, args) =>
            {
                _logger.LogInformation("Redis connection restored: {EndPoint}", args.EndPoint);
            };

            _connection.ErrorMessage += (sender, args) =>
            {
                _logger.LogError("Redis error: {Message}", args.Message);
            };

            _connection.InternalError += (sender, args) =>
            {
                _logger.LogError(args.Exception, "Redis internal error");
            };

            _database = _connection.GetDatabase(_options.Database);

            _logger.LogInformation("Redis connection established successfully. Database: {Database}, Instance: {Instance}", 
                _options.Database, _options.InstanceName);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to establish Redis connection");
            throw;
        }
    }

    public async Task<bool> TestConnectionAsync()
    {
        try
        {
            if (!IsEnabled)
            {
                _logger.LogWarning("Redis is disabled");
                return false;
            }

            var database = Database;
            var key = $"{_options.InstanceName}:health_check";
            var value = DateTime.UtcNow.Ticks.ToString();

            await database.StringSetAsync(key, value, TimeSpan.FromSeconds(10));
            var retrievedValue = await database.StringGetAsync(key);
            await database.KeyDeleteAsync(key);

            var success = retrievedValue == value;
            
            if (success)
            {
                _logger.LogDebug("Redis health check passed");
            }
            else
            {
                _logger.LogWarning("Redis health check failed - value mismatch");
            }

            return success;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Redis health check failed");
            return false;
        }
    }

    public async Task<RedisInfo> GetInfoAsync()
    {
        try
        {
            if (!IsEnabled || !IsConnected)
            {
                return new RedisInfo
                {
                    IsEnabled = IsEnabled,
                    IsConnected = false,
                    DatabaseCount = 0,
                    ConnectedClients = 0,
                    UsedMemory = 0,
                    KeyCount = 0
                };
            }

            var server = Connection.GetServer(Connection.GetEndPoints().First());
            var info = await server.InfoAsync();
            var keyCount = await Database.ExecuteAsync("DBSIZE");

            // Fix: Use proper parsing of Redis INFO response
            var infoDict = new Dictionary<string, string>();
            foreach (var section in info)
            {
                foreach (var item in section)
                {
                    infoDict[item.Key] = item.Value;
                }
            }

            return new RedisInfo
            {
                IsEnabled = true,
                IsConnected = true,
                DatabaseCount = int.Parse(infoDict.GetValueOrDefault("databases", "0")),
                ConnectedClients = int.Parse(infoDict.GetValueOrDefault("connected_clients", "0")),
                UsedMemory = long.Parse(infoDict.GetValueOrDefault("used_memory", "0")),
                KeyCount = (long)keyCount,
                Version = infoDict.GetValueOrDefault("redis_version", "Unknown"),
                Uptime = infoDict.GetValueOrDefault("uptime_in_seconds", "0")
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to get Redis info");
            return new RedisInfo
            {
                IsEnabled = IsEnabled,
                IsConnected = false,
                Error = ex.Message
            };
        }
    }

    public async Task FlushDatabaseAsync()
    {
        try
        {
            if (!IsEnabled || !IsConnected)
            {
                _logger.LogWarning("Cannot flush Redis database - not connected");
                return;
            }

            var server = Connection.GetServer(Connection.GetEndPoints().First());
            await server.FlushDatabaseAsync(_options.Database);
            
            _logger.LogInformation("Redis database {Database} flushed successfully", _options.Database);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to flush Redis database {Database}", _options.Database);
            throw;
        }
    }

    public void Dispose()
    {
        if (!_disposed)
        {
            try
            {
                _connection?.Dispose();
                _logger.LogInformation("Redis connection disposed");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error disposing Redis connection");
            }
            finally
            {
                _disposed = true;
            }
        }
    }
}

/// <summary>
/// Redis connection service interface
/// </summary>
public interface IRedisConnectionService
{
    IConnectionMultiplexer Connection { get; }
    IDatabase Database { get; }
    bool IsEnabled { get; }
    bool IsConnected { get; }
    Task<bool> TestConnectionAsync();
    Task<RedisInfo> GetInfoAsync();
    Task FlushDatabaseAsync();
}

/// <summary>
/// Redis information model
/// </summary>
public class RedisInfo
{
    public bool IsEnabled { get; set; }
    public bool IsConnected { get; set; }
    public int DatabaseCount { get; set; }
    public int ConnectedClients { get; set; }
    public long UsedMemory { get; set; }
    public long KeyCount { get; set; }
    public string Version { get; set; } = string.Empty;
    public string Uptime { get; set; } = string.Empty;
    public string? Error { get; set; }
}