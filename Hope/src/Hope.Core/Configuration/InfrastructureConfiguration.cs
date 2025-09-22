using System.ComponentModel.DataAnnotations;

namespace Hope.Core.Configuration;

/// <summary>
/// Redis caching configuration options
/// </summary>
public class RedisOptions
{
    public const string Section = "Redis";
    
    public bool Enabled { get; set; } = false;
    
    [Required(ErrorMessage = "Redis connection string is required when Redis is enabled")]
    public string ConnectionString { get; set; } = string.Empty;
    
    public string InstanceName { get; set; } = "Hope";
    public int Database { get; set; } = 0;
    
    [Range(1000, 30000, ErrorMessage = "Connect timeout must be between 1000 and 30000 milliseconds")]
    public int ConnectTimeout { get; set; } = 5000;
    
    [Range(1000, 30000, ErrorMessage = "Sync timeout must be between 1000 and 30000 milliseconds")]
    public int SyncTimeout { get; set; } = 5000;
}

/// <summary>
/// Azure cloud services configuration options
/// </summary>
public class AzureOptions
{
    public const string Section = "Azure";
    
    public bool Enabled { get; set; } = false;
    public string TenantId { get; set; } = string.Empty;
    public string ClientId { get; set; } = string.Empty;
    public string ClientSecret { get; set; } = string.Empty;
    public string StorageConnectionString { get; set; } = string.Empty;
    public string KeyVaultUrl { get; set; } = string.Empty;
    public string ServiceBusConnectionString { get; set; } = string.Empty;
    public string ApplicationInsightsConnectionString { get; set; } = string.Empty;
    public string CosmosDbConnectionString { get; set; } = string.Empty;
}

/// <summary>
/// Database configuration options
/// </summary>
public class DatabaseOptions
{
    public const string Section = "Database";
    
    [Required(ErrorMessage = "Database connection string is required")]
    public string ConnectionString { get; set; } = string.Empty;
    
    [Range(1, 300, ErrorMessage = "Command timeout must be between 1 and 300 seconds")]
    public int CommandTimeout { get; set; } = 30;
    
    [Range(0, 10, ErrorMessage = "Max retry count must be between 0 and 10")]
    public int MaxRetryCount { get; set; } = 3;
    
    public bool EnableSensitiveDataLogging { get; set; } = false;
    public bool EnableDetailedErrors { get; set; } = false;
    public bool EnableQuerySplittingBehavior { get; set; } = true;
    public bool EnableLazyLoading { get; set; } = false;
    public bool EnableQueryCaching { get; set; } = true;
    public bool EnableCompiledQueries { get; set; } = true;
    public bool EnableBulkOperations { get; set; } = true;
}