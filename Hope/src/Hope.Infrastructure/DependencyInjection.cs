using Hangfire;
using Hangfire.SqlServer;
using Hope.Application.Common.Interfaces;
using Hope.Application.Common.Interfaces.Analytics;
using Hope.Application.Common.Interfaces.Core;
using Hope.Application.Common.Interfaces.Payments;
using Hope.Application.Common.Interfaces.SaaS;
using Hope.Core.Common;
using Hope.Core.Configuration;
using Hope.Infrastructure.Data;
using Hope.Infrastructure.HealthChecks;
using Hope.Infrastructure.Jobs;
using Hope.Infrastructure.Observability;
using Hope.Infrastructure.Services;
using Hope.Infrastructure.Services.Analytics;
using Hope.Infrastructure.Services.Communications;
using Hope.Infrastructure.Services.Core;
using Hope.Infrastructure.Services.Payments;
using Hope.Infrastructure.Services.SaaS;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Hybrid;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using System.Reflection;
using System.Text;

namespace Hope.Infrastructure;

/// <summary>
/// Infrastructure layer dependency injection configuration
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        // Add configuration options
        services.AddConfigurationOptions(configuration);

        // Add authentication services
        services.AddAuthenticationServices(configuration);

        // Add database services
        services.AddDatabaseServices(configuration);

        // Add caching services
        services.AddCachingServices(configuration);

        // Add health checks
        services.AddHealthCheckServices(configuration);

        // Add HTTP client services
        services.AddHttpClientServices();

        // Add background services
        services.AddBackgroundServices(configuration);

        // Add mapping services
        services.AddMappingServices();

        // Add telemetry services
        services.AddTelemetryServices(configuration);

        // Add Phase 1 services
        services.AddPhase1Services(configuration);

        // Add application services with Scrutor
        services.AddApplicationServicesWithScrutor();

        return services;
    }

    private static IServiceCollection AddAuthenticationServices(this IServiceCollection services, IConfiguration configuration)
    {
        var jwtOptions = configuration.GetSection(JwtOptions.Section).Get<JwtOptions>() ?? new();

        // Add JWT authentication
        services.AddAuthentication(options =>
        {
            options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
        })
        .AddJwtBearer(options =>
        {
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                ValidIssuer = jwtOptions.Issuer,
                ValidAudience = jwtOptions.Audience,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtOptions.Secret)),
                ClockSkew = TimeSpan.Zero // Remove default 5 minute tolerance
            };

            options.Events = new JwtBearerEvents
            {
                OnMessageReceived = context =>
                {
                    // Allow token from query string for SignalR connections
                    var accessToken = context.Request.Query["access_token"];
                    var path = context.HttpContext.Request.Path;
                    if (!string.IsNullOrEmpty(accessToken) && path.StartsWithSegments("/hubs"))
                    {
                        context.Token = accessToken;
                    }
                    return Task.CompletedTask;
                },
                OnAuthenticationFailed = context =>
                {
                    if (context.Exception.GetType() == typeof(SecurityTokenExpiredException))
                    {
                        context.Response.Headers["Token-Expired"] = "true";
                    }
                    return Task.CompletedTask;
                }
            };
        });

        // Add authorization
        services.AddAuthorization();

        return services;
    }

    private static IServiceCollection AddConfigurationOptions(this IServiceCollection services, IConfiguration configuration)
    {
        // Configure strongly-typed configuration objects
        services.Configure<DatabaseOptions>(configuration.GetSection(DatabaseOptions.Section));
        services.Configure<RedisOptions>(configuration.GetSection(RedisOptions.Section));
        services.Configure<BackgroundJobOptions>(configuration.GetSection(BackgroundJobOptions.Section));
        services.Configure<OpenTelemetryOptions>(configuration.GetSection(OpenTelemetryOptions.Section));
        services.Configure<JwtOptions>(configuration.GetSection(JwtOptions.Section));
        services.Configure<EmailOptions>(configuration.GetSection(EmailOptions.Section));

        // Add configuration validation
        services.AddSingleton<IValidateOptions<DatabaseOptions>, DatabaseOptionsValidator>();
        services.AddSingleton<IValidateOptions<RedisOptions>, RedisOptionsValidator>();
        services.AddSingleton<IValidateOptions<BackgroundJobOptions>, BackgroundJobOptionsValidator>();
        services.AddSingleton<IValidateOptions<JwtOptions>, JwtOptionsValidator>();
        services.AddSingleton<IValidateOptions<EmailOptions>, EmailOptionsValidator>();

        return services;
    }

    private static IServiceCollection AddTelemetryServices(this IServiceCollection services, IConfiguration configuration)
    {
        var telemetryOptions = configuration.GetSection(OpenTelemetryOptions.Section).Get<OpenTelemetryOptions>() ?? new();

        if (telemetryOptions.Enabled)
        {
            services.AddOpenTelemetry()
                .ConfigureResource(resource => resource
                    .AddService(
                        serviceName: telemetryOptions.ServiceName,
                        serviceVersion: telemetryOptions.ServiceVersion))
                .WithMetrics(metrics =>
                {
                    metrics
                        .AddHttpClientInstrumentation()
                        .AddAspNetCoreInstrumentation()
                        .AddMeter("Hope.Infrastructure")
                        .AddMeter("Hope.Application")
                        .AddMeter("Hope.Api");

                    if (telemetryOptions.EnableConsoleExporter)
                    {
                        metrics.AddConsoleExporter();
                    }

                    // Note: Prometheus exporter may require additional NuGet package
                    // if (telemetryOptions.EnablePrometheusExporter)
                    // {
                    //     metrics.AddPrometheusExporter();
                    // }

                    if (telemetryOptions.EnableOtlpExporter && !string.IsNullOrEmpty(telemetryOptions.OtlpEndpoint))
                    {
                        metrics.AddOtlpExporter(options =>
                        {
                            options.Endpoint = new Uri(telemetryOptions.OtlpEndpoint);
                        });
                    }
                })
                .WithTracing(tracing =>
                {
                    tracing
                        .AddHttpClientInstrumentation()
                        .AddAspNetCoreInstrumentation()
                        .AddEntityFrameworkCoreInstrumentation()
                        .AddSource("Hope.Infrastructure")
                        .AddSource("Hope.Application")
                        .AddSource("Hope.Api");

                    if (telemetryOptions.EnableConsoleExporter)
                    {
                        tracing.AddConsoleExporter();
                    }

                    // Note: Jaeger exporter may require additional NuGet package
                    // if (telemetryOptions.EnableJaegerExporter && !string.IsNullOrEmpty(telemetryOptions.JaegerEndpoint))
                    // {
                    //     tracing.AddJaegerExporter(options =>
                    //     {
                    //         options.Endpoint = new Uri(telemetryOptions.JaegerEndpoint);
                    //     });
                    // }

                    if (telemetryOptions.EnableOtlpExporter && !string.IsNullOrEmpty(telemetryOptions.OtlpEndpoint))
                    {
                        tracing.AddOtlpExporter(options =>
                        {
                            options.Endpoint = new Uri(telemetryOptions.OtlpEndpoint);
                        });
                    }
                });
        }

        // Register telemetry services
        services.AddSingleton<Hope.Infrastructure.Observability.ITelemetryService, Hope.Infrastructure.Observability.TelemetryService>();
        services.AddScoped<Hope.Application.Common.Interfaces.ITelemetryService, TelemetryServiceAdapter>();

        return services;
    }

    private static IServiceCollection AddDatabaseServices(this IServiceCollection services, IConfiguration configuration)
    {
        var databaseOptions = configuration.GetSection(DatabaseOptions.Section).Get<DatabaseOptions>() ?? new();

        // Add Entity Framework
        services.AddDbContext<HopeDbContext>((serviceProvider, options) =>
        {
            var tenantContext = serviceProvider.GetService<ITenantContext>(); // May be null during migrations
            
            // Default to SQL Server for .NET 9
            options.UseSqlServer(databaseOptions.ConnectionString, sqlOptions =>
            {
                sqlOptions.EnableRetryOnFailure(
                    maxRetryCount: databaseOptions.MaxRetryCount,
                    maxRetryDelay: TimeSpan.FromSeconds(5),
                    errorNumbersToAdd: null);
                sqlOptions.CommandTimeout(databaseOptions.CommandTimeout);
            });

            if (databaseOptions.EnableSensitiveDataLogging)
            {
                options.EnableSensitiveDataLogging();
            }

            if (databaseOptions.EnableDetailedErrors)
            {
                options.EnableDetailedErrors();
            }

            if (databaseOptions.EnableLazyLoading)
            {
                options.UseLazyLoadingProxies();
            }

            options.LogTo(Console.WriteLine, Microsoft.Extensions.Logging.LogLevel.Information);
        });

        // Add tenant context
        services.AddScoped<ITenantContext, TenantContext>();

        return services;
    }

    private static IServiceCollection AddCachingServices(this IServiceCollection services, IConfiguration configuration)
    {
        var redisOptions = configuration.GetSection(RedisOptions.Section).Get<RedisOptions>() ?? new();

        // Add memory caching
        services.AddMemoryCache();

        // Add hybrid caching (.NET 9 feature)
        services.AddHybridCache(options =>
        {
            options.MaximumPayloadBytes = 1024 * 1024; // 1MB
            options.MaximumKeyLength = 1024;
            options.DefaultEntryOptions = new HybridCacheEntryOptions
            {
                Expiration = TimeSpan.FromMinutes(30),
                LocalCacheExpiration = TimeSpan.FromMinutes(5)
            };
        });

        // Add Redis if enabled
        if (redisOptions.Enabled && !string.IsNullOrEmpty(redisOptions.ConnectionString))
        {
            services.AddStackExchangeRedisCache(options =>
            {
                options.Configuration = redisOptions.ConnectionString;
                options.InstanceName = redisOptions.InstanceName;
            });

            // Add Redis connection service
            services.AddSingleton<IRedisConnectionService, RedisConnectionService>();
        }

        // Add caching services - no longer ambiguous after removing duplicate interface
        services.AddScoped<ICachingService, CachingService>();
        services.AddScoped<IHybridCachingService, HybridCachingService>();

        return services;
    }

    private static IServiceCollection AddHealthCheckServices(this IServiceCollection services, IConfiguration configuration)
    {
        var databaseOptions = configuration.GetSection(DatabaseOptions.Section).Get<DatabaseOptions>() ?? new();
        var redisOptions = configuration.GetSection(RedisOptions.Section).Get<RedisOptions>() ?? new();

        var healthChecksBuilder = services.AddHealthChecks()
            .AddCheck<ApplicationHealthCheck>("application")
            .AddDbContextCheck<HopeDbContext>("database");

        // Add Redis health check if enabled
        if (redisOptions.Enabled && !string.IsNullOrEmpty(redisOptions.ConnectionString))
        {
            healthChecksBuilder.AddRedis(redisOptions.ConnectionString);
        }

        // Add system health checks
        healthChecksBuilder
            .AddProcessAllocatedMemoryHealthCheck(2048) // 2GB limit
            .AddDiskStorageHealthCheck(options => options.AddDrive("C:\\", 1024)) // 1GB free space
            .AddPrivateMemoryHealthCheck(1536); // 1.5GB limit

        return services;
    }

    private static IServiceCollection AddHttpClientServices(this IServiceCollection services)
    {
        // Add basic HTTP client
        services.AddHttpClient("default", client =>
        {
            client.Timeout = TimeSpan.FromMinutes(1);
        });

        return services;
    }

    private static IServiceCollection AddBackgroundServices(this IServiceCollection services, IConfiguration configuration)
    {
        var backgroundJobOptions = configuration.GetSection(BackgroundJobOptions.Section).Get<BackgroundJobOptions>() ?? new();

        // Configure BackgroundJobOptions
        services.Configure<BackgroundJobOptions>(configuration.GetSection(BackgroundJobOptions.Section));

        // Add Hangfire if enabled
        if (backgroundJobOptions.EnableHangfire)
        {
            var connectionString = !string.IsNullOrEmpty(backgroundJobOptions.HangfireConnectionString) 
                ? backgroundJobOptions.HangfireConnectionString 
                : configuration.GetConnectionString("DefaultConnection");

            // If still no connection string, try getting it from Database section
            if (string.IsNullOrEmpty(connectionString))
            {
                var databaseOptions = configuration.GetSection(DatabaseOptions.Section).Get<DatabaseOptions>();
                connectionString = databaseOptions?.ConnectionString;
            }

            if (string.IsNullOrEmpty(connectionString))
            {
                throw new InvalidOperationException("Connection string is required for Hangfire when enabled. Please provide either 'HangfireConnectionString' in BackgroundJobs section or 'ConnectionString' in Database section.");
            }

            // Add Hangfire services
            services.AddHangfire(config =>
            {
                config.SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
                      .UseSimpleAssemblyNameTypeSerializer()
                      .UseRecommendedSerializerSettings()
                      .UseSqlServerStorage(connectionString, new SqlServerStorageOptions
                      {
                          CommandBatchMaxTimeout = TimeSpan.FromMinutes(5),
                          SlidingInvisibilityTimeout = TimeSpan.FromMinutes(5),
                          QueuePollInterval = TimeSpan.Zero,
                          UseRecommendedIsolationLevel = true,
                          DisableGlobalLocks = true
                      });
            });

            // Add Hangfire server
            services.AddHangfireServer(options =>
            {
                options.WorkerCount = backgroundJobOptions.MaxConcurrentJobs;
                options.ServerName = Environment.MachineName;
            });

            // Register background job services
            services.AddScoped<DatabaseMaintenanceJobs>();
            services.AddScoped<EmailNotificationJobs>();
            services.AddScoped<AnalyticsJobs>();
            services.AddScoped<SubscriptionJobs>();
        }

        return services;
    }

    private static IServiceCollection AddMappingServices(this IServiceCollection services)
    {
        // Add AutoMapper
        services.AddAutoMapper(Assembly.GetExecutingAssembly());

        return services;
    }

    /// <summary>
    /// Add Phase 1 critical services: Authentication, Email, and Payments
    /// </summary>
    private static IServiceCollection AddPhase1Services(this IServiceCollection services, IConfiguration configuration)
    {
        // Authentication Services
        services.AddScoped<IAuthenticationService, AuthenticationService>();

        // Email Services
        services.AddScoped<IEmailService, EmailService>();

        // Payment Services
        services.AddScoped<IStripePaymentService, StripePaymentService>();
        services.AddScoped<IPaymentGatewayService>(provider => provider.GetRequiredService<IStripePaymentService>());

        // Domain Services - Required for Event Management
        services.AddScoped<Hope.Application.Common.Interfaces.Domain.IEventManagementService, Hope.Infrastructure.Services.Domain.EventManagementService>();
        services.AddScoped<Hope.Application.Common.Interfaces.Domain.IAttendeeManagementService, Hope.Infrastructure.Services.Domain.AttendeeManagementService>();

        return services;
    }

    private static IServiceCollection AddApplicationServicesWithScrutor(this IServiceCollection services)
    {
        // Use Scrutor to automatically register services
        services.Scan(scan => scan
            .FromAssemblyOf<BaseService<AuditableEntity>>() // Use concrete type instead of unbound generic
            .AddClasses(classes => classes
                .Where(type => type.Name.EndsWith("Service") && 
                              !type.IsAbstract && 
                              !type.IsGenericTypeDefinition &&
                              !type.Name.Contains("Base") && // Exclude base classes
                              !type.Name.Contains("Test") && // Exclude test classes
                              type.GetInterfaces().Any(i => 
                                  i.Name.StartsWith("I") && 
                                  i.Name.EndsWith("Service") &&
                                  i != typeof(IDisposable))))
            .AsImplementedInterfaces()
            .WithScopedLifetime());

        // Manually register infrastructure services that don't follow the pattern
        services.AddScoped<ITenantContext, TenantContext>();
        services.AddSingleton<IRedisConnectionService, RedisConnectionService>();
        services.AddScoped<ICachingService, CachingService>();
        services.AddScoped<IHybridCachingService, HybridCachingService>();

        return services;
    }

    // Legacy method for manual registration (kept for reference)
    private static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        // Core Hotel Management Services
        services.AddScoped<IHotelService, HotelService>();
        services.AddScoped<IDepartmentService, DepartmentService>();
        services.AddScoped<IStaffService, StaffService>();
        services.AddScoped<IGuestService, GuestService>();
        services.AddScoped<IRoomService, RoomService>();
        services.AddScoped<IRoomTypeService, RoomTypeService>();
        services.AddScoped<IReservationService, ReservationService>();
        services.AddScoped<IPaymentService, PaymentService>();

        // SaaS Multi-Tenant Services
        services.AddScoped<IOrganizationService, OrganizationService>();
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<IRoleService, RoleService>();
        services.AddScoped<ISubscriptionService, SubscriptionService>();
        services.AddScoped<IPermissionService, PermissionService>();

        // Analytics and AI Services
        services.AddScoped<IGuestAnalyticsService, GuestAnalyticsService>();
        services.AddScoped<IRevenueAnalyticsService, RevenueAnalyticsService>();

        return services;
    }
}

