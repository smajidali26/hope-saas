using System.ComponentModel.DataAnnotations;

namespace Hope.Core.Configuration;

/// <summary>
/// JWT authentication configuration options
/// </summary>
public class JwtOptions
{
    public const string Section = "Jwt";
    
    [Required(ErrorMessage = "JWT Secret is required")]
    [MinLength(32, ErrorMessage = "JWT Secret must be at least 32 characters")]
    public string Secret { get; set; } = string.Empty;
    
    [Required(ErrorMessage = "JWT Issuer is required")]
    public string Issuer { get; set; } = string.Empty;
    
    [Required(ErrorMessage = "JWT Audience is required")]
    public string Audience { get; set; } = string.Empty;
    
    [Range(5, 1440, ErrorMessage = "Access token expiry must be between 5 and 1440 minutes")]
    public int AccessTokenExpiryMinutes { get; set; } = 60;
    
    [Range(60, 43200, ErrorMessage = "Refresh token expiry must be between 60 and 43200 minutes")]
    public int RefreshTokenExpiryMinutes { get; set; } = 10080; // 7 days
}

/// <summary>
/// Email service configuration options
/// </summary>
public class EmailOptions
{
    public const string Section = "Email";
    
    public bool Enabled { get; set; } = false;
    
    [Required(ErrorMessage = "SMTP host is required when email is enabled")]
    public string Host { get; set; } = string.Empty;
    
    [Range(1, 65535, ErrorMessage = "Port must be between 1 and 65535")]
    public int Port { get; set; } = 587;
    
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public bool EnableSsl { get; set; } = true;
    
    [EmailAddress(ErrorMessage = "From email must be a valid email address")]
    public string FromEmail { get; set; } = string.Empty;
    
    public string FromName { get; set; } = string.Empty;
}

/// <summary>
/// Logging configuration options
/// </summary>
public class LoggingOptions
{
    public const string Section = "Logging";
    
    public bool EnableConsoleLogging { get; set; } = true;
    public bool EnableFileLogging { get; set; } = true;
    public bool EnableStructuredLogging { get; set; } = true;
    public string MinimumLevel { get; set; } = "Information";
    public string FilePath { get; set; } = "logs/hope-.log";
    
    [Range(1, 365, ErrorMessage = "Retained file count limit must be between 1 and 365")]
    public int RetainedFileCountLimit { get; set; } = 31;
}