// Configuration validation classes for Hope.Core configuration classes
public class DatabaseOptionsValidator : IValidateOptions<DatabaseOptions>
{
    public ValidateOptionsResult Validate(string? name, DatabaseOptions options)
    {
        if (string.IsNullOrEmpty(options.ConnectionString))
        {
            return ValidateOptionsResult.Fail("Database connection string is required");
        }

        return ValidateOptionsResult.Success;
    }
}

public class RedisOptionsValidator : IValidateOptions<RedisOptions>
{
    public ValidateOptionsResult Validate(string? name, RedisOptions options)
    {
        if (options.Enabled && string.IsNullOrEmpty(options.ConnectionString))
        {
            return ValidateOptionsResult.Fail("Redis connection string is required when Redis is enabled");
        }

        return ValidateOptionsResult.Success;
    }
}

public class BackgroundJobOptionsValidator : IValidateOptions<BackgroundJobOptions>
{
    public ValidateOptionsResult Validate(string? name, BackgroundJobOptions options)
    {
        // Only validate Hangfire connection string if Hangfire is actually enabled
        if (options.EnableHangfire)
        {
            if (string.IsNullOrEmpty(options.HangfireConnectionString))
            {
                return ValidateOptionsResult.Fail("Hangfire connection string is required when Hangfire is enabled");
            }
        }

        if (options.MaxConcurrentJobs < 1 || options.MaxConcurrentJobs > 50)
        {
            return ValidateOptionsResult.Fail("Max concurrent jobs must be between 1 and 50");
        }

        return ValidateOptionsResult.Success;
    }
}

public class JwtOptionsValidator : IValidateOptions<JwtOptions>
{
    public ValidateOptionsResult Validate(string? name, JwtOptions options)
    {
        var errors = new List<string>();

        if (string.IsNullOrEmpty(options.Secret))
        {
            errors.Add("JWT Secret is required");
        }
        else if (options.Secret.Length < 32)
        {
            errors.Add("JWT Secret must be at least 32 characters long");
        }

        if (string.IsNullOrEmpty(options.Issuer))
        {
            errors.Add("JWT Issuer is required");
        }

        if (string.IsNullOrEmpty(options.Audience))
        {
            errors.Add("JWT Audience is required");
        }

        if (options.AccessTokenExpiryMinutes < 5 || options.AccessTokenExpiryMinutes > 1440)
        {
            errors.Add("Access token expiry must be between 5 and 1440 minutes");
        }

        if (options.RefreshTokenExpiryMinutes < 60 || options.RefreshTokenExpiryMinutes > 43200)
        {
            errors.Add("Refresh token expiry must be between 60 and 43200 minutes");
        }

        return errors.Any() 
            ? ValidateOptionsResult.Fail(errors) 
            : ValidateOptionsResult.Success;
    }
}

public class EmailOptionsValidator : IValidateOptions<EmailOptions>
{
    public ValidateOptionsResult Validate(string? name, EmailOptions options)
    {
        var errors = new List<string>();

        if (options.Enabled)
        {
            if (string.IsNullOrEmpty(options.Host))
            {
                errors.Add("SMTP host is required when email is enabled");
            }

            if (options.Port <= 0 || options.Port > 65535)
            {
                errors.Add("Valid SMTP port (1-65535) is required when email is enabled");
            }

            if (string.IsNullOrEmpty(options.FromEmail))
            {
                errors.Add("From email address is required when email is enabled");
            }
        }

        return errors.Any() 
            ? ValidateOptionsResult.Fail(errors) 
            : ValidateOptionsResult.Success;
    }
